using CBB_ARES.Models;
using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using CBB_ARES.Extensions;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class EstadoMuestrasController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private _Contexto db = new _Contexto();

        [CustomAuthorize(Roles = "AdminLab")]
        [HttpGet]
        public ActionResult AnularMuestra(int? Num)
        {
            log.Info("AnularMuestra(in)");
            if (Num == null)
            {
                log.Error("AnularMuestra - numero Muestra null");
                log.Info("AnularMuestra(out)");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            else
            {
                var muestra = db.Muestra.Find(Num);
                ViewBag.numeroMuestra = muestra.numeroMuestra;
                ViewBag.idMuestra = muestra.idMuestra;
                log.Info("AnularMuestra(out)");
                return View();
            }
        }

        [HttpPost]
        [CustomAuthorize(Roles = "AdminLab")]
        public ActionResult AnularMuestra(EstadoMuestra Model, HttpPostedFileBase certAnulaMuestra)
        {
            log.Info("AnularMuestra_Post(in)");
            if (ModelState.IsValid)
            {
                var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
                var idCurrentLab = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());

                var testNotAlreadyCanceled = db.EstadoMuestra.Where(e => e.idMuestra == Model.idMuestra).Count();
                if(testNotAlreadyCanceled > 0)
                {
                    log.Info("AnularMuestra_Post(out)");
                    return View("ImpossibleAnnular");
                }

                var muestra = db.Muestra.Find(Model.idMuestra);
                Model.numeroMuestra = muestra.numeroMuestra;
                Model.fechaAnulacion = DateTime.Now;
                Model.estado = false;
                db.EstadoMuestra.Add(Model);
                string archivo = (idCurrentLab + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + certAnulaMuestra.FileName).ToLower();
                string ruta = "/Content/Cert_Anul/" + archivo;
                certAnulaMuestra.SaveAs(Server.MapPath("/Content/Cert_Anul/" + archivo));
                Model.urlCertificado = ruta;
                db.SaveChanges();
                log.Info("AnularMuestra_Post(out)");
                return RedirectToAction("FichaMuestra", "IngresoMuestra", new { @id = Model.idMuestra });
            }
            //Cert_Anul
            log.Info("AnularMuestra_Post(out)");
            return View();
        }

        public FileResult Descarga(string ruta)
        {
            log.Info("Descarga(in - out)");
            return File(ruta, "application/pdf", "Certificado.pdf");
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