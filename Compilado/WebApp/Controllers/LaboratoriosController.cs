using CBB_ARES.Extensions;
using CBB_ARES.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class LaboratoriosController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private _Contexto db = new _Contexto();

        // GET: Laboratorios
        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult Index()
        {
            log.Info("Index(in)");
            IEnumerable<Laboratorio> listLabs = db.Laboratorio.Where(m => m.visible == true);
            log.Info("Index(out)");
            return View(listLabs);
        }

        // GET: Laboratorios/Details/5
        [Authorize(Roles = "AdminAres, AdminLab")]
        public ActionResult Details(int? id)
        {
            log.Info("Details(in)");
            if (id == null)
            {
                log.Error("Details - id null");
                log.Info("Details(out)");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //if user is AdminLab, check if this is his own lab.
            if (!checkAresAdminOrLabAdmin((int)id))
            {
                log.Error("Details - usuario no autorizado");
                log.Info("Details(out)");
                return new HttpStatusCodeResult(403);
            }

            Laboratorio laboratorio = db.Laboratorio.Find(id);

            if (laboratorio == null)
            {
                log.Error("Details - objeto no encontrado");
                log.Info("Details(out)");
                return HttpNotFound();
            }

            var labView = new LaboratorioViewModel
            {
                idLaboratorio = laboratorio.idLaboratorio,
                razonSocial = laboratorio.razonSocial,
                rut = laboratorio.rut,
                pathToIcon = laboratorio.pathToIcon,
                estado = laboratorio.estado,
                certificado = laboratorio.certificado,
                direccion = laboratorio.direccion,
                telefono = laboratorio.telefono,
                cuidad = laboratorio.cuidad,
                comuna = laboratorio.comuna,
                contacto = laboratorio.contacto,
                email = laboratorio.email,
            };

            //If there are certificados in the certifcados list, we set the bool certificado to true
            List<Certificado> certifs = db.Certificadoes.Where(c => c.idLaboratorio == laboratorio.idLaboratorio).ToList();
            if(certifs.Count() > 0 && laboratorio.certificado == false)
            {
                laboratorio.certificado = true;
                db.SaveChanges();
                labView.certificado = true;
            }

            //query usuarios
            var usuarios = (from u in db.Usuario
                              where u.idLaboratorio == (int)id
                              select u).ToList();

            labView.usuarios = usuarios;

            ViewBag.isCertif = laboratorio.certificado.ToString();
            log.Info("Details(out)");
            return View(labView);
        }

        [HttpGet]
        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult Create()
        {
            log.Info("Create(in)");
            var viewLab = new LaboratorioViewModel();
            List<Usuario> users = new List<Usuario>();
            List<Certificado> certif = new List<Certificado>();

            var numberOfUsers = Int32.Parse(System.Configuration.ConfigurationManager.AppSettings["numeroMaxDeUsuariosPosiblesAlaCreacionDeLaboratorio"]);
            var numberOfCertifs = Int32.Parse(System.Configuration.ConfigurationManager.AppSettings["numeroMaxDeCertificadosPosiblesAlaCreacionDeLaboratorio"]);

            for (var i = 0; i < numberOfUsers; i++)
            {
                users.Add(null);
            }
            for (var i = 0; i < numberOfCertifs; i++)
            {
                certif.Add(null);
            }

            viewLab.usuarios = users;
            viewLab.certificados = certif;

            log.Info("Create(out)");
            return View(viewLab);
        }

        [HttpPost]
        [CustomAuthorize(Roles = "AdminAres")]
        [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public ActionResult Create_Post(LaboratorioViewModel viewLab, IEnumerable<HttpPostedFileBase> certificadosLab)
        {
            log.Info("Create_Post(in)");
            //Debug model state
            //var modelStateErrors = this.ModelState.Keys.SelectMany(key => this.ModelState[key].Errors);

            var validImageTypes = new string[]
            {
                "image/gif",
                "image/jpeg",
                "image/pjpeg",
                "image/png"
            };

            if (viewLab.iconoUpload != null && viewLab.iconoUpload.ContentLength != 0 &&
                !validImageTypes.Contains(viewLab.iconoUpload.ContentType))
            {
                ModelState.AddModelError("IconoUpload", "El formato del icono debe ser gif, jpeg or png.");
            }

            if (ModelState.IsValid)
            {
                var newLab = new Laboratorio
                {
                    idLaboratorio = viewLab.idLaboratorio,
                    razonSocial = viewLab.razonSocial,
                    rut = viewLab.rut,
                    estado = viewLab.estado,
                    certificado = viewLab.certificado,
                    direccion = viewLab.direccion,
                    telefono = viewLab.telefono,
                    cuidad = viewLab.cuidad,
                    comuna = viewLab.comuna,
                    contacto = viewLab.contacto,
                    email = viewLab.email,
                };

                if (viewLab.iconoUpload != null && viewLab.iconoUpload.ContentLength != 0)
                {
                    var file = viewLab.iconoUpload;
                    string ext = Path.GetExtension(file.FileName);
                    var fileName = "iconoLab_" + viewLab.rut + "_" + ext;

                    //- - - -old config - upload file in content folder
                    var path = Path.Combine(Server.MapPath("/Content/Lab_Icons"), fileName);
                    file.SaveAs(path);
                    var pathToDisplay = "/Content/Lab_Icons/" + fileName;
                    newLab.pathToIcon = pathToDisplay;

                    // - - - - new config - upload file in folder outside the root folder
                    //a voir :https://stackoverflow.com/questions/7249715/how-to-get-current-windows-directory-e-g-c-in-c-sharp

                    //var pathForServer = "//WIN2012/Interfaces/ARES/RecursosWeb/Lab_Icons/" + fileName;
                    //file.SaveAs(pathForServer);
                    //var pathToDisplay = "../Interfaces/ARES/RecursosWeb/Lab_Icons/" + fileName;
                    //newLab.pathToIcon = pathToDisplay;


                    //newLab.pathToIcon = pathForServer;
                }

                for (var i = 0; i< certificadosLab.Count(); i++)
                {
                    HttpPostedFileBase certif = certificadosLab.ElementAt(i);
                    if (certif != null && certif.ContentLength != 0)
                    {
                        Certificado certifNewInstance = new Certificado();
                        string ext = Path.GetExtension(certif.FileName);
                        var fileName = viewLab.razonSocial + "_" + viewLab.certificados[i].nombre + "_(" + i + ")" + ext;
                        var path = Path.Combine(Server.MapPath("/Content/Lab_Certifs"), fileName);
                        certif.SaveAs(path);
                        certifNewInstance.pathToFile = "/Content/Lab_Certifs/" + fileName;
                        certifNewInstance.nombre = viewLab.certificados[i].nombre;
                        certifNewInstance.sucursal = viewLab.cuidad + ' ' + viewLab.razonSocial;
                        newLab.certificados.Add(certifNewInstance);
                        certifNewInstance.laboratorio = newLab;
                        db.Certificadoes.Add(certifNewInstance);
                    }
                }

                foreach (Usuario user in viewLab.usuarios)
                {
                    if (user.usuario != null && user.usuario != "")
                    {
                        newLab.usuarios.Add(user);
                        user.laboratorio = newLab;
                        db.Usuario.Add(user);
                    }
                }

                //send mail to lab for the creation 
                sendMailCreationLab(newLab);

                db.Laboratorio.Add(newLab);
                db.SaveChanges();
                log.Info("Create_Post(out)");
                return RedirectToAction("Index");
            }
            log.Info("Create_Post(out)");
            return View(viewLab);
        }

        [NonAction]
        private void sendMailCreationLab(Laboratorio lab)
        {
            log.Info("sendMailCreationLab(in)");
            string receptor = lab.email;
            string strMailFrom = System.Configuration.ConfigurationManager.AppSettings["mailFrom"];
            string subject = "Creacion del laboratorio " + lab.razonSocial + "confirmada";
            string message = "Confirmacion de creacion del laboratorio " + lab.razonSocial + " con caracteristicas siguientes:\n" +
                "<br>RUT:</br>" + lab.rut + "\n" +
                "<br>Dirección:</br>" + lab.direccion + "\n" +
                "<br>Comuna:</br>" + lab.comuna + "\n" +
                "<br>Cuidad:</br>" + lab.cuidad + "\n";
            if(lab.usuarios.Count() > 0)
            {
                message += "\n <br>Usuarios:</br>\n";
                foreach(var user in lab.usuarios)
                {
                    message += "\n -" + user.usuario + "(" + user.rol.ToString() + ")";
                }
            }

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(strMailFrom);
            mail.To.Add(receptor);
            mail.Subject = subject;
            mail.IsBodyHtml = true;
            mail.Body = message;
            SmtpClient nombreCliente = new SmtpClient();
            nombreCliente.Host = System.Configuration.ConfigurationManager.AppSettings["mailHost"];
            nombreCliente.Port = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["mailPort"]);
            nombreCliente.EnableSsl = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["mailEnableSsl"]);
            nombreCliente.Credentials = new System.Net.NetworkCredential(System.Configuration.ConfigurationManager.AppSettings["mailCredentialsUser"], System.Configuration.ConfigurationManager.AppSettings["mailCredentialsPass"]);
            try
            {
                nombreCliente.Send(mail);
                log.Info("Mail de confirmacion de creacion de laboratorio mandado a " + receptor);
            }
            catch (Exception ex)
            {
                log.Error("Fracasso de envio de mail de creacion de laboratorio para " + lab.razonSocial, ex);
            }

            log.Info("sendMailCreationLab(out)");
        }

        // GET: Laboratorios/Edit/5
        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult Edit(int? id)
        {
            log.Info("Edit(in)");
            if (id == null)
            {
                log.Error("Edit - id null");
                log.Info("Edit(out)");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Laboratorio laboratorio = db.Laboratorio.Find(id);
            if (laboratorio == null)
            {
                log.Error("Edit - lab no encontrado");
                log.Info("Edit(out)");
                return HttpNotFound();
            }

            var labView = new LaboratorioViewModel
            {
                idLaboratorio = laboratorio.idLaboratorio,
                razonSocial = laboratorio.razonSocial,
                rut = laboratorio.rut,
                pathToIcon = laboratorio.pathToIcon,
                estado = laboratorio.estado,
                certificado = laboratorio.certificado,
                direccion = laboratorio.direccion,
                telefono = laboratorio.telefono,
                cuidad = laboratorio.cuidad,
                comuna = laboratorio.comuna,
                contacto = laboratorio.contacto,
                email = laboratorio.email,
            };

            //query usuarios
            var query_users = (from u in db.Usuario
                              where u.idLaboratorio == (int)id
                              select u).ToList();
            labView.usuarios = query_users;
            log.Info("Edit(out)");
            return View(labView);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult Edit(LaboratorioViewModel labView)
        {
            log.Info("Edit_Post(in)");
            var validImageTypes = new string[]
            {
                "image/gif",
                "image/jpeg",
                "image/pjpeg",
                "image/png"
            };

            if (labView.iconoUpload != null && labView.iconoUpload.ContentLength != 0 &&
                !validImageTypes.Contains(labView.iconoUpload.ContentType))
            {
                ModelState.AddModelError("IconoUpload", "El formato del icono debe ser gif, jpeg or png.");
            }

            //var test = ModelState.IsValid;
            if (ModelState.IsValid)
            {
                var laboratorio = db.Laboratorio.Find(labView.idLaboratorio);
                laboratorio.razonSocial = labView.razonSocial;
                laboratorio.rut = labView.rut;
                laboratorio.estado = labView.estado;
                laboratorio.certificado = labView.certificado;
                laboratorio.direccion = labView.direccion ;
                laboratorio.telefono = labView.telefono;
                laboratorio.cuidad = labView.cuidad;
                laboratorio.comuna = labView.comuna;
                laboratorio.contacto = labView.contacto;
                laboratorio.email = labView.email;

                if (labView.iconoUpload != null && labView.iconoUpload.ContentLength != 0)
                {
                    //First: we delete the old picture if there was one
                    var oldFileName = Path.GetFileName(laboratorio.pathToIcon);
                    if (oldFileName != null)
                    {
                        var pathOldFile = Path.Combine(Server.MapPath("/Content/Lab_Icons"), oldFileName);
                        System.IO.File.Delete(pathOldFile);
                    }

                    // Second: we save the new picture. The path of the file remains the same but we remake the actions it in case there isn't any yet.
                    var file = labView.iconoUpload;
                    string ext = Path.GetExtension(file.FileName);
                    var newFileName = "iconoLab_" + laboratorio.rut + "_" + ext;
                    var path = Path.Combine(Server.MapPath("/Content/Lab_Icons"), newFileName);
                    file.SaveAs(path);
                    var pathToDisplay = "/Content/Lab_Icons/" + newFileName;
                    laboratorio.pathToIcon = pathToDisplay;
                }
                db.Entry(laboratorio).State = EntityState.Modified;
                db.SaveChanges();
                log.Info("Edit_Post(out)");
                return RedirectToAction("Index");
            }
            //var errors = ModelState.Values.SelectMany(v => v.Errors);
            log.Info("Edit_Post(out)");
            return View(labView);
        }

        //GET: Laboratorios/Delete/5
        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult Delete(int? id)
        {
            log.Info("Delete(in)");
            if (id == null)
            {
                log.Error("Delete - id null");
                log.Info("Delete(out)");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Laboratorio laboratorio = db.Laboratorio.Find(id);
            if (laboratorio == null)
            {
                log.Error("Delete - objeto no encontrado");
                log.Info("Delete(out)");
                return HttpNotFound();
            }

            var labView = new LaboratorioViewModel
            {
                idLaboratorio = laboratorio.idLaboratorio,
                razonSocial = laboratorio.razonSocial,
                rut = laboratorio.rut,
                pathToIcon = laboratorio.pathToIcon,
                estado = laboratorio.estado,
                certificado = laboratorio.certificado,
                direccion = laboratorio.direccion ,
                telefono = laboratorio.telefono,
                cuidad = laboratorio.cuidad,
                comuna = laboratorio.comuna,
                contacto = laboratorio.contacto,
                email = laboratorio.email,
            };

            //query usuarios
            var query_users = from u in db.Usuario
                              where u.idLaboratorio == (int)id
                              select u;
            var usuarios = query_users.ToList();
            labView.usuarios = usuarios;
            log.Info("Delete(out)");
            return View(labView);
        }

        // POST: Laboratorios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult DeleteConfirmed(int id)
        {
            log.Info("DeleteConfirmed_Post(in)");
            Laboratorio laboratorio = db.Laboratorio.Find(id);

            var fileName = Path.GetFileName(laboratorio.pathToIcon);
            if (fileName != null)
            {
                var path = Path.Combine(Server.MapPath("/Content/Lab_Icons"), fileName);
                System.IO.File.Delete(path);
                laboratorio.pathToIcon = "";
            }

            IEnumerable<Certificado> certifs = db.Certificadoes.Where(c => c.idLaboratorio == id);
            foreach (Certificado cer in certifs)
            {
                var certifNameOnDisk = Path.GetFileName(cer.pathToFile);
                var path = Path.Combine(Server.MapPath("/Content/Lab_Certifs"), certifNameOnDisk);
                System.IO.File.Delete(path);
                db.Certificadoes.Remove(cer);
            }

            laboratorio.visible = false;

            //Following 6 lines are commented because the correct comportement when deleted is only to set the visibility of the lab to false, not deleting the users
            //var usuarios = (from u in db.Usuario where u.idLaboratorio == id select u).ToList();
            //foreach (Usuario user in usuarios)
            //{
            //    db.Usuario.Remove(user);
            //}
            //db.Laboratorio.Remove(laboratorio);

            db.SaveChanges();
            log.Info("DeleteConfirmed_Post(out)");
            return RedirectToAction("Index");
        }

        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult DeleteList(string ls)
        {
            log.Info("DeleteList(in)");
            var prov = ls.Substring(1, ls.Length - 2);
            string[] idstrings = prov.Split('-');
            List<Laboratorio> labs = new List<Laboratorio>();
            foreach(string id in idstrings)
            {
                var x = Int32.Parse(id);
                labs.Add(db.Laboratorio.Find(x));
            }
            log.Info("DeleteList(out)");
            return View("DeleteList", labs);    
        }

        [HttpPost, ActionName("DeleteList")]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult DeleteListConfirmed(string ls)
        {
            log.Info("DeleteListConfirmed_Post(in)");
            var prov = ls.Substring(1, ls.Length - 2);
            string[] idstrings = prov.Split('-');
            foreach(string id in idstrings)
            {
                var x = Int32.Parse(id);
                Laboratorio laboratorio = db.Laboratorio.Find(x);

                var fileName = Path.GetFileName(laboratorio.pathToIcon);
                if (fileName != null)
                {
                    var path = Path.Combine(Server.MapPath("/Content/Lab_Icons"), fileName);
                    System.IO.File.Delete(path);
                    laboratorio.pathToIcon = "";
                }

                IEnumerable<Certificado> certifs = db.Certificadoes.Where(c => c.idLaboratorio == x);
                foreach (Certificado cer in certifs)
                {
                    var certifNameOnDisk = Path.GetFileName(cer.pathToFile);
                    var path = Path.Combine(Server.MapPath("/Content/Lab_Certifs"), certifNameOnDisk);
                    System.IO.File.Delete(path);
                    db.Certificadoes.Remove(cer);
                }

                //db.Laboratorio.Remove(laboratorio);
                laboratorio.visible = false;
            }
            db.SaveChanges();
            log.Info("DeleteListConfirmed_Post(out)");
            return RedirectToAction("Index");
        }

        [CustomAuthorize(Roles = "AdminAres")]
        public void Excel()
        {
            log.Info("Excel(in)");
            var listLabs = db.Laboratorio.Where(l => l.visible == true).ToList();
            Export export = new Export();
            DirectoryInfo excelsFolder = new DirectoryInfo(Server.MapPath("/Content/tmp_excels"));
            export.toExcel(excelsFolder, listLabs);
            log.Info("Excel(out)");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        public ActionResult checkUniqueName(Laboratorio model)
        {
            log.Info("checkUniqueName(in)");
            string currentName = "";
            if(model.idLaboratorio != 0)
            {
                currentName = db.Laboratorio.Find(model.idLaboratorio).razonSocial;
            }
            var number = db.Laboratorio.Where(l => l.razonSocial == model.razonSocial).Count();
            log.Info("checkUniqueName(out)");
            return Json(number == 0 || currentName == model.razonSocial, JsonRequestBehavior.AllowGet);
        }

        public ActionResult checkUniqueMail(Laboratorio model)
        {
            log.Info("checkUniqueMail(in)");
            string currentMail = "";
            if(model.idLaboratorio != 0)
            {
                currentMail = db.Laboratorio.Find(model.idLaboratorio).email;
            }
            var number = db.Laboratorio.Where(l => l.email == model.email).Count();
            log.Info("checkUniqueMail(out)");
            return Json(number == 0 || currentMail == model.email, JsonRequestBehavior.AllowGet);
        }


        public bool checkAresAdminOrLabAdmin(int idLab)
        {
            log.Info("checkAresAdminOrLabAdmin(in)");
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            if (User.IsInRole("AdminAres"))
            {
                log.Info("checkAresAdminOrLabAdmin(out)");
                return true;
            }
            else
            {
                var idLabCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
                if (idLabCurrentUser == idLab)
                {
                    log.Info("checkAresAdminOrLabAdmin(out)");
                    return true;
                }
                else
                {
                    log.Info("checkAresAdminOrLabAdmin(out)");
                    return false;
                }
            }
        }
    }

    public class Export
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public string toExcel(DirectoryInfo outputDir, List<Laboratorio> labs)
        {
            log.Info("toExcel(in)");
            FileInfo newFile = new FileInfo(outputDir.FullName + @"\laboratorios.xlsx");
            if (newFile.Exists)
            {
                newFile.Delete();  // ensures we create a new excel (labotorio.xlxs is a temporary file)
                newFile = new FileInfo(outputDir.FullName + @"\laboratorios.xlsx");
            }
            using (ExcelPackage package = new ExcelPackage(newFile))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("pagina1");
                //Add the headers
                worksheet.Cells[1, 1].Value = "Razon Social";
                worksheet.Cells[1, 2].Value = "RUT";
                worksheet.Cells[1, 3].Value = "Dirrecion";
                worksheet.Cells[1, 4].Value = "Téléfono";
                worksheet.Cells[1, 5].Value = "Contacto";
                worksheet.Cells[1, 6].Value = "E-Mail";

                for (int i = 0; i < labs.Count(); i++)
                {
                    worksheet.Cells[i + 2, 1].Value = labs[i].razonSocial;
                    worksheet.Cells[i + 2, 2].Value = labs[i].rut;
                    worksheet.Cells[i + 2, 3].Value = labs[i].direccion ;
                    worksheet.Cells[i + 2, 4].Value = labs[i].telefono;
                    worksheet.Cells[i + 2 , 5].Value = labs[i].contacto;
                    worksheet.Cells[i + 2 , 6].Value = labs[i].email;
                }

                //now format the values;
                using (var range = worksheet.Cells[1, 1, 1, 6])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.DarkBlue);
                    range.Style.Font.Color.SetColor(Color.White);
                }

                worksheet.Cells.AutoFitColumns(0);  //Autofit columns for all cells

                // set the header text 
                worksheet.HeaderFooter.OddHeader.CenteredText = "&24&U&\"Arial,Regular Bold\" Laboratorios";
                // add the page number to the footer plus the total number of pages
                worksheet.HeaderFooter.OddFooter.RightAlignedText =
                    string.Format("Page {0} of {1}", ExcelHeaderFooter.PageNumber, ExcelHeaderFooter.NumberOfPages);

                // add the sheet name to the footer
                worksheet.HeaderFooter.OddFooter.CenteredText = ExcelHeaderFooter.SheetName;
                // add the file path to the footer
                worksheet.HeaderFooter.OddFooter.LeftAlignedText = ExcelHeaderFooter.FilePath + ExcelHeaderFooter.FileName;

                worksheet.PrinterSettings.RepeatRows = worksheet.Cells["1:2"];
                worksheet.PrinterSettings.RepeatColumns = worksheet.Cells["A:G"];

                // Change the sheet view to show it in page layout mode
                worksheet.View.PageLayoutView = false;

                // set some document properties
                package.Workbook.Properties.Title = "Laboratorios";
                package.Workbook.Properties.Author = "ARES - CBB";
                package.Workbook.Properties.Comments = "";

                // set some extended property values
                package.Workbook.Properties.Company = "CBB";

                // save our new workbook
                package.Save();
            }
            log.Info("toExcel(out)");
            return newFile.FullName;
        }
    }
}
