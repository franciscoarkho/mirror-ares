using CBB_ARES.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Web.Mvc;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private _Contexto db = new _Contexto();

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        [ChildActionOnly]
        [AllowAnonymous]
        public ActionResult NavBar()
        {
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            Laboratorio lab = null;
            var idLabUser = GetIdLabCurrentUserOrNull();
            lab = db.Laboratorio.Find(idLabUser);
            Dictionary<string, string> navDict = new Dictionary<string, string>();

            navDict.Add("rol", identity.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).FirstOrDefault());
            navDict.Add("idUser", identity.Claims.Where(c => c.Type == "idUser").Select(c => c.Value).FirstOrDefault());

            if (!(lab == null))
            {
                navDict.Add("pathIcon", lab.pathToIcon);
            }
            else
            {
                navDict.Add("pathIcon", "");
            }
            return PartialView("_NavBar", navDict);
        }

        
        public ActionResult Index()
        {
            log.Info("Index(in)");
            int? idLab = null;
            if(User.IsInRole("AdminLab") || User.IsInRole("TomMuestra") || User.IsInRole("IngresoResultados"))
            {
                idLab = GetIdLabCurrentUserOrNull();
            }
            log.Info("Index(out)");
            return View(idLab);
        }

        [NonAction]
        public int? GetIdLabCurrentUserOrNull()
        {
            log.Info("GetIdLabCurrentUserOrNull(In)");
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            int? idLabCurrentUser = null;
            if (identity != null)
            {
                var stringLab = identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault();
                if (stringLab != null && stringLab != "")
                {
                    idLabCurrentUser = Int32.Parse(stringLab);
                }
            }
            log.Info("GetIdLabCurrentUserOrNull(Out)");
            return idLabCurrentUser;
        }
    }
}