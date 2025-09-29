using cbb_ares.DistribQuerys;
using CBB_ARES.Extensions;
using CBB_ARES.Models;
using CBB_ARES.Models.ViewModels;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Web.Mvc;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class ReportesController : Controller
    {
        private _Contexto db = new _Contexto();


        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        [CustomAuthorize(Roles = "AdminAres, JefePlanta, UsuarioNuevo, ConsultaReporte")]
        public ActionResult GenerarReporte()
        {
            log.Info("GenerarReporte(in)");
            SearchReportViewModel sFields = new SearchReportViewModel();

            List<SelectListItem> grados = new SelectList(db.Grado, "descr_tipo_grado", "descr_tipo_grado").ToList();
            List<SelectListItem> tamano = new SelectList(db.TamanoMax, "descr_tamano_maximo", "descr_tamano_maximo").ToList();
            List<SelectListItem> cemento = new SelectList(db.Cemento, "etiqueta", "etiqueta").ToList();
            List<SelectListItem> colocacion = new SelectList(db.Colocacion, "descr_colocacion", "descr_colocacion").ToList();
            List<SelectListItem> hormigon = new SelectList(db.Hormigon, "item_code", "descr").ToList();
            List<SelectListItem> tipoHormigon = new SelectList(db.TipoHormigon, "descr_tipo", "descr_tipo").ToList();
            List<SelectListItem> nivelConfianza = new SelectList(db.NivelConfianza, "descr_nivel_confianza", "descr_nivel_confianza").ToList();
            List<SelectListItem> conos = new SelectList(db.Cono, "descr_cono", "descr_cono").ToList();
            List<SelectListItem> obra = new SelectList(db.Obra, "nombreObra", "nombreObra").ToList();
            List<SelectListItem> centros = new List<SelectListItem>();
            List<Edad> edadR = db.Edad.ToList();
           
            foreach (Edad edades in edadR)
            {
                string sinR = "";

                if (edades.descr_edad.Length >= 3)
                {
                    sinR = edades.descr_edad.Substring(1, 2);
                }
                else
                {
                    sinR = edades.descr_edad.Substring(1, 1);
                }
                edades.descr_edad = sinR;
            }
            List<string> asd = edadR.Select(c => c.descr_edad).Distinct().ToList();
            List<SelectListItem> edad = asd.Select(x => new SelectListItem { Text = x, Value = x}).ToList();

            //build the centro dropdown list depending on rol of usuario.
            var guias = new List<GuiaDespacho>();
            if (User.IsInRole("AdminAres") || User.IsInRole("UsuarioNuevo"))
            {
                centros = new SelectList(db.Centro, "codigoCentro", "descr").ToList();
            }
            else if (User.IsInRole("JefePlanta"))
            {
                //get centros from jefe planta:
                var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
                var idCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "idUser").Select(c => c.Value).FirstOrDefault());
                List<string> cod_Centros = db.Usuario.Where(u => u.idUser == idCurrentUser).FirstOrDefault().cod_centros;
                guias = db.GuiaDespacho.Include(g => g.obra).Where(g => cod_Centros.Contains(g.Centro)).ToList();
            

            List<string> check_double = new List<string>();
          
            for (int i = 0; i< guias.Count(); i++)
            {
                var index = centros.Count();
                var codCentro = guias[i].Centro;
                if (!check_double.Contains(codCentro))
                {
                    string descr_centro = db.Centro.Where(c => c.codigoCentro == codCentro).FirstOrDefault().descr;
                    string text = "(" + codCentro + ") - " + descr_centro;
                    centros.Insert(index, (new SelectListItem { Text = text, Value = codCentro }));
                    check_double.Add(codCentro);
                }
            }

            }

            centros.Insert(0, (new SelectListItem { Text = "", Value = null }));
            grados.Insert(0, (new SelectListItem { Text = "", Value = null }));
            tamano.Insert(0, (new SelectListItem { Text = "", Value = null }));
            cemento.Insert(0, (new SelectListItem { Text = "", Value = null }));
            colocacion.Insert(0, (new SelectListItem { Text = "", Value = null }));
            hormigon.Insert(0, (new SelectListItem { Text = "", Value = null }));
            tipoHormigon.Insert(0, (new SelectListItem { Text = "", Value = null }));
            nivelConfianza.Insert(0, (new SelectListItem { Text = "", Value = null }));
            conos.Insert(0, (new SelectListItem { Text = "", Value = null }));
            edad.Insert(0, (new SelectListItem { Text = "", Value = null }));
            obra.Insert(0, (new SelectListItem { Text = "", Value = null }));

            sFields.obra = obra;
            sFields.centros = centros;
            sFields.grados = grados;
            sFields.tamanoMax = tamano;
            sFields.cemento = cemento;
            sFields.colocacion = colocacion;
            sFields.hormigon = hormigon;
            sFields.tipoHormigon = tipoHormigon;
            sFields.nivelConfianza = nivelConfianza;
            sFields.conos = conos;
            sFields.edad = edad;

            log.Info("GenerarReporte(out)");
            return View(sFields);
        }
        
        //Petición con filtros trabajando
        [HttpPost]
        [CustomAuthorize(Roles = "AdminAres, JefePlanta, UsuarioNuevo, ConsultaReporte")]
        public ActionResult ReporteTable(string centros, string obra, string grado, string tipoHormigon, string tamanoMax, string nivelConfianza, string cemento, string conos, string colocacion, string edad, string numGuia, string toFecha, string fromFecha, string hormigon)
        {
           
            log.Info("ReporteTable_Post(in)");
            InformeResultados informe = makeInforme(centros, obra, grado, tipoHormigon, tamanoMax, nivelConfianza, cemento, conos, colocacion, edad, numGuia, toFecha, fromFecha, hormigon);
            log.Info("ReporteTable_Post(out)");
            return PartialView(informe.tablaInforme);
        }

        [HttpPost]
        [CustomAuthorize(Roles = "AdminAres, JefePlanta, UsuarioNuevo, ConsultaReporte")]
        public ActionResult exportToExcel(string centros, string obra, string grado, string tipoHormigon, string tamanoMax, string nivelConfianza, string cemento, string conos, string colocacion, string edad, string numGuia, string toFecha, string fromFecha, string hormigon)
        {
            log.Info("exportToExcel_Post(in)");
            InformeResultados informe = makeInforme(centros, obra, grado, tipoHormigon, tamanoMax, nivelConfianza, cemento, conos, colocacion, edad, numGuia, toFecha, fromFecha, hormigon);

            var dataToExport = informe.tablaInforme;

            DirectoryInfo excelsFolder = new DirectoryInfo(Server.MapPath("/Content/tmp_excels"));
            FileInfo newFile = new FileInfo(excelsFolder.FullName + @"\reporte.xlsx");
            if (newFile.Exists)
            {
                newFile.Delete();  // ensures we create a new excel (reporte.xlxs is a temporary file)
                newFile = new FileInfo(excelsFolder.FullName + @"\reporte.xlsx");
            }

            FileInfo templateFile = new FileInfo(excelsFolder.FullName + @"\FormatTemplate.xlsx");
            if (templateFile.Exists)
            {
                templateFile = new FileInfo(excelsFolder.FullName + @"\FormatTemplate.xlsx");
            }
            using (ExcelPackage package = new ExcelPackage(newFile))
            {
                using (ExcelPackage packegeTemplate = new ExcelPackage(templateFile))
                {
                    // add a new worksheet to the empty workbook
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("pagina1");

                    var numberOfCol = dataToExport.Columns.Count;
                    //Add headers
                    for (int i = 1; i <= numberOfCol; i++)
                    { 
                        worksheet.Cells[1, i].StyleName = packegeTemplate.Workbook.Worksheets[1].Cells[1, i].StyleName;
                        worksheet.Column(i).Style.Border = packegeTemplate.Workbook.Worksheets[1].Column(i).Style.Border;
                        worksheet.Column(i).Style.Fill = packegeTemplate.Workbook.Worksheets[1].Column(i).Style.Fill;
                        worksheet.Column(i).Style.Font = packegeTemplate.Workbook.Worksheets[1].Column(i).Style.Font;
                        worksheet.Column(i).Style.Numberformat = packegeTemplate.Workbook.Worksheets[1].Column(i).Style.Numberformat;
                        worksheet.Column(i).Style.HorizontalAlignment = packegeTemplate.Workbook.Worksheets[1].Column(i).Style.HorizontalAlignment;
                        worksheet.Column(i).Style.VerticalAlignment = packegeTemplate.Workbook.Worksheets[1].Column(i).Style.VerticalAlignment;
                        worksheet.Cells[1, i].Style.Numberformat = packegeTemplate.Workbook.Worksheets[1].Cells[1, i].Style.Numberformat;
                        worksheet.Cells[1, i].Style.HorizontalAlignment = packegeTemplate.Workbook.Worksheets[1].Cells[1, i].Style.HorizontalAlignment;
                        worksheet.Cells[1, i].Style.Border = packegeTemplate.Workbook.Worksheets[1].Cells[1, i].Style.Border;
                        worksheet.Cells[1, i].Style.Fill = packegeTemplate.Workbook.Worksheets[1].Cells[1, i].Style.Fill;
                        worksheet.Cells[1, i].Style.Font = packegeTemplate.Workbook.Worksheets[1].Cells[1, i].Style.Font;
                        worksheet.Cells[1, i].Value = dataToExport.Columns[i - 1].Caption;
                    }

                    //Add datas
                    for (int i = 0; i < dataToExport.Rows.Count; i++)
                    {
                        var row = dataToExport.Rows[i]; 
                        for (int j = 1; j <= numberOfCol; j++)
                        {
                            worksheet.Cells[i + 2, j].StyleName = packegeTemplate.Workbook.Worksheets[1].Cells[2, j].StyleName;
                            worksheet.Cells[i + 2, j].Style.Numberformat = packegeTemplate.Workbook.Worksheets[1].Cells[ 2, j].Style.Numberformat;
                            worksheet.Cells[i + 2, j].Style.HorizontalAlignment = packegeTemplate.Workbook.Worksheets[1].Cells[ 2, j].Style.HorizontalAlignment;
                            worksheet.Cells[i + 2, j].Style.Border = packegeTemplate.Workbook.Worksheets[1].Cells[ 2, j].Style.Border;
                            worksheet.Cells[i + 2, j].Style.Fill = packegeTemplate.Workbook.Worksheets[1].Cells[ 2, j].Style.Fill;
                            worksheet.Cells[i + 2, j].Style.Font = packegeTemplate.Workbook.Worksheets[1].Cells[2, j].Style.Font;
                            worksheet.Cells[i + 2, j].Value = row[j - 1].ToString().Trim();
                         
                        }
                    }
                    worksheet.Cells.AutoFitColumns(0);//Autofit columns for all cells
                   // var abc = worksheet.Column(1).Style.Numberformat.Format;
                    //worksheet.Column(1).Style.Numberformat.Format = "dd-MM-yyyy";
                    //worksheet.Cells[1,1].Style.Numberformat.Format = "General";
                    worksheet.View.PageLayoutView = false;
                    package.Workbook.Properties.Title = "Reporte";
                    package.Workbook.Properties.Author = "ARES - CBB";
                    package.Workbook.Properties.Comments = "";
                    package.Save();
                }
                log.Info("exportToExcel_Post(out)");
                return View("ReporteExcel");
            }
        }

        public ActionResult exportToExcel()
        {
            log.Info("exportToExcel(in-out)");
            return View("ReporteExcel");
        }
        // hace el  informe 
        [NonAction]
        public InformeResultados makeInforme(string centros, string obra, string grado, string tipoHormigon, string tamanoMax, string nivelConfianza, string cemento, string conos, string colocacion, string edad, string numGuia, string toFecha, string fromFecha, string hormigon)
        {
            log.Info("makeInforme(in)");

            InformeResultados informe = new InformeResultados();

            informe.fechaInicio = string.IsNullOrEmpty(fromFecha) ? DateTime.Now.Date.AddDays(-7).ToString() : fromFecha;
            informe.fechaFin = string.IsNullOrEmpty(toFecha) ? DateTime.Now.Date.ToString() : toFecha;
            informe.centro = string.IsNullOrEmpty(centros) ? null : centros;
            informe.cod_obra = string.IsNullOrEmpty(obra) ? null : obra;
            informe.grado = string.IsNullOrEmpty(grado) ? null : grado;
            informe.tipo_hormigon = string.IsNullOrEmpty(tipoHormigon) ? null : tipoHormigon;
            informe.tamano_maximo = string.IsNullOrEmpty(tamanoMax) ? null : tamanoMax;
            informe.nivel_confianza = string.IsNullOrEmpty(nivelConfianza) ? null : nivelConfianza;
            informe.cemento = string.IsNullOrEmpty(cemento) ? null : cemento;
            informe.cono = string.IsNullOrEmpty(conos) ? null : conos;
            informe.colocacion = string.IsNullOrEmpty(colocacion) ? null : colocacion;
            informe.edad = string.IsNullOrEmpty(edad) ? null : edad;
            informe.guia = string.IsNullOrEmpty(numGuia) ? null : numGuia;
            informe.hormigon = string.IsNullOrEmpty(hormigon) ? null : hormigon;

            if (User.IsInRole("AdminAres")|| User.IsInRole("UsuarioNuevo") || User.IsInRole("ConsultaReporte"))
            {
                informe.centro_usuario = new List<string>();
            }
            else if (User.IsInRole("JefePlanta"))
            {
                var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
                var idCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "idUser").Select(c => c.Value).FirstOrDefault());
                List<string> cod_Centros = db.Usuario.Where(u => u.idUser == idCurrentUser).FirstOrDefault().cod_centros;
                informe.centro_usuario = cod_Centros;
            }
            try
            {
                string str;
                str = "";
                str += "\nFechaInicio = " + (informe.fechaInicio ?? string.Empty);
                str += "\nFechaFin=" + (informe.fechaFin ?? string.Empty);
                str += "\nCentro=" + (informe.centro ?? string.Empty);
                str += "\nCemento=" + (informe.cemento ?? string.Empty);
                str += "\nCodObra=" + (informe.cod_obra ?? string.Empty);
                str += "\nColocacion=" + (informe.colocacion ?? string.Empty);
                str += "\nCono=" + (informe.cono ?? string.Empty);
                str += "\nEdad=" + (informe.edad ?? string.Empty);
                str += "\nGrado=" + (informe.grado ?? string.Empty);
                str += "\nGuia=" + (informe.guia ?? string.Empty);
                str += "\nHormigon=" + (informe.hormigon ?? string.Empty);
                str += "\nTamano_maximo=" + (informe.tamano_maximo ?? string.Empty);
                str += "\ntipo_hormigon=" + (informe.tipo_hormigon ?? string.Empty);
                log.Info("Se llama a informe.ejecutarInforme():" + str);
                informe.ejecutarInforme();

                log.Info(string.Format("Se obtuebieron {0} filas:", informe.tablaInforme.Rows.Count.ToString()) );
            }
            catch (Exception ex)
            {
                string str;
                str = "[dbo].[spGetInformeResultado]";
                str += "\nFechaInicio = " + (informe.fechaInicio ?? string.Empty);
                str += "\nFechaFin=" + (informe.fechaFin ?? string.Empty);
                str += "\nCentro=" + (informe.centro ?? string.Empty);
                str += "\nCemento=" + (informe.cemento ?? string.Empty);
                str += "\nCodObra=" + (informe.cod_obra ?? string.Empty);
                str += "\nColocacion=" + (informe.colocacion ?? string.Empty);
                str += "\nCono=" + (informe.cono ?? string.Empty);
                str += "\nEdad=" + (informe.edad ?? string.Empty);
                str += "\nGrado=" + (informe.grado ?? string.Empty);
                str += "\nGuia=" + (informe.guia ?? string.Empty);
                str += "\nHormigon=" + (informe.hormigon ?? string.Empty);
                str += "\nTamano_maximo=" + (informe.tamano_maximo ?? string.Empty);
                str += "\ntipo_hormigon=" + (informe.tipo_hormigon ?? string.Empty);
                log.Error("Excepción en informe.ejecutarInforme():" + ex.Message.ToString() + "\n" + str);


            }
           
            log.Info("makeInforme(out)");
            return informe;
        }

        //funcion usada????
        public ActionResult CargaPlanta(int id)
        {
            var model = new CargaPlantaViewModel();

            string Conexion = System.Configuration.ConfigurationManager.ConnectionStrings["ConnectionCMD"].ToString();

            SqlConnection conn = new SqlConnection(Conexion);
            conn.Open();
            SqlDataReader rdr = null;
            try
            {
                SqlCommand cmd = new SqlCommand("p_consulta_encabezado_carga_en_planta", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@guia", id));

                rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    model.numeroGuia = (string)rdr[0];
                    model.fecha = (string)rdr[1];
                    model.horaInicio = (rdr[2] == DBNull.Value ? "" : (string)rdr[2]);
                    model.horaTermino = (rdr[3] == DBNull.Value ? "" : (string)rdr[3]);
                    model.hormigon = (rdr[4] == DBNull.Value ? "" : (string)rdr[4]);
                    model.centro = (rdr[5] == DBNull.Value ? "" : (string)rdr[5]);
                    model.planta = (rdr[6] == DBNull.Value ? "" : (string)rdr[6]);
                    model.cantidadCarga = (rdr[7] == DBNull.Value ? "" : Convert.ToString(rdr[7]));

                    rdr.Close();
                }
            }
            finally
            {
                //InsertButton.Enabled = false;
                if (rdr != null)
                {
                    rdr.Close();
                }

                if (conn != null)
                {
                    conn.Close();
                }
            }

            conn = new SqlConnection(Conexion);
            conn.Open();

            string Qry = "p_consulta_detalle_carga_en_planta";

            SqlCommand cmd1 = new SqlCommand(Qry, conn);
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.CommandTimeout = 180;

            cmd1.Parameters.Add(new SqlParameter("@guia", id));

            SqlDataReader rdrx = cmd1.ExecuteReader();

            while (rdrx.Read())
                model.componentes.Add(new CargaPlantaViewModel.ComponenteViewModel
                {
                    nombre = (string)rdrx[0],
                    cargaExigida = string.Format("{0:0.0}", rdrx[1]),
                    cargaReal = string.Format("{0:0.0}", rdrx[2]),
                    variacion = string.Format("{0:0.0}", rdrx[3]),
                    cargaExigidaUnitaria = string.Format("{0:0.0}", rdrx[4]),
                    cargaRealUnitaria = string.Format("{0:0.0}", rdrx[5]),
                    cantidadActual = string.Format("{0:0.0}", rdrx[6]),
                    porcentajeHumedad = (rdrx[7] == DBNull.Value ? "" : string.Format("{0:0.0}", rdrx[7])),
                    tipoCarga = (string)rdrx[8]
                });

            return View(model);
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
