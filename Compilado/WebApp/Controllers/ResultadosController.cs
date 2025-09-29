using CBB_ARES.Extensions;
using CBB_ARES.Models;
using CBB_ARES.Models.ViewModels;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using static CBB_ARES.Models.ViewModels.ExcelResultadosViewModel;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class ResultadosController : Controller
    {
        private _Contexto db = new _Contexto();
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        // GET: Resultados
        [CustomAuthorize(Roles = "AdminLab, IngresoResultados")]
        public ActionResult Index()
        {
            log.Info("Index(in - out)");
            return View();
        }
        [CustomAuthorize(Roles = "AdminLab, IngresoResultados")]
        public ActionResult ExcelPaso1()
        {
            log.Info("ExcelPaso1(in)");
            int numeroDeMeses = Int32.Parse(System.Configuration.ConfigurationManager.AppSettings["mesesAtrasIncluidosEnExcel"].Replace("-",""));
            ViewBag.fecha = numeroDeMeses;
            log.Info("ExcelPaso1(out)");
            return View();
        }
        [CustomAuthorize(Roles = "AdminLab, IngresoResultados")]
        public ActionResult ExcelPaso2(DateTime Desde, DateTime Hasta)
        {
            log.Info("ExcelPaso2(in)");
            //generated excel must contain the last X months of muestras for the given lab.
            var numeroDeMeses = Int32.Parse(System.Configuration.ConfigurationManager.AppSettings["mesesAtrasIncluidosEnExcel"]);
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idLabCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());

            var lab = db.Laboratorio.Find(idLabCurrentUser);

            var listMuestras = db.Muestra
                .Where(c => c.fechaMuestra >= Desde && c.fechaMuestra <= Hasta && c.idLab == idLabCurrentUser)
                .Include(C => C.guia)
                .Include(C => C.guia.obra)
                .Include(c => c.probeta)
                .OrderBy(c => c.fechaMuestra)
                .ToList();

            List<GuiaDespacho> listGuias = new List<GuiaDespacho>();
            List<Obra> listObras = new List<Obra>();

            Dictionary<int, List<int>> colResist = new Dictionary<int, List<int>>();
            Dictionary<int, List<int>> colDens = new Dictionary<int, List<int>>();
            initDict(colResist, colDens);

            FileInfo modelFile = new FileInfo(Server.MapPath("/Content/plantilla_model/resultados.xlsx"));
            using (ExcelPackage excel = new ExcelPackage(modelFile))
            {
                ExcelWorksheet worksheet = excel.Workbook.Worksheets[1];

                //populate excel sheet with value from the lab
                for (int i = 0; i < listMuestras.Count(); i++)
                {
                    var muestra = listMuestras.ElementAt(i);
                    var guia = listMuestras.ElementAt(i).guia;
                    var obra = listMuestras.ElementAt(i).guia.obra;
                    
                    //Centro column;
                    int col = 1;
                    worksheet.Cells[i + 2, col].Value = guia.Centro;

                    //Numero de certificado
                    col = 2;
                    if(muestra.numeroCertificado != "0" || muestra.numeroCertificado != "" || muestra.numeroCertificado != null)
                    {
                        worksheet.Cells[i + 2, col].Value = muestra.numeroCertificado;
                    }

                    //#Muestra column
                    col = 3;
                    worksheet.Cells[i + 2, col].Value = muestra.numeroMuestra;

                    //Fecha column
                    col = 4;
                    worksheet.Cells[i + 2, col].Value = muestra.fechaMuestra;
                    //worksheet.Cells[i + 2, col].Style.Numberformat.Format

                    //TODO codigo: codigo de que?
                    col = 5;
                    worksheet.Cells[i + 2, col].Value = guia.codigoHormigon;
                    //Tipo de hormigon column
                    col = 6;
                    worksheet.Cells[i + 2, col].Value = guia.nombreProducto;

                    //Laboratorio column
                    col = 7;
                    worksheet.Cells[i + 2, col].Value = lab.razonSocial;

                    //Cono column
                    col = 8;
                    worksheet.Cells[i + 2, col].Value = muestra.asentamiento.Replace(".", ",");

                    //probeta column
                    col = 9;
                    worksheet.Cells[i + 2, col].Value = muestra.tipoProbeta;
                    
                    //Codigo obra column
                    col = 24;
                    worksheet.Cells[i + 2, col].Value = obra.codObra;

                    //guia de despacho column
                    col = 25;
                    worksheet.Cells[i + 2, col].Value = guia.numeroGuia;

                    //empresa constructora column
                    col = 26;
                    worksheet.Cells[i + 2, col].Value = obra.nombreCliente;

                    //Nombre de obra column
                    col = 27;
                    worksheet.Cells[i + 2, col].Value = obra.nombreObra;

                    //T°Ambiente column
                    col = 41;
                    worksheet.Cells[i + 2, col].Value = muestra.tAmbiente;

                    //T°Hormigon Column
                    col = 42;
                    worksheet.Cells[i + 2, col].Value = muestra.tHormigon;

                    //Laboratorista column
                    col = 43;
                    worksheet.Cells[i + 2, col].Value = muestra.muestreadoPor;

                    //H.Ext.Muestra column : TODO: a verificar
                    col = 44;
                    worksheet.Cells[i + 2, col].Value = muestra.horaMuestra;
                    /*Código nuevo*/
                    col = 45;
                    worksheet.Cells[i + 2, col].Value = muestra.linkToCertificado;
                    /*Código nuevo*/

                    //Resistance and density columns
                    //Theses dictionnaries are used to map the edad/number of each probeta with the number of corresponding column in the excel file.
                    //The structure is dic(numColumn, { edad, number}). dictinaries are initiatied with the initDict function.
                    
                    foreach(Probeta p in listMuestras.ElementAt(i).probeta)
                    {
                        putProbInCell2(i + 2, p, worksheet, colResist, colDens);
                    }

                    //foreach(int c in colResist.Keys)
                    //{

                    //    putProbResInCell(i + 2, c, worksheet, colResist[c].ElementAt(0), colResist[c].ElementAt(1), muestra.idMuestra);
                    //}

                    //foreach (int c in colDens.Keys)
                    //{
                    //    putProbDensInCell(i + 2, c, worksheet, colDens[c].ElementAt(0), colDens[c].ElementAt(1), muestra.idMuestra);
                    //}
                }/* fin del for listMuestras */

                if (listMuestras.Count() != 0)
                {
                    worksheet.Cells[2, 2, listMuestras.Count() + 1, 2].Style.Locked = false;
                    worksheet.Cells[2, 10, listMuestras.Count() + 1, 20].Style.Locked = false;
                    worksheet.Cells[2, 22, listMuestras.Count() + 1, 23].Style.Locked = false;
                    worksheet.Cells[2, 28, listMuestras.Count() + 1, 40].Style.Locked = false;
                    /*Código nuevo*/
                    worksheet.Cells[2, 45, listMuestras.Count() + 1, 45].Style.Locked = false;
                    /*Código nuevo*/
                    worksheet.Cells[2, 2, listMuestras.Count() + 1, 2].Style.Fill.PatternType = ExcelFillStyle.DarkGray;
                    worksheet.Cells[2, 2, listMuestras.Count() + 1, 2].Style.Fill.BackgroundColor.SetColor(Color.AliceBlue);
                    worksheet.Cells[2, 10, listMuestras.Count() + 1, 20].Style.Fill.PatternType = ExcelFillStyle.DarkGray;
                    worksheet.Cells[2, 10, listMuestras.Count() + 1, 20].Style.Fill.BackgroundColor.SetColor(Color.AliceBlue);
                    worksheet.Cells[2, 22, listMuestras.Count() + 1, 23].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[2, 22, listMuestras.Count() + 1, 23].Style.Fill.BackgroundColor.SetColor(Color.AliceBlue);
                    worksheet.Cells[2, 28, listMuestras.Count() + 1, 40].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[2, 28, listMuestras.Count() + 1, 40].Style.Fill.BackgroundColor.SetColor(Color.AliceBlue);
                    /*Código nuevo*/
                    worksheet.Cells[2, 45, listMuestras.Count() + 1, 45].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[2, 45, listMuestras.Count() + 1, 45].Style.Fill.BackgroundColor.SetColor(Color.AliceBlue);
                    /*Código nuevo*/
                }

                //set hidden date in excel in order to validate date when data is integrated.
                worksheet.Cells[1, 100].Value = DateTime.Now;
                worksheet.Column(100).Hidden = true;

                //worksheet.Protection.IsProtected = true;
                string password = System.Configuration.ConfigurationManager.AppSettings["contrasenaExcelResultados"];
                worksheet.Protection.SetPassword(password);

                //worksheet.Cells.AutoFitColumns(0);

                //new directory
                var outPutDir = new DirectoryInfo(Server.MapPath("/Content/tmp_excels/"));
                string fileName = outPutDir + "resultados.xlsx";

                Byte[] bin = excel.GetAsByteArray();
                System.IO.File.WriteAllBytes(fileName, bin);
                //excel.Save();
            }
            ViewBag.linkToExcel = Server.MapPath("/Content/tmp_excels/resultados.xlsx");
            log.Info("ExcelPaso2(out)");
            return View();
        }

        [CustomAuthorize(Roles = "AdminLab, IngresoResultados")]
        public ActionResult ExcelPaso3()
        {
            log.Info("ExcelPaso3(in - out)");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminLab, IngresoResultados")]
        public ActionResult ExcelPaso3(HttpPostedFileBase resultados)
        {
            log.Info("ExcelPaso3_Post(in)");
            if (resultados == null)
            {
                log.Info("ExcelPaso3_Post(out)");
                return View();
            }
            //var modelStateErrors = this.ModelState.Keys.SelectMany(key => this.ModelState[key].Errors);
            if (ModelState.IsValid)
            {
                var file = resultados;
                var ext = Path.GetExtension(file.FileName);
                var fileName = "tmpResultToCheck" + ext;
                var path = Path.Combine(Server.MapPath("/Content/tmp_excels"), fileName);
                file.SaveAs(path);

                //First of all we check date from excel and compare with date from today
                FileInfo excelFile = new FileInfo(path);
                using (ExcelPackage excel = new ExcelPackage(excelFile))
                {
                    ExcelWorksheet sheet = excel.Workbook.Worksheets[1];
                    var date_from_excel = sheet.Cells[1, 100].Value;
                    var castedDateExcel = Convert.ToDateTime(date_from_excel);
                    if (castedDateExcel.Date != DateTime.Now.Date)
                    {
                        //prevent from analysing excel file
                        log.Info("ExcelPaso3_Post(out)");
                        //return View("ExcelRejected");
                    }
                }
                ExcelResultadosViewModel result = ValidateExcel(path);
                log.Info("ExcelPaso3_Post(out)");
                return View("ExcelPaso4", result);
            }
            log.Info("ExcelPaso3_Post(out)");
            return View();
        }
        public JsonResult ValidarFechas(DateTime Desde, DateTime Hasta)
        {
            string mensaje = "";
            int numeroDeMeses = Int32.Parse(System.Configuration.ConfigurationManager.AppSettings["mesesAtrasIncluidosEnExcel"]);
            DateTime fechaAtras = Hasta.AddMonths(numeroDeMeses);
            
            
            if ( Desde < fechaAtras)
            {
                mensaje = "El rango de fechas no debe superar los " + numeroDeMeses.ToString().Replace("-","") + " Meses";
            }
            return Json(mensaje, JsonRequestBehavior.AllowGet);
        }
        [NonAction]
        //used in ExcelPaso2 method to add resistance tests already existing
        //Utilizado en el método ExcelPaso2 para añadir pruebas de resistencia ya existentes
        private void putProbResInCell(int row, int col, ExcelWorksheet sheet, int edad, int numProb, int idMuestra)
        {
            log.Info("putProbResInCell(in)");
            Probeta prob = new Probeta();

            try
            {
                prob = db.Probeta
                .Where(p => p.idMuestra == idMuestra && p.edadEnsayo == edad && p.numDistinctProbeta == numProb)
                .FirstOrDefault();
            }
            catch (Exception e)
            {
                log.Error(e.Message);
            }
            //cargar los datos al excel de resultados de pruebas anteriores
            if (prob != null)
            {
                sheet.Cells[row, col].Value = prob.resistencia;
            }
            log.Info("putProbResInCell(out)");
        }

        //used in ExcelPaso2 method to add density tests already existing
        [NonAction]
        private void putProbDensInCell(int row, int col, ExcelWorksheet sheet, int edad, int numProb, int idMuestra)
        {
            log.Info("putProbDensInCell(in)");
            Probeta prob = new Probeta();

            try
            {
                prob = db.Probeta
                .Where(p => p.idMuestra == idMuestra && p.edadEnsayo == edad && p.numDistinctProbeta == numProb)
                .FirstOrDefault();

                if (prob != null)
                {
                    sheet.Cells[row, col].Value = prob.densidad;
                }
            }
            catch (Exception e)
            {
                log.Error(e.Message);
            }

            log.Info("putProbDensInCell(out)");
        }

        private void putProbResInCell2(int row, int col, ExcelWorksheet sheet, int edad, int numProb, int idMuestra)
        {
            log.Info("putProbResInCell(in)");
            Probeta prob = new Probeta();

            try
            {
                prob = db.Probeta
                .Where(p => p.idMuestra == idMuestra && p.edadEnsayo == edad && p.numDistinctProbeta == numProb)
                .FirstOrDefault();
            }
            catch (Exception e)
            {
                log.Error(e.Message);
            }
            //cargar los datos al excel de resultados de pruebas anteriores
            if (prob != null)
            {
                sheet.Cells[row, col].Value = prob.resistencia;
            }
            log.Info("putProbResInCell(out)");
        }

        //used in ExcelPaso2 method to add density tests already existing
        [NonAction]
        private void putProbInCell2(int row, Probeta p, ExcelWorksheet sheet, Dictionary<int, List<int>> colResist, Dictionary<int, List<int>> colDens)
        {
            log.Info("putProbDensInCell(in)");

            try
            {
                int numColDens = colDens
                               .Where(c => c.Value[0] == p.edadEnsayo && c.Value[1] == p.numDistinctProbeta)
                               .Select(c=> c.Key)      
                               .FirstOrDefault();
                int numColResist = colResist
                               .Where(c => c.Value[0] == p.edadEnsayo && c.Value[1] == p.numDistinctProbeta)
                               .Select(c => c.Key)
                               .FirstOrDefault();
                sheet.Cells[row, numColDens].Value = p.densidad;
                sheet.Cells[row, numColResist].Value = p.resistencia;
            }
            catch (Exception e)
            {
                log.Error(e.Message);
            }

            log.Info("putProbDensInCell(out)");
        }

        [NonAction]
        private ExcelResultadosViewModel ValidateExcel(string path)
        {
            log.Info("ValidateExcel(in)");

            //transform from object to list<objt>
            List<Change> listChanges = new List<Change>();
            List<AddValue> listNewValues = new List<AddValue>();
            List<Error> listErrors = new List<Error>();

            var result = new ExcelResultadosViewModel();

            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idLabCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
            List<int> numsMuestras = (from m in db.Muestra where m.idLab == idLabCurrentUser select m.numeroMuestra).ToList();

            FileInfo excelFile = new FileInfo(path);
            using(ExcelPackage excel = new ExcelPackage(excelFile))
            {
                ExcelWorksheet sheet = excel.Workbook.Worksheets[1];

                //Count number of rows
                int colMuestra = 3;
                int row = 2;
                int numberRows = 0;
                while (sheet.Cells[row,colMuestra].Value != null)
                {
                    numberRows++;
                    row++;
                }
                result.numberOfRows = numberRows;

                for (int i = 0; i < numberRows; i++)
                {
                    //Get muestra
                    try
                    { 
                        int numMuestra;
                        try
                        {
                            numMuestra = Convert.ToInt32(sheet.Cells[i + 2, colMuestra].Value);
                        }
                        catch (FormatException)
                        {
                            var err = new Error();
                            err.muestraInList = false;
                            err.linea = i + 2;
                            err.mensaje = "formato de muestra no es numérico";
                            listErrors.Add(err);
                            continue;
                        }
                        //int numMuestra = Convert.ToInt32(sheet.Cells[i + 2, colMuestra].Value);
                        if (!(numsMuestras.Contains(numMuestra)))
                        {
                            var err = new Error();
                            err.muestraInList = false;
                            err.linea = i + 2;
                            err.mensaje = "Usuario no pertenece a laboratorio que pertenece la muestra o muestra no existe";
                            listErrors.Add(err);
                            continue;
                        }

                        //obtiene muestra y compara 
                        Muestra muestra = null;
                        try
                        {
                            muestra = db.Muestra.Where(m => m.numeroMuestra == numMuestra && m.idLab == idLabCurrentUser).Include(c => c.probeta).FirstOrDefault();
                        }
                        catch (InvalidOperationException)
                        {
                            var err = new Error();
                            err.muestraInList = true;
                            err.linea = i + 2;
                            err.mensaje = "Usuario no pertenece a laboratorio que pertenece la muestra o muestra no existe";
                            listErrors.Add(err);
                            continue;
                        }
                        

                        //theses dictionnaries are used to map the edad/number of each probeta with the number of corresponding column in the excel file.
                        //The structure is dic(numColumn, { edad, number}).
                        Dictionary<int, List<int>> colResist = new Dictionary<int, List<int>>();
                        Dictionary<int, List<int>> colDens = new Dictionary<int, List<int>>();
                        initDict(colResist, colDens);

                        foreach (int col in colResist.Keys)
                        {
                            var valExcel = sheet.Cells[i + 2, col].Value;
                            if (valExcel != null)
                            {
                                updateProbetaDb(i + 2, col, colResist[col].ElementAt(0), colResist[col].ElementAt(1), Convert.ToString(valExcel), muestra, listChanges, listNewValues, listErrors, 1);
                            }
                        }

                        foreach (int col in colDens.Keys)
                        {
                            var valExcel = sheet.Cells[i + 2, col].Value;
                            if (valExcel != null)
                            {
                                updateProbetaDb(i + 2, col, colDens[col].ElementAt(0), colDens[col].ElementAt(1), Convert.ToString(valExcel), muestra, listChanges, listNewValues, listErrors, 2);

                            }
                        }
                        try
                        {
                            muestra.linkToCertificado = sheet.Cells[i + 2, 45].Value == null? null: sheet.Cells[i + 2, 45].Value.ToString();
                            muestra.numeroCertificado = sheet.Cells[i + 2, 2].Value == null ? null : sheet.Cells[i + 2, 2].Value.ToString();
                            db.Entry(muestra).CurrentValues.SetValues(muestra);
                            db.SaveChanges();
                        }
                        catch(FormatException)
                        {
                            var err = new Error();
                            err.mensaje = "Error al actualizar link";
                            err.linea = i + 2;
                            err.muestraInList = true;
                            err.numMuestra = Convert.ToInt32(sheet.Cells[i + 2, colMuestra].Value);
                            listErrors.Add(err);
                        }
                        /*codigo nuevo*/
                        /*codigo nuevo*/
                    }
                    catch (FormatException)
                    {
                        var err = new Error();
                        err.mensaje = "Formato incorrecto de uno o más de los datos, o numero de muestra repetido";
                        err.linea = i + 2;
                        err.muestraInList = true;
                        err.numMuestra = Convert.ToInt32(sheet.Cells[i + 2, colMuestra].Value);
                        listErrors.Add(err);

                        //in the case an error occurs after one or more data have been added for a given muestra, we must cancel these changes - both in db and in change dictionary.
                        int numMuestra = Convert.ToInt32(sheet.Cells[i + 2, colMuestra].Value);
                        List<Change> changesForMuestraToDel = listChanges.Where(c => c.numMuestra == numMuestra).ToList();
                        foreach (Change c in changesForMuestraToDel)
                        {
                            Muestra m = db.Muestra.Where(ma => ma.numeroMuestra == c.numMuestra).FirstOrDefault();
                            Probeta pdb = db.Probeta
                                .Where(p => p.muestra.idMuestra == m.idMuestra)
                                .Where(p => p.edadEnsayo == c.edadProbeta)
                                .Where(p => p.numDistinctProbeta == c.numProbeta)
                                .FirstOrDefault();
                            if (c.type == "R")
                            {
                                pdb.resistencia = c.oldValue;
                            }
                            if (c.type == "D")
                            {
                                pdb.densidad = c.oldValue;
                            }
                            listChanges.Remove(c);
                        }
                        List<AddValue> addForMuestraToDel = listNewValues.Where(a => a.numMuestra == numMuestra).ToList();
                        foreach (AddValue a in addForMuestraToDel)
                        {
                            Muestra m = db.Muestra.Where(ma => ma.numeroMuestra == a.numMuestra).FirstOrDefault();
                            Probeta pdb = db.Probeta
                                .Where(p => p.muestra.idMuestra == m.idMuestra)
                                .Where(p => p.edadEnsayo == a.edadProbeta)
                                .Where(p => p.numDistinctProbeta == a.numProbeta)
                                .FirstOrDefault();
                            if (a.type == "R")
                            {
                                pdb.resistencia = null;
                            }
                            if (a.type == "D")
                            {
                                pdb.densidad = null;
                            }
                            listNewValues.Remove(a);
                        }
                        var r = i + 1;
                        continue;
                    }
                }
            }
            result.listErrors = listErrors;
            result.listNewValues = listNewValues;
            result.listChanges = listChanges;
            log.Info("ValidateExcel(out)");
            return result;
        }
        /*trabajando */
        [NonAction]
        private void updateProbetaDb(int row, int col, int edad, int numProb, string valExcelString, Muestra muestra, List<Change> listChanges, List<AddValue> listAdds, List<Error> listErrors, int tipo)
        {
            log.Info("updateProbetaDb(in)");
            string minResistencia = System.Configuration.ConfigurationManager.AppSettings["minResistencia"];
            string maxResistencia = System.Configuration.ConfigurationManager.AppSettings["maxResistencia"];
            string minDensidad = System.Configuration.ConfigurationManager.AppSettings["minDensidad"];
            string maxDensidad = System.Configuration.ConfigurationManager.AppSettings["maxDensidad"];
            var probeta = db.Probeta
                            .Where(p => p.idMuestra == muestra.idMuestra)
                            .Where(p => p.edadEnsayo == edad)
                            .Where(p => p.numDistinctProbeta == numProb)
                            .FirstOrDefault();
            if (valExcelString.Contains("."))
            {
                valExcelString = valExcelString.Replace(".", ",");
            }

            double val = Convert.ToDouble(valExcelString);
            double max = Convert.ToDouble(maxResistencia);
            double min = Convert.ToDouble(minResistencia);
            double maxden = Convert.ToDouble(maxDensidad);
            double minden = Convert.ToDouble(minDensidad);
            /*trabajando  validar el rango de resistencia */
            if ((val < min || val > max) && tipo == 1)
            {
                var err = new Error();
                err.column = col;
                err.linea = row;
                err.muestraInList = true;
                err.numMuestra = muestra.numeroMuestra;
                err.mensaje = "Valor fuera de rango, debe ser inferior a "+ maxResistencia + " y superior o igual a " + minResistencia;
                listErrors.Add(err);
                log.Info("updateProbetaDb(out)");
                return;
            }
            else if((val < minden || val > maxden) && tipo == 2)
            {
                var err = new Error();
                err.column = col;
                err.linea = row;
                err.muestraInList = true;
                err.numMuestra = muestra.numeroMuestra;
                err.mensaje = "Valor fuera de rango, debe ser inferior a " + maxDensidad + " y superior o igual a " + minDensidad;
                listErrors.Add(err);
                log.Info("updateProbetaDb(out)");
                return;

            }

            if (probeta == null)
            {
                var newProb = new Probeta();
                if (tipo == 1)
                {
                    newProb.resistencia = val;
                }
                else if (tipo == 2)
                {
                    newProb.densidad = val;
                }
                if(muestra.probeta == null)
                {
                    newProb.numeroProbeta = 1;
                }
                else
                {
                    newProb.numeroProbeta = muestra.probeta.Count() + 1;
                }
                newProb.idMuestra = muestra.idMuestra;
                newProb.numDistinctProbeta = numProb;
                newProb.edadEnsayo = edad;
                newProb.fechaEnsayo = muestra.fechaMuestra.AddDays(edad);
                db.Probeta.Add(newProb);
                db.SaveChanges();

                AddValue add = new AddValue();
                add.numMuestra = muestra.numeroMuestra;
                add.numProbeta = numProb;
                add.newValue = val;
                add.edadProbeta = edad;
                add.type = tipo == 1 ? "R" : "D";
                listAdds.Add(add);
            }
            else
            {
                switch (tipo)
                {
                    case 1:
                        if (probeta.resistencia == null)
                        {
                            AddValue add = new AddValue();
                            add.numMuestra = muestra.numeroMuestra;
                            add.numProbeta = numProb;
                            add.newValue = val;
                            add.type = "R";
                            add.edadProbeta = edad;
                            listAdds.Add(add);
                        }
                        else
                        {
                            if (probeta.resistencia != val)
                            {
                                Change ch = new Change();
                                ch.numMuestra = muestra.numeroMuestra;
                                ch.numProbeta = numProb;
                                ch.oldValue = probeta.resistencia;
                                ch.newValue = val;
                                ch.type = "R";
                                ch.edadProbeta = edad;
                                listChanges.Add(ch);
                            }
                        }
                        probeta.resistencia = val;
                        break;
                    case 2:
                        if (probeta.densidad == null)
                        {
                            AddValue add = new AddValue();
                            add.numMuestra = muestra.numeroMuestra;
                            add.numProbeta = numProb;
                            add.newValue = val;
                            add.type = "D";
                            add.edadProbeta = edad;
                            listAdds.Add(add);
                        }
                        else
                        {
                            if (probeta.densidad != val)
                            {
                                Change ch = new Change();
                                ch.numMuestra = muestra.numeroMuestra;
                                ch.numProbeta = numProb;
                                ch.oldValue = probeta.densidad;
                                ch.newValue = val;
                                ch.type = "D";
                                ch.edadProbeta = edad;
                                listChanges.Add(ch);
                            }
                        }
                        probeta.densidad = val;
                        break;
                    default:
                        break;
                }
                db.SaveChanges();
            }
            log.Info("updateProbetaDb(out)");
        }

        [NonAction]
        private void initDict(Dictionary<int, List<int>> colResist, Dictionary<int, List<int>> colDens)
        {
            log.Info("initDict(in)");
            //theses dictionnaries are used to map the edad/numero of each probeta with the number of corresponding column in the excel file.
            //The structure is dic(numColumn, { edad, numero}).

            //R-1-1
            colResist.Add(10, new List<int> { 1, 1 });

            //R-3-1
            colResist.Add(11, new List<int> { 3, 1 });

            //R-3-2
            colResist.Add(12, new List<int> { 3, 2 });

            //R-4-1
            colResist.Add(13, new List<int> { 4, 1 });

            //R-4-2
            colResist.Add(14, new List<int> { 4, 2 });

            //R-7-1
            colResist.Add(15, new List<int> { 7, 1 });

            //R-7-2
            colResist.Add(16, new List<int> { 7, 2 });

            //R-14-1
            colResist.Add(17, new List<int> { 14, 1 });

            //R-14-2
            colResist.Add(18, new List<int> { 14, 2 });

            //R-28-1
            colResist.Add(19, new List<int> { 28, 1 });

            //R-28-2
            colResist.Add(20, new List<int> { 28, 2 });

            //R-56-1
            colResist.Add(22, new List<int> { 56, 1 });

            //R-90-1
            colResist.Add(23, new List<int> { 90, 1 });

            //D-1-1
            colDens.Add(28, new List<int> { 1, 1 });

            //D-3-1
            colDens.Add(29, new List<int> { 3, 1 });

            //D-3-2
            colDens.Add(30, new List<int> { 3, 2 });

            //D-4-1
            colDens.Add(31, new List<int> { 4, 1 });

            //D-4-2
            colDens.Add(32, new List<int> { 4, 2 });

            //D-7-1
            colDens.Add(33, new List<int> { 7, 1 });

            //D-7-2
            colDens.Add(34, new List<int> { 7, 2 });

            //D-14-1
            colDens.Add(35, new List<int> { 14, 1 });

            //D-14-2
            colDens.Add(36, new List<int> { 14, 2 });

            //D-28-1
            colDens.Add(37, new List<int> { 28, 1 });

            //D-28-2
            colDens.Add(38, new List<int> { 28, 2 });

            //D-56-1
            colDens.Add(39, new List<int> { 56, 1 });

            //D-90-1
            colDens.Add(40, new List<int> { 90, 1 });

            log.Info("initDict(out)");
        }

        private int numberOfMuestraPerPages = 5;

        [CustomAuthorize(Roles = "AdminLab, IngresoResultados")]
        public ActionResult FormPaso1()
        {
            log.Info("FormPaso1(in)");
            var idCurrentLab = GetIdLab();
            DateTime fechaAntes = DateTime.Today.AddDays(-15);
            //llamada a obtener muestras pagina 1
            List<Muestra> muestras = GetMuestras(1, idCurrentLab, "", fechaAntes.ToString("dd/MM/yyyy"), DateTime.Now.ToString("dd/MM/yyyy"));
            var countMuestras = db.Muestra.Where(m => m.idLab == idCurrentLab && m.fechaMuestra > fechaAntes).Count();
            ViewBag.countMuestras = countMuestras;
            ViewBag.numberOfPage = (countMuestras / numberOfMuestraPerPages) + 1;
            ViewBag.minResistencia = System.Configuration.ConfigurationManager.AppSettings["minResistencia"];
            ViewBag.maxResistencia = System.Configuration.ConfigurationManager.AppSettings["maxResistencia"];
            ViewBag.minDensidad = System.Configuration.ConfigurationManager.AppSettings["minDensidad"];
            ViewBag.maxDensidad = System.Configuration.ConfigurationManager.AppSettings["maxDensidad"];
            ViewBag.fechaAntes = fechaAntes;
            log.Info("FormPaso1(out)");
            return View(muestras);
        }
        //llamado desde fuera del controlador  
        public PartialViewResult TableMuestraIngresoResultado(int number,string codObra,string fInicio, string fTermino)
        {
            log.Info("TableMuestraIngresoResultado(in)");
            var idCurrentLab = GetIdLab();
            //llamada a obtener pagina n
            var model = GetMuestras(number, idCurrentLab, codObra, fInicio, fTermino);

            log.Info("TableMuestraIngresoResultado(out)");
            return PartialView(model);
        }
        //buscar por código de obra
        public PartialViewResult SearchByObra(int codObra)
        {
            log.Info("SearchByObra(in)");
            var idCurrentLab = GetIdLab();
            var countMuestras = db.Muestra.Where(m => m.idLab == idCurrentLab && m.guia.obra.codObra == codObra).Count();
            ViewBag.numeroDePagina = (countMuestras / numberOfMuestraPerPages) + 1;
            var muestras = db.Muestra
                .Include(m => m.guia)
                .Include(m => m.guia.obra)
                .Where(m => m.guia.obra.codObra == codObra && m.idLab == idCurrentLab)
                .OrderByDescending(m => m.fechaMuestra)
                .Take(numberOfMuestraPerPages)
                .ToList();
            log.Info("SearchByObra(out)");
            ViewBag.countMuestras = countMuestras;
            return PartialView("TableMuestraIngresoResultado", muestras);
        }

        //buscar por rango de fecha fecha
        public PartialViewResult BuscarPorFecha(string init, string fin)
        {///trabajando........
            //log.Info("SearchByObra(in)");
            DateTime inicio = new DateTime();
            DateTime termino = new DateTime();
            if (init != "" && fin != "")
            {
                inicio = DateTime.Parse(init);
                termino = DateTime.Parse(fin);
            }
            //prueba = db.Muestra.Where(z => z.numeroMuestra == 1001).Select(m => m.fechaMuestra).FirstOrDefault();
                
            // log.Info("SearchByObra(out)");
            var idCurrentLab = GetIdLab();
            var countMuestras = db.Muestra.Where(m => m.fechaMuestra >= inicio && m.fechaMuestra <= termino && m.idLab == idCurrentLab).Count();
            ViewBag.numeroDePagina = (countMuestras / numberOfMuestraPerPages) + 1;
            var muestras = db.Muestra
                .Include(m => m.guia)
                .Include(m => m.guia.obra)
                .Where(m => m.fechaMuestra >= inicio && m.fechaMuestra <= termino && m.idLab == idCurrentLab)
                .OrderByDescending(m => m.fechaMuestra)
                .Take(numberOfMuestraPerPages)
                .ToList();
            log.Info("SearchByObra(out)");
            ViewBag.countMuestras = countMuestras;
            return PartialView("TableMuestraIngresoResultado", muestras);
        }
        [NonAction]
        public int GetIdLab() {

            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idCurrentLab = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());

            return idCurrentLab;
        }
        public PartialViewResult ShowResultados(int? idMuestra)
        {
            log.Info("ShowResultados(in)");
            Muestra m = db.Muestra.Where(c => c.idMuestra == idMuestra).FirstOrDefault();
            ViewBag.idMuestra = idMuestra;
            ViewBag.codMuestra = m.numeroMuestra;
            ViewBag.dateMuestra = m.fechaMuestra.ToString("yyyy-MM-dd");
            ViewBag.certifUploaded = m.uploadCertif;
            ViewBag.linkCertif = m.linkToCertificado;
            ViewBag.numCertif = m.numeroCertificado;
            var resultados = db.Probeta.Where(p => p.idMuestra == idMuestra).ToList();
            FormResultadosViewModel resView = new FormResultadosViewModel();
            resView.probetas = resultados;
            log.Info("ShowResultados(out)");
            return PartialView("TableProbetasMuestra", resView);
        }

        //relacionado con el paginador
        [NonAction]
        private List<Models.Muestra> GetMuestras(int page, int idLabUser, string codObra, string init, string fin)
        {
            if (codObra != "") {
                int jump = (page - 1) * numberOfMuestraPerPages;
                int codigo = int.Parse(codObra);
                var muestras = db.Muestra
                .Include(u => u.guia)
                .Include(u => u.guia.obra)
                .Where(u => u.idLab == idLabUser && u.guia.obra.codObra == codigo)
                .OrderByDescending(u => u.fechaMuestra)
                .ToList();
                var resultado = muestras.Skip(jump).Take(numberOfMuestraPerPages).ToList();
                ViewBag.countMuestras = muestras.Count();
                log.Info("GetMuestras(out)");
                return resultado;
            }
            else if(init != "" && fin != "")
            {
                int jump = (page - 1) * numberOfMuestraPerPages;
                DateTime inicio = new DateTime();
                inicio = DateTime.Parse(init);
                DateTime termino = new DateTime();
                termino = DateTime.Parse(fin);

                var muestras = db.Muestra
                .Include(u => u.guia)
                .Include(u => u.guia.obra)
                .Where(u => u.fechaMuestra >= inicio && u.fechaMuestra <= termino && u.idLab == idLabUser)
                .OrderByDescending(u => u.fechaMuestra)
                .ToList();
                var resultado = muestras.Skip(jump).Take(numberOfMuestraPerPages).ToList();
                ViewBag.countMuestras = muestras.Count();
                log.Info("GetMuestras(out)");
                return resultado;
            } else {
                //log.Info("GetMuestras(in)");
                int jump = (page - 1) * numberOfMuestraPerPages;

                var muestras = db.Muestra
                                .Include(u => u.guia)
                                .Include(u => u.guia.obra)
                                .Where(u => u.idLab == idLabUser)
                                .OrderByDescending(u => u.fechaMuestra)
                                .ToList();
                var resultado = muestras.Skip(jump).Take(numberOfMuestraPerPages).ToList();
                ViewBag.countMuestras = muestras.Count();
                log.Info("GetMuestras(out)");
                return resultado;
            }
        }
        [HttpGet]
        public JsonResult rangos()
        {
            string minResistencia = System.Configuration.ConfigurationManager.AppSettings["minResistencia"];
            string maxResistencia = System.Configuration.ConfigurationManager.AppSettings["maxResistencia"];
            string minDensidad = System.Configuration.ConfigurationManager.AppSettings["minDensidad"];
            string maxDensidad = System.Configuration.ConfigurationManager.AppSettings["maxDensidad"];
            var datos = new {maxResistencia= maxResistencia, minResistencia = minResistencia, minDensidad= minDensidad, maxDensidad = maxDensidad};
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        [CustomAuthorize(Roles = "AdminLab, IngresoResultados")]
        public ActionResult SaveDataFromForm(FormResultadosViewModel formView, HttpPostedFileBase certifFile, string numeroCertifMuestra, string linkCertif)
        {
            log.Info("SaveDataFromForm(in)");
            if (!ModelState.IsValid)
            {
                log.Info("SaveDataFromForm(out)");
                return RedirectToAction("FormPaso1");
            }

            int idMuestra = 0;
            if(formView.probetas != null)
            {
                foreach (Probeta p in formView.probetas)
                {
                    Probeta dbPr = db.Probeta.Find(p.idProbeta);
                    dbPr.resistencia = p.resistencia;
                    dbPr.densidad = p.densidad;
                    dbPr.fechaEnsayo = p.fechaEnsayo;

                    DateTime fechaMuestra = db.Muestra.Find(dbPr.idMuestra).fechaMuestra;
                    dbPr.edadEnsayo = (int)(p.fechaEnsayo - fechaMuestra).TotalDays;


                    db.Entry(dbPr).State = EntityState.Modified;
                    db.SaveChanges();
                    idMuestra = dbPr.idMuestra;
                }
            }
            //Busca Muestra por id
            Muestra muestra = db.Muestra.Find(idMuestra);
            if (muestra != null)
            {
                if (numeroCertifMuestra != "")
                {
                    muestra.numeroCertificado = numeroCertifMuestra;
                }

                if (certifFile != null && certifFile.ContentLength != 0)
                {
                    muestra.uploadCertif = true;
                    string ext = Path.GetExtension(certifFile.FileName);
                    var fileName = "Certif_" + muestra.numeroMuestra + ext;
                    var path = Path.Combine(Server.MapPath("/Content/Muestra_Certifs"), fileName);
                    certifFile.SaveAs(path);
                    muestra.linkToCertificado = "/Content/Muestra_Certifs/" + fileName;
                }
                else
                {
                    if (!muestra.uploadCertif)
                    {
                        muestra.linkToCertificado = linkCertif;
                    }
                }
                db.Entry(muestra).State = EntityState.Modified;
                db.SaveChanges();
            }
            log.Info("SaveDataFromForm(out)");
            return RedirectToAction("FormPaso1","Resultados");
        }
    }
}