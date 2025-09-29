using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CBB_ARES.Models;
using System.IO;
using System.Security.Claims;
using System.Threading;
using CBB_ARES.Extensions;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class CertificadosController : Controller
    {
        private _Contexto db = new _Contexto();
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult Index(int idLab)
        {
            log.Info("Index(in)");
            var certifs = db.Certificadoes.Where(c => c.idLaboratorio == idLab);
            var lab = db.Laboratorio.Find(idLab);
            if (lab == null)
            {
                log.Error("Index - lab null");
                log.Info("Index(out)");
                return HttpNotFound();
            }
            //if user is AdminLab, check if this is the good lab.
            if (!checkAresAdminOrLabAdmin((int)idLab))
            {
                log.Error("Index - usuario no autorisado");
                log.Info("Index(out)");
                return new HttpStatusCodeResult(403);
            }
            ViewBag.idLab = idLab;
            ViewBag.razonLab = lab.razonSocial;
            ViewBag.rutLab = lab.rut;
            ViewBag.telefonoLab = lab.telefono;
            ViewBag.contactLab = lab.contacto;
            ViewBag.direccionLab = lab.direccion;
            ViewBag.comunaLab = lab.comuna;
            ViewBag.cuidadLab = lab.cuidad;
            ViewBag.emailLab = lab.email;
            ViewBag.pathToIcon = lab.pathToIcon;

            log.Info("Index(out)");
            return View(certifs.ToList());
        }

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult Create(int? idLab)
        {
            log.Info("Create(in)");
            //if user is AdminLab, check if this is the good lab.
            if (!checkAresAdminOrLabAdmin((int)idLab))
            {
                log.Error("Index - usuario no autorisado");
                log.Info("Create(out)");
                return new HttpStatusCodeResult(403);
            }
            ViewBag.certificado = db.Laboratorio.Find(idLab).certificado;
            ViewBag.idLab = idLab;
            log.Info("Create(out)");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult Create([Bind(Include = "id,nombre")] Certificado certificado, HttpPostedFileBase certificadoLabFile, int? idLab)
        {
            log.Info("Create_Post(in)");
            if (ModelState.IsValid)
            {
                Laboratorio lab = db.Laboratorio.Find(idLab);
                var numberOfExistingCertifs = db.Certificadoes.Where(c => c.idLaboratorio == idLab).Count();

                if (lab == null)
                {
                    log.Error("Create_Post - laboratorio no encontrado");
                    log.Info("Create_Post(out)");
                    return HttpNotFound();
                }

                if (certificadoLabFile != null && certificadoLabFile.ContentLength != 0)
                {
                    Certificado certifNewInstance = new Certificado();
                    string ext = Path.GetExtension(certificadoLabFile.FileName);
                    var fileName = lab.razonSocial + "_" + certificado.nombre + "_(" + numberOfExistingCertifs + ")" + ext;
                    var path = Path.Combine(Server.MapPath("/Content/Lab_Certifs"), fileName);
                    certificadoLabFile.SaveAs(path);

                    certifNewInstance.idLaboratorio = (int)idLab;
                    certifNewInstance.pathToFile = "/Content/Lab_Certifs/" + fileName;
                    certifNewInstance.nombre = certificado.nombre;
                    certifNewInstance.sucursal = lab.cuidad + ' ' + lab.razonSocial;
                    lab.certificado = true;
                    lab.certificados.Add(certifNewInstance);
                    certifNewInstance.laboratorio = lab;
                    db.Certificadoes.Add(certifNewInstance);
                    db.SaveChanges();
                    log.Info("Create_Post(out)");
                    return RedirectToAction("Index", new { idLab = idLab });
                }
            }

            ViewBag.idLab = idLab;
            log.Info("Create_Post(out)");
            return View(certificado);
        }

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult Edit(int? idCertif, int? idLab)
        {
            log.Info("Edit(in)");
            if (idCertif == null)
            {
                log.Error("Edit - il null");
                log.Info("Edit(out)");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //if user is AdminLab, check if this is the good lab.
            if (!checkAresAdminOrLabAdmin((int)idLab))
            {
                log.Error("Edit - usuario no autorisado");
                log.Info("Edit(out)");
                return new HttpStatusCodeResult(403);
            }

            Certificado certificado = db.Certificadoes.Find(idCertif);
            if (certificado == null)
            {
                log.Error("Edit - Objeto no encontrado");
                log.Info("Edit(out)");
                return HttpNotFound();
            }
            ViewBag.idLab = idLab;
            log.Info("Edit(out)");
            return View(certificado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult Edit([Bind(Include = "id,nombre")] Certificado certificado, HttpPostedFileBase certificadoLabFile, int? idLab)
        {
            log.Info("Edit_Post(in)");
            if (ModelState.IsValid)
            {
                if (certificadoLabFile != null && certificadoLabFile.ContentLength != 0)
                {
                    var numberOfExistingCertifs = db.Certificadoes.Where(c => c.idLaboratorio == idLab).Count();

                    var oldCertif = db.Certificadoes.Find(certificado.id);
                    var lab = db.Laboratorio.Find(idLab);

                    System.IO.File.Delete(Path.Combine(Server.MapPath("/Content/Lab_Certifs"), Path.GetFileName(oldCertif.pathToFile)));
                    oldCertif.pathToFile = "";
                    string ext = Path.GetExtension(certificadoLabFile.FileName);
                    var fileName = "certif_" + lab.rut + "_" + numberOfExistingCertifs + ext;
                    var path = Path.Combine(Server.MapPath("/Content/Lab_Certifs"), fileName);
                    certificadoLabFile.SaveAs(path);

                    oldCertif.pathToFile = "/Content/Lab_Certifs/" + fileName;
                    oldCertif.nombre = certificado.nombre + '_' + numberOfExistingCertifs;

                    db.Entry(oldCertif).State = EntityState.Modified;
                    db.SaveChanges();
                    log.Info("Edit_Post(out)");
                    return RedirectToAction("Index", new { idLab = idLab });
                }
            }
            ViewBag.idLab = idLab;
            log.Info("Edit_Post(out)");
            return View(certificado);
        }

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult Delete(int? idCertif, int? idLab)
        {
            log.Info("Delete(in)");
            if (idCertif == null || idLab == null)
            {
                log.Error("Delete - id null");
                log.Info("Delet(out");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //if user is AdminLab, check if this is the good lab.
            if (!checkAresAdminOrLabAdmin((int)idLab))
            {
                log.Error("Delete - usuario no autorisado");
                log.Info("Delet(out");
                return new HttpStatusCodeResult(403);
            }
            Certificado certificado = db.Certificadoes.Find(idCertif);
            if (certificado == null)
            {
                log.Error("Delete - objeto no encontrado");
                log.Info("Delet(out");
                return HttpNotFound();
            }
            ViewBag.idLab = idLab;
            log.Info("Delet(out");
            return View(certificado);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult DeleteConfirmed(int idCertif, int idLab)
        {
            log.Info("DeleteConfirmed_Post(in)");
            Certificado certificado = db.Certificadoes.Find(idCertif);
            System.IO.File.Delete(Path.Combine(Server.MapPath("/Content/Lab_Certifs"), Path.GetFileName(certificado.pathToFile)));
            db.Certificadoes.Remove(certificado);
            db.SaveChanges();
            log.Info("DeleteConfirmed_Post(out)");
            return RedirectToAction("Index", new { idLab = idLab });
        }

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult DeleteList(string ls)
        {
            log.Info("DeleteList(in)");
            if (ls == null || ls == "")
            {
                log.Error("DeleteList - list null");
                return HttpNotFound();
            }
            var prov = ls.Substring(1, ls.Length - 2);
            string[] idstrings = prov.Split('-');
            List<Certificado> certifs = new List<Certificado>();
            int idLab = 0;
            foreach (string id in idstrings)
            {
                var x = Int32.Parse(id);
                var c = db.Certificadoes.Find(x);
                certifs.Add(c);
                idLab = c.idLaboratorio;
            }
            ViewBag.idLab = idLab;
            log.Info("DeleteList(out)");
            return View("DeleteList", certifs);
        }

        [HttpPost, ActionName("DeleteList")]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult DeleteListConfirmed(string ls)
        {
            log.Info("DeleteListConfirmed_Post(in)");
            var prov = ls.Substring(1, ls.Length - 2);
            string[] idstrings = prov.Split('-');
            int? idLabToSendToAction = null;

            foreach (string id in idstrings)
            {
                var x = Int32.Parse(id);
                Certificado certif = db.Certificadoes.Find(x);
                System.IO.File.Delete(Path.Combine(Server.MapPath("/Content/Lab_Certifs"), Path.GetFileName(certif.pathToFile)));

                var idLab = certif.idLaboratorio;
                db.Laboratorio.Find(certif.idLaboratorio).certificados.Remove(certif);
                db.Certificadoes.Remove(certif);
                idLabToSendToAction = idLab;
            }
            db.SaveChanges();
            if (idLabToSendToAction == null)
            {
                log.Info("DeleteListConfirmed_Post(out)");
                return RedirectToAction("Index");
            }
            else
            {
                log.Info("DeleteListConfirmed_Post(out)");
                return RedirectToAction("Index", new { idLab = idLabToSendToAction });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        [NonAction]
        public bool checkAresAdminOrLabAdmin(int idLab)
        {
            log.Info("checkAresAdminOrLabAdmin(in)");
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            if (User.IsInRole("AdminAres"))
            {
                log.Info("checkAresAdminOrLabAdmin(out)");
                return true;
            }
            else
            {
                var idLabCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
                if (idLabCurrentUser == idLab)
                {
                    log.Info("checkAresAdminOrLabAdmin(out)");
                    return true;
                }
                else
                {
                    log.Info("checkAresAdminOrLabAdmin(out)");
                    return false;
                }
            }
        }
    }
}
