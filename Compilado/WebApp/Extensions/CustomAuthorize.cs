using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace CBB_ARES.Extensions
{
    [Authorize]
    public class CustomAuthorize : AuthorizeAttribute
    {
        //With this override, we redirect an unauthenticated user to the login page (default comportement), and we redirect a user authenticated to a 403 status page (access denied)
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result = new HttpUnauthorizedResult();
            }
            else
            {
                filterContext.Result = new RedirectToRouteResult(new
                    RouteValueDictionary(new { controller = "AccessDenied" }));

            }
        }
    }
}