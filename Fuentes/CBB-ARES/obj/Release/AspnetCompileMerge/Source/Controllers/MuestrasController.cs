using CBB_ARES.Models;
using CBB_ARES.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Web.Mvc;
using CBB_ARES.Extensions;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class MuestrasController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private _Contexto db = new _Contexto();

        private int numberOfMuestraPerPage = 5;

        [CustomAuthorize(Roles = "AdminLab,TomMuestra")]
        public ActionResult Index()
        {
            log.Info("Index(in)");
            var countMuestras = allMuestrasViewModel().Count();
            DateTime fechaAntes = DateTime.Today.AddDays(-15);
            int rate = countMuestras / numberOfMuestraPerPage;
            int numberOfPage = countMuestras % numberOfMuestraPerPage == 0 ? rate : rate + 1;
            ViewBag.countMuestras = countMuestras;
            ViewBag.numberOfPage = numberOfPage;
            var firstListMuestra = getPage(1);
            ViewBag.fechaAntes = fechaAntes;
            log.Info("Index(out)");
            return View(firstListMuestra);
        }

        public PartialViewResult TableMuestra(int number)
        {
            log.Info("TableMuestra(in)");
            var list = getPage(number);
            log.Info("TableMuestra(out)");
            return PartialView(list);
        }

        public PartialViewResult SearchByObra(int codObra)
        {
            log.Info("SearchByObra(in)");
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idCurrentLab = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
            List<MuestraViewModel> result = new List<MuestraViewModel>();
            try
            {
                var list = db.Muestra
              .Include(m => m.guia)
              .Include(m => m.guia.obra)
              .Where(m => m.guia.obra.codObra == codObra && m.idLab == idCurrentLab)
              .OrderByDescending(m => m.fechaMuestra)
              .ToList();
                result = MakeListOfViewFromListMuestra(list);
            }
            catch (Exception e)
            {
                log.Error(e.Message);
            }
            int countMuestras = result.Count();
            ViewBag.countMuestras = countMuestras;
            log.Info("SearchByObra(out)");
            return PartialView("TableMuestra", result);
        }

        public PartialViewResult SearchByMuestra(int numMuestra)
        {
            log.Info("SearchByMuestra(in)");
            List<MuestraViewModel> result = new List<MuestraViewModel>();
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idCurrentLab = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
            try
            {
                var muestra = db.Muestra
                .Include(m => m.guia)
                .Include(m => m.guia.obra)
                .Where(m => m.numeroMuestra == numMuestra && m.idLab == idCurrentLab)
                .OrderByDescending(m => m.fechaMuestra)
                .ToList();

                result = MakeListOfViewFromListMuestra(muestra);
            }
            catch(Exception e)
            {
                log.Error(e.Message);
            }
            int countMuestras = result.Count();
            ViewBag.countMuestras = countMuestras;
            log.Info("SearchByMuestra(out)");
            return PartialView("TableMuestra", result);
        }

        public PartialViewResult SearchByDate(string fromDateIso, string toDateIso)
        {
            log.Info("SearchByDate(in)");
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idCurrentLab = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
            List<MuestraViewModel> result = new List<MuestraViewModel>();
            try
            {
                if (fromDateIso != "" && toDateIso != "")
                {
                    
                    DateTime fromDate = Convert.ToDateTime(fromDateIso);
                    DateTime toDate = Convert.ToDateTime(toDateIso);
                    List<Muestra> allMuestras = db.Muestra
                    .Where(m => m.idLab == idCurrentLab && m.fechaMuestra > fromDate && m.fechaMuestra < toDate)
                    .Include(m => m.guia)
                    .Include(m => m.guia.obra)
                    .OrderByDescending(m => m.fechaMuestra)
                    .ToList();
                    result = MakeListOfViewFromListMuestra(allMuestras);
                }
            }
            catch (Exception e)
            {
                log.Error(e.Message + "\r\n" + e.InnerException.Message);
            }
            int countMuestras = result.Count();
            ViewBag.countMuestras = countMuestras;
            log.Info("SearchByDate(out)");
            return PartialView("TableMuestra", result);
        }

        [NonAction]
        public List<MuestraViewModel> getPage(int page)
        {
            log.Info("getPage(in)");
            List<MuestraViewModel> result = new List<MuestraViewModel>();
            try
            {
                int saltar = (page - 1) * numberOfMuestraPerPage;
                var allMuestrasVModel = allMuestrasViewModel();
                result = allMuestrasVModel.Skip(saltar).Take(numberOfMuestraPerPage).OrderByDescending(m => m.fecha).ToList();
                ViewBag.countMuestras = allMuestrasVModel.Count();
            }
            catch(Exception e)
            {
                log.Error(e.Message);
            }
            log.Info("getPage(out)");
            return result;
        }

        [NonAction]
        private List<MuestraViewModel> allMuestrasViewModel()
        {
            log.Info("allMuestrasViewModel(in)");
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idCurrentLab = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
            DateTime fechaAntes = DateTime.Today.AddDays(-15);
            List<MuestraViewModel> result = new List<MuestraViewModel>();
            try
            {
                //get all muestras 
                List<Muestra> allMuestras = db.Muestra
                    .Where(m => m.idLab == idCurrentLab && m.fechaMuestra > fechaAntes)
                    .Include(m => m.guia)
                    .Include(m => m.guia.obra)
                    .OrderByDescending(m => m.fechaMuestra)
                    .ToList();
                result = MakeListOfViewFromListMuestra(allMuestras);
            }
            catch (Exception e)
            {
                log.Error(e.Message);
            }
            
            log.Info("allMuestrasViewModel(out)");
            return result;
        }

        [NonAction]
        private List<MuestraViewModel> MakeListOfViewFromListMuestra(List<Muestra> listMuestra)
        {
            log.Info("MakeListOfViewFromListMuestra(in)");
            List<MuestraViewModel> resul = new List<MuestraViewModel>();
            foreach (var m in listMuestra)
            {
                var newViewMuestra = new MuestraViewModel();
                newViewMuestra.idMuestra = m.idMuestra;
                newViewMuestra.codGuiDespacho = m.guia.numeroGuia;
                newViewMuestra.direccionObra = m.guia.obra.direccionObra;
                newViewMuestra.numMuestra = m.numeroMuestra;
                newViewMuestra.fecha = m.fechaMuestra;
                newViewMuestra.nameObra = m.guia.obra.nombreObra;
                newViewMuestra.nameEmpresa = m.guia.obra.nombreCliente;
                var isAnulado = db.EstadoMuestra.Where(e => e.idMuestra == m.idMuestra).Count();

                if (isAnulado > 0)
                {
                    newViewMuestra.estado = "Anulado";
                }
                else
                {
                    newViewMuestra.estado = "Vigente";
                }
                resul.Add(newViewMuestra);
            }
            log.Info("MakeListOfViewFromListMuestra(out)");
            return resul;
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
