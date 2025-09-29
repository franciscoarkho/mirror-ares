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
    public class ContactoObrasController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private _Contexto db = new _Contexto();

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Index(int idObra)
        {
            log.Info("Index(in)");
            var contacto = db.Contacto.Include(c => c.obra).Where(c => c.idObra == idObra);
            var obra = db.Obra.Find(idObra);

            ViewBag.idObra = idObra;
            ViewBag.codObra = obra.codObra;
            ViewBag.nombreObra = obra.nombreObra;
            ViewBag.dirreccion = obra.direccionObra;
            ViewBag.codCliente = obra.codCliente;
            ViewBag.nombreCliente = obra.nombreCliente;
            ViewBag.rutliente = obra.rutCliente;

            log.Info("Index(out)");
            return View(contacto.ToList());
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Create(int idObra)
        {
            log.Info("Create(in)");
            ViewBag.idObra = idObra;
            var codObra = db.Obra.Find(idObra).codObra;
            ViewBag.codObra = codObra;
            log.Info("Create(out)");
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Create(ContactoObra Model, int idObra)
        {
            log.Info("Create_Post(in)");
            if (ModelState.IsValid)
            {
                Model.idObra = idObra;
                db.Contacto.Add(Model);
                db.SaveChanges();
                log.Info("Create_Post(out)");
                return RedirectToAction("Index", new { idObra = idObra });
            }
            log.Info("Create_Post(out)");
            return View(Model);
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Edit(int? id)
        {
            log.Info("Edit(in)");
            if (id == null)
            {
                log.Error("Edit - id null");
                log.Info("Edit(out)");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ContactoObra contactoObra = db.Contacto.Find(id);
            if (contactoObra == null)
            {
                log.Error("Edit - objeto no encontrado");
                log.Info("Edit(out)");
                return HttpNotFound();
            }
            log.Info("Edit(out)");
            return View(contactoObra);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Edit([Bind(Include = "idContactoObra,nombre,email,telefono,cargo,estado,idObra")] ContactoObra contactoObra)
        {
            log.Info("Edit_Post(in)");
            if (ModelState.IsValid)
            {
                db.Entry(contactoObra).State = EntityState.Modified;
                db.SaveChanges();
                log.Info("Edit_Post(out)");
                return RedirectToAction("Index", new { idObra = contactoObra.idObra });
            }
            log.Info("Edit_Post(out)");
            return View(contactoObra);
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult Delete(int? id)
        {
            log.Info("Delete(in)");
            if (id == null)
            {
                log.Error("Delete - id null");
                log.Info("Delete(out)");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ContactoObra contactoObra = db.Contacto.Find(id);
            if (contactoObra == null)
            {
                log.Error("Delte - objeto no encontrado");
                log.Info("Delete(out)");
                return HttpNotFound();
            }
            var o = db.Obra.Where(c => c.idObra == contactoObra.idObra).FirstOrDefault();
            contactoObra.obra = o;
            log.Info("Delete(out)");
            return View(contactoObra);
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            log.Info("DeleteConfirmed_Post(in)");
            ContactoObra contactoObra = db.Contacto.Find(id);
            db.Contacto.Remove(contactoObra);
            db.SaveChanges();
            log.Info("DeleteConfirmed_Post(out)");
            return RedirectToAction("Index", new { idObra = contactoObra.idObra });
        }

        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult DeleteList(string ls)
        {
            log.Info("DeleteList(in)");
            var prov = ls.Substring(1, ls.Length - 2);
            string[] idstrings = prov.Split('-');
            List<ContactoObra> contactos = new List<ContactoObra>();
            foreach (string id in idstrings)
            {
                var x = Int32.Parse(id);
                var contact = db.Contacto.Find(x);
                var obra = db.Obra.Find(contact.idObra);
                contact.obra = obra;
                contactos.Add(contact);
            }
            ViewBag.idObra = contactos[0].idObra;
            log.Info("DeleteList(out)");
            return View("DeleteList", contactos);
        }

        [HttpPost, ActionName("DeleteList")]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, UsuarioNuevo")]
        public ActionResult DeleteListConfirmed(string ls)
        {
            log.Info("DeleteList_Post(in)");
            var prov = ls.Substring(1, ls.Length - 2);
            string[] idstrings = prov.Split('-');
            int idObra = 0;
            foreach (string id in idstrings)
            {
                var x = Int32.Parse(id);
                ContactoObra contacto = db.Contacto.Find(x);
                idObra = contacto.idObra;
                db.Contacto.Remove(contacto);
            }
            db.SaveChanges();
            log.Info("DeleteList_Post(out)");
            return RedirectToAction("Index", new { idObra = idObra });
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
