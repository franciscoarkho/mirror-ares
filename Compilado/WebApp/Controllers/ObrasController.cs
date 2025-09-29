using CBB_ARES.Extensions;
using CBB_ARES.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class ObrasController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private _Contexto db = new _Contexto();

        private int numberOfObrasPerPage = 7;

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Index()
        {
            log.Info("Index(in)");
            var countObras = allObrasDistinct().Count();

            int rate = countObras / numberOfObrasPerPage;
            int numberOfPage = countObras % numberOfObrasPerPage == 0 ? rate : rate + 1;
            ViewBag.numberOfPage = numberOfPage;

            var firstListObras = GetObras(1);
            log.Info("Index(out)");
            return View(firstListObras);
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public PartialViewResult TableObras(int number)
        {
            log.Info("TableObras(in)");
            var model = GetObras(number);
            log.Info("TableObras(out)");
            return PartialView(model);
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public PartialViewResult SearchObra(int codObra)
        {
            log.Info("SearchObra(in)");
            Obra obra = new Obra();
            try
            {
                obra = db.Obra.Where(o => o.codObra == codObra).FirstOrDefault();
            }
            catch (Exception e)
            {
                log.Error(e.Message);
            }

            List<Obra> ret = new List<Obra>();
            ret.Add(obra);

            log.Info("SearchObra(out)");
            return PartialView("TableObras", ret);
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public PartialViewResult ShowContacts(int? idObra)
        {
            log.Info("ShowContacts(in)");
            ViewBag.idObra = idObra;

            try
            {
                ViewBag.codObra = (from c in db.Obra where c.idObra == idObra select c.codObra).FirstOrDefault();
            } catch(Exception e)
            {
                log.Error(e.Message);
            }

            var contactos = db.Contacto.Where(c => c.idObra == idObra).ToList();

            log.Info("ShowContacts(out)");
            return PartialView("TableContacts", contactos);
        }

        public PartialViewResult ShowContactsExt(int? idObra, int? codObra)
        {
            log.Info("ShowContactsExt(in)");
            ViewBag.codObra = codObra;
            ViewBag.idObra = idObra;
            var contactosEmpty = new List<ContactoObra>();
            log.Info("ShowContactsExt(out)");
            return PartialView("TableContacts", contactosEmpty);
        }

        [NonAction]
        private List<Models.Obra> GetObras(int pagina)
        {
            log.Info("GetObras(in)");
            int saltar = (pagina - 1) * numberOfObrasPerPage;
            var allObras = allObrasDistinct();
            var result = allObras.Skip(saltar).Take(numberOfObrasPerPage).ToList();
            log.Info("GetObras(out)");
            return result;
        }

        [NonAction]
        private List<Obra> allObrasDistinct()
        {
            log.Info("allObrasDistinct(in)");
            List<Obra> obras_ares = (from o in db.Obra select o).ToList();
            //obras_ares.AddRange(obras_cmd);
            var allObras = obras_ares.GroupBy(c => c.codCliente).Select(g => g.First()).ToList();
            log.Info("allObrasDistinct(out)");
            return allObras;
        }

        public ActionResult CreateUserWithoutObra(int codObra)
        {
            log.Info("CreateUserWithoutObra(in)");
            ViewBag.codObra = codObra;
            log.Info("CreateUserWithoutObra(out)");
            return View();
        }

        //funcion no mas usada (we get obras only from our database)
        //[HttpPost]
        //public ActionResult CreateUserWithoutObra(ContactoObra contact, int codObra)
        //{
        //    //get the obra from CMD
        //    var query = "SELECT * FROM[cbb].[dbo].[TMP_obras] Where[cod_obra] = " + codObra.ToString();
        //    CmdObra obCmd = db.Database.SqlQuery<CmdObra>(query).FirstOrDefault();

        //    //create new obra with data from cmd
        //    Obra obra = new Obra();
        //    obra.nombreCliente = obCmd.nom_clte;
        //    obra.codObra = codObra;
        //    obra.direccionObra = obCmd.direccion_obra;
        //    obra.nombreObra = obCmd.obra;

        //    //add obra to ares db
        //    db.Obra.Add(obra);

        //    //create new contacto de obra, associate him to newly created obra
        //    contact.obra = obra;
        //    db.Contacto.Add(contact);

        //    //save db change
        //    db.SaveChanges();

        //    return RedirectToAction("Index");
        //}



        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Details(int? id)
        {
            log.Info("Details(in)");
            if (id == null)
            {
                log.Info("Details(out)");
                log.Error("Details - id null");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Obra obra = db.Obra.Find(id);
            if (obra == null)
            {
                log.Info("Details(out)");
                log.Error("Details - objeto no encontrado");
                return HttpNotFound();
            }
            log.Info("Details(out)");
            return View(obra);
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Create()
        {
            log.Info("Create(in - out)");
            return View();
        }

        // POST: Obras/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Create([Bind(Include = "idObra,codObra,nombre,cliente,direccion,cuidad,comuna")] Obra obra)
        {
            log.Info("Create-Post(in)");
            if (ModelState.IsValid)
            {
                db.Obra.Add(obra);
                db.SaveChanges();
                log.Info("Create-Post(out)");
                return RedirectToAction("Index");
            }
            log.Info("Create-Post(out)");
            return View(obra);
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Edit(int? id)
        {
            log.Info("Edit(in)");
            if (id == null)
            {
                log.Info("Edit(out)");
                log.Error("Edit - id null");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Obra obra = db.Obra.Find(id);
            if (obra == null)
            {
                log.Info("Edit(out)");
                log.Error("Edit - objeto no encontrado");
                return HttpNotFound();
            }
            log.Info("Edit(out)");
            return View(obra);
        }

        // POST: Obras/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Edit([Bind(Include = "idObra,codObra,nombre,cliente,direccion,cuidad,comuna")] Obra obra)
        {
            log.Info("Edit_Post(in)");
            if (ModelState.IsValid)
            {
                db.Entry(obra).State = EntityState.Modified;
                db.SaveChanges();
                log.Info("Edit_Post(out)");
                return RedirectToAction("Index");
            }
            log.Info("Edit_Post(out)");
            return View(obra);
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Delete(int? id)
        {
            log.Info("Delete(in)");
            if (id == null)
            {
                log.Info("Delete(out)");
                log.Error("Delte - id null");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Obra obra = db.Obra.Find(id);
            if (obra == null)
            {
                log.Info("Delete(out)");
                log.Error("Delete - objeto no encontrado");
                return HttpNotFound();
            }
            log.Info("Delete(out)");
            return View(obra);
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            log.Info("Delete_Post(in)");
            try
            {
                Obra obra = db.Obra.Find(id);
                db.Obra.Remove(obra);
                db.SaveChanges();
            }
            catch (Exception e)
            {
                log.Error(e.Message);
            }
            log.Info("Delete_Post(out)");
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
