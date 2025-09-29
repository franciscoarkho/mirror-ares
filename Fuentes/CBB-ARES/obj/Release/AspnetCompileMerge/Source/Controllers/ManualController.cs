using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CBB_ARES.Controllers
{
    public class ManualController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        [Authorize]
        public ActionResult Index(string rol)
        {
            log.Info("Index(in)");
            // https://weblogs.asp.net/jongalloway/asp-net-mvc-routing-intercepting-file-requests-like-index-html-and-what-it-teaches-about-how-routing-works

            HttpCookie rol_cookie = new HttpCookie("rol_cookie");
            rol_cookie.Value = rol;
            rol_cookie.Expires = DateTime.Now.AddHours(1);
            Response.Cookies.Add(rol_cookie);

            switch (rol)
            {
                case "AdminAres":
                    log.Info("Index(out)");
                    return Redirect("~/Documentation/Ares/adminares/index.html");
                case "AdminLab":
                    log.Info("Index(out)");
                    return Redirect("~/Documentation/Ares/adminlab/index.html");
                case "TomMuestra":
                    log.Info("Index(out)");
                    return Redirect("~/Documentation/Ares/tomamuestra/index.html");
                case "IngresoResultados":
                    log.Info("Index(out)");
                    return Redirect("~/Documentation/Ares/ingresoresultado/index.html");
                case "JefePlanta":
                    log.Info("Index(out)");
                    return Redirect("~/Documentation/Ares/jefeplanta/index.html");

            }
            log.Info("Index(out)"); 
            return Redirect("~/Ares/wxnext/alert.html");
        }
    }
}