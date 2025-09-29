using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class AccessDeniedController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        [AllowAnonymous]
        public ActionResult Index()
        {
            log.Info("Index(in-out)");
            return new HttpStatusCodeResult(403);
        }
    }
}