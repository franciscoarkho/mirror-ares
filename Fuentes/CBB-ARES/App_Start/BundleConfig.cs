using System.Web;
using System.Web.Optimization;

namespace CBB_ARES
{
    public class BundleConfig
    {
        // Para obtener más información sobre Bundles, visite http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Utilice la versión de desarrollo de Modernizr para desarrollar y obtener información. De este modo, estará
            // preparado para la producción y podrá utilizar la herramienta de compilación disponible en http://modernizr.com para seleccionar solo las pruebas que necesite.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/css/font-awesome.css",
                      "~/Content/css/font-awesome.min.css",
                      "~/Content/css/modal.css",
                      "~/Content/bootstrap.css",
                      //"~/Content/bootstrap.min.css",
                      "~/Content/dataTable.css",
                      "~/Content/loadingModals.css",
                      "~/Content/pagination.css",
                      "~/Content/site.css"));

            bundles.Add(new ScriptBundle("~/bundles/dataTable").Include(
                "~/Scripts/Shared/dataTable.js",
                "~/Scripts/Shared/bootstrapDataTable.js"));

            bundles.Add(new StyleBundle("~/Content/dataTable").Include(
                "~/Content/dataTable.css"));
        }
    }
}
