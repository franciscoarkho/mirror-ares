using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace CBB_ARES
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            //       routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            //       routes.MapRoute(
            //           name: "DefaultAuthenticated",
            //           url: "{controller}/{action}/{id}",
            //           defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
            //           constraints: new { authenticated = new AuthenticatedConstraint() }
            //           );

            //       routes.MapRoute(
            //           name: "Default",
            //           url: "{controller}/{action}/{id}",
            //           defaults: new { controller = "Session", action = "Iniciar", id = UrlParameter.Optional }

            //);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new
                {
                    controller = "Session",
                    action = "Iniciar",
                    id = UrlParameter.Optional
                }
            );
        }
    }

    //public class AuthenticatedConstraint : IRouteConstraint
    //{
    //    public bool Match(HttpContextBase httpContext, Route route, string parameterName, RouteValueDictionary values, RouteDirection routeDirection)
    //    {
    //        return httpContext.Request.IsAuthenticated;
    //    }
    //}
}
