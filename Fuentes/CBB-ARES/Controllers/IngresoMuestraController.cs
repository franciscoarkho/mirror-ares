using CBB_ARES.Extensions;
using CBB_ARES.Models;
using CBB_ARES.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Threading;
using System.Web.Mvc;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class IngresoMuestraController : Controller
    {
        _Contexto db = new _Contexto();
        _ContextoCmd db2 = new _ContextoCmd();

        ClaimsPrincipal identity;
        //string nombreLabRezagado;


        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ActionResult VerificarMuestra(Muestra muestra)
        {
            log.Info("VerificarMuestra(in)");
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;


            //var idLab = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
            int idLab = Int32.Parse(Session["idLabRezagado"].ToString());
            log.Info("VerificarMuestra(out)");
            return Json(db.Muestra.Where(z => z.numeroMuestra == muestra.numeroMuestra && z.idLab == idLab).FirstOrDefault() == null, JsonRequestBehavior.AllowGet);
        }

        //Called when the user clicks on "ingreser muestra" from muestra index view page
        [CustomAuthorize(Roles = "AdminLab, TomMuestra, AdminAres")]
        public ActionResult Index(int? idLab)
        {
            log.Info("Index(in)");
            var list = new List<SelectListItem>();
            DateTime today = DateTime.Today;
            DateTime dia = new DateTime();
            for (int i = 0; i < 5500; i++)
            {
                dia = today.AddDays(-i);
                list.Add(new SelectListItem() { Text = dia.ToString("dd-MM-yyyy"), Value = i.ToString() });
            }
            ViewData["guia.fecha"] = new SelectList(list, "Text", "Text");

            this.identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            if (idLab == null)
            {
                Session["idLabRezagado"] = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());

            }
            else
            {
                Session["idLabRezagado"] = Convert.ToInt32( idLab);
                Session["nombreLabRezagado"] = db.Laboratorio.Where(c => c.idLaboratorio == idLab).Select(c => c.razonSocial).FirstOrDefault().ToString();
            }

            log.Info("Index(out)");
            return View();
        }
     
        //Called when user clicks "confirmar" to validate the guia.
        [HttpPost]
        [CustomAuthorize(Roles = "AdminLab, TomMuestra, AdminAres")]
        public ActionResult Index(CmdGuia model, string obserConf/*modificado para confirmación*/)
        {
            log.Info("Index_Post(in)");
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            //var idLab = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
            int idLab = Int32.Parse(Session["idLabRezagado"].ToString());
            var Usuarios = db.Usuario.Where(u => u.idLaboratorio == idLab && u.rol == Roles.TomMuestra).ToList();
            Usuario usuarioOtro = new Usuario { usuario = "Otros" };
            Usuarios.Add(usuarioOtro);
            ViewData["muestra.muestreadoPor"] = new SelectList(Usuarios, "usuario", "usuario", User.Identity.Name);
            var Muestras = db.Muestra.Where(u => u.idLab == idLab).ToList();
            ViewData["Muestras.compara"] = new SelectList(Muestras, "numeroMuestra", "numeroMuestra");
            string[] arr; 
            string conf = System.Configuration.ConfigurationManager.AppSettings["valoresSolicitante"];
            arr = conf.Split(',');
            List<string> solicitantes = new List<string>();
            foreach (string aux in arr){solicitantes.Add(aux);}
            ViewData["Muestras.solicitante"] = new SelectList(solicitantes);
            IngresoMuestraViewModel vmIngresoMuestra = new IngresoMuestraViewModel();
            Obra obra = new Obra();
            GuiaDespacho guiaDespacho = new GuiaDespacho();
            guiaDespacho.numeroGuia = int.Parse(model.guia);
            guiaDespacho.fecha = Convert.ToDateTime(model.fecha);
            guiaDespacho.chofer = model.chofer;
            guiaDespacho.cantidad = decimal.Parse(model.cant, CultureInfo.InvariantCulture);
            guiaDespacho.Centro = model.centro;
            guiaDespacho.codigoHormigon = model.cod_producto;
            guiaDespacho.nombreProducto = model.nom_prod;
            guiaDespacho.hr_salida_planta = model.hr_salida_planta;
            guiaDespacho.numeroCamion = int.Parse(model.camion);
            guiaDespacho.nv = model.nv;
            
            obra.codCliente = model.cod_cliente;
            obra.rutCliente = model.rut_clte;
            obra.nombreCliente = model.nom_clte;
            obra.codObra = int.Parse(model.cod_obra);
            obra.nombreObra = model.obra;
            obra.direccionObra = model.direccion_obra;

            var objDb = db.Obra.Where(o => o.codCliente == obra.codCliente && o.codObra == obra.codObra).FirstOrDefault();
            if (objDb == null)
            {
                Obra objObra = new Obra();
                objObra = obra;
                db.Obra.Add(objObra);
                db.SaveChanges();
            }
            vmIngresoMuestra.obra = obra;
            ViewData["muestra.observacionConfirmacion"] = obserConf;
            vmIngresoMuestra.guia = guiaDespacho;
            log.Info("Index_Post(out)");
            return View("Index", vmIngresoMuestra);
        }

        //called when ingresar muestra is called
        [HttpPost]
        [CustomAuthorize(Roles = "AdminLab, TomMuestra, AdminAres")]
        public ActionResult Ingreso(IngresoMuestraViewModel model, string TaguaCiba, string tAmbiente, string tHormigon)
        {
            log.Info("Ingreso(in)");
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            // var idLaboratorio = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
            int idLaboratorio = Int32.Parse(Session["idLabRezagado"].ToString());
            var muestraExiste = db.Muestra.Where(z => z.numeroMuestra == model.muestra.numeroMuestra && z.idLab == idLaboratorio).FirstOrDefault();
            if(muestraExiste != null)
            {
                return View("MuestraExiste");
            }
            else
            {
                decimal tempHormigon = decimal.Parse(tHormigon.Replace(".", ","));
                decimal tempAmbiente = decimal.Parse(tAmbiente.Replace(".", ","));
                decimal tempAguaCiba = 0;
                if (TaguaCiba != null)
                {
                    tempAguaCiba = decimal.Parse(TaguaCiba.Replace(".", ","));
                }
                Muestra muestra = new Muestra
                {
                    fechaMuestra = model.muestra.fechaMuestra,
                    horaMuestra = model.muestra.horaMuestra,
                    numeroMuestra = model.muestra.numeroMuestra,
                    horaInicioDescrga = model.muestra.horaInicioDescrga,
                    tAmbiente = tempAmbiente,
                    tHormigon = tempHormigon,
                    tipoCompactacion = model.muestra.tipoCompactacion,
                    tipoProbeta = model.muestra.tipoProbeta,
                    asentamiento = model.muestra.asentamiento.Replace(".", ","),
                    aditivo = model.muestra.aditivo,
                    curadoEnObra = model.muestra.curadoEnObra,
                    ColocadoEn = model.muestra.ColocadoEn,
                    numeroCiba = model.muestra.numeroCiba,
                    TaguaCiba = tempAguaCiba,
                    muestreadoPor = model.muestra.muestreadoPor,
                    horaLlegada = model.muestra.horaLlegada,
                    horaSalida = model.muestra.horaSalida,
                    mixero = model.muestra.mixero,
                    responsableObra = model.muestra.responsableObra,
                    muestraSeExtraeA = model.muestra.muestraSeExtraeA,
                    NumeroCono = model.muestra.NumeroCono,
                    NumeroTermometro = model.muestra.NumeroTermometro,
                    NumeroFlexometro = model.muestra.NumeroFlexometro,
                    NumeroVibra = model.muestra.NumeroVibra,
                    NumeroSonda = model.muestra.NumeroSonda,
                    observaciones = model.muestra.observaciones,
                    observacionConfirmacion = model.muestra.observacionConfirmacion,//modificado para confirmación
                    solicitante = model.muestra.solicitante,
                    cantidadMuestras = model.muestra.probeta.Count
                };
                GuiaDespacho guia = new GuiaDespacho
                {
                    fecha = model.guia.fecha,
                    numeroGuia = model.guia.numeroGuia,
                    hr_salida_planta = model.guia.hr_salida_planta,
                    codigoHormigon = model.guia.codigoHormigon,
                    nombreProducto = model.guia.nombreProducto,
                    Centro = model.guia.Centro,
                    chofer = model.guia.chofer,
                    numeroCamion = model.guia.numeroCamion,
                    nv = model.guia.nv,
                    cantidad = model.guia.cantidad
                };
                db.Probeta.AddRange(model.muestra.probeta);
                string probetasHtml = ""; // probetas incluidas en html

                //We use these two variables two put a numero in order to make a distinction between two probetas with same age.
                DateTime currentFecha = DateTime.Now;
                int numDistinctProb = 1;
                foreach (Probeta probeta in model.muestra.probeta)
                {
                    if (probeta.numeroProbeta != 0)
                    {
                        probeta.fechaEnsayo = muestra.fechaMuestra.AddDays(probeta.edadEnsayo);
                        if (probeta.fechaEnsayo.Date != currentFecha.Date)
                        {
                            numDistinctProb = 1;
                        }
                        else
                        {
                            numDistinctProb++;
                        }
                        probeta.numDistinctProbeta = numDistinctProb;
                        currentFecha = probeta.fechaEnsayo;

                        probeta.muestra = muestra;
                        db.Probeta.Add(probeta);
                        probetasHtml += "<tr style=\"font-size:10px\" role=\"row\" class=\"odd\"><td class=\"col-md-2\" style=\"text-align:center\">" + probeta.numeroProbeta + "</td><td class=\"col-md-3\" style=\"text-align:center\">" + probeta.edadEnsayo + "</td></tr>";
                    }
                }
                GuiaDespacho guiadb = new GuiaDespacho();
                guiadb = db.GuiaDespacho.Where(g => g.numeroGuia == guia.numeroGuia && g.fecha == guia.fecha).FirstOrDefault();
                if (guiadb == null)
                {
                    muestra.guia = guia;
                    db.GuiaDespacho.Add(guia);
                }
                else
                {
                    muestra.guia = guiadb;
                }
                muestra.idLab = idLaboratorio;
                db.Muestra.Add(muestra);
                Obra obra = db.Obra.Where(z => z.codCliente == model.obra.codCliente && z.codObra == model.obra.codObra).FirstOrDefault();
                guia.obra = obra;
                Hormigon hormigon = db.Hormigon.FirstOrDefault(x => x.descr == guia.nombreProducto);
                if (hormigon == null)
                {
                    hormigon = new Hormigon();
                    string[] elementos = guia.nombreProducto.Split('-');
                    hormigon.descr = guia.nombreProducto;
                    hormigon.item_code = guia.codigoHormigon;

                    if (elementos.Count() > 4 && elementos[0].Length > 7)
                    {
                        int edad = 0;
                        if (Int32.TryParse(elementos[4], out edad))
                        {
                            string[] nivel = elementos[0].Split('(');
                            hormigon.tipo_Hormigon = elementos[0].Substring(0, 1);
                            hormigon.resistencia = elementos[0].Substring(1, 3);
                            hormigon.nivelConfianza = nivel[1].Substring(0, 2);
                            hormigon.tamanno_Maximo = elementos[1];
                            hormigon.cono = elementos[2];
                            hormigon.edad = elementos[4];
                            hormigon.tipoColocacion = elementos[5].Substring(0, 1);

                        }
                        else
                        {
                            string[] nivel = elementos[0].Split('(');
                            hormigon.tipo_Hormigon = elementos[0].Substring(0, 1);
                            hormigon.resistencia = elementos[0].Substring(1, 3);
                            hormigon.nivelConfianza = nivel[1].Substring(0, 2);
                            hormigon.tamanno_Maximo = elementos[1];
                            hormigon.cono = elementos[2];
                            hormigon.edad = elementos[3];
                            hormigon.tipoColocacion = elementos[4].Substring(0, 1);
                        }
                    }
                    db.Hormigon.Add(hormigon);
                    db.SaveChanges();
                }
                EnvioCorreo(model, probetasHtml);
                db.SaveChanges();
                log.Info("Ingreso(out)");
                if (User.IsInRole("AdminAres")) {
                    return Redirect(string.Format("FichaMuestra?id={0}", db.Muestra.Where(z => z.idLab == muestra.idLab && z.numeroMuestra == muestra.numeroMuestra).FirstOrDefault().idMuestra.ToString()));
                } else {
                    return Redirect("/Muestras/");
                }
            }
            
        }

        public ActionResult Probetas()
        {
            log.Info("Probetas(in - out)");
            return View();
        }

        //Called when user click "buscar from IngresoMuestar inital page
        public ActionResult Confirmacion(int? numeroGuia, string fecha)
        {
            log.Info("Confirmacion(in)");
            
            CmdGuia guia = new CmdGuia();
            if (numeroGuia == null)
            {
                guia = null;
                log.Error("Confirmacion - numero Guia null");
            }
            else
            {
                var idParam = new SqlParameter
                {
                    ParameterName = "guia",
                    Value = numeroGuia
                };

                //get query en webConfig
                string queryToCmd = System.Configuration.ConfigurationManager.AppSettings["p_consulta_guia"];


                log.Info("Confirmacion - Llamada a base de datos CMD con procedura p_consulta_guia con parametros suigientes : numero guia: " + numeroGuia.ToString() + ", fecha: " + fecha.ToString());

                string query = "[dbo].[p_consulta_guia] @guia";

                guia = db2.Database.SqlQuery<CmdGuia>(query, idParam).FirstOrDefault();

                if (guia != null)
                {
                    log.Info("Un guia encontrado con fecha " + guia.fecha);
                    string resultFechaString = "";
                    string paramFechaString = "/";
                    try
                    {
                        DateTime resultFecha = DateTime.ParseExact(guia.fecha, "dd/MM/yyyy", CultureInfo.InstalledUICulture);
                        resultFechaString = String.Format("{0:dd/MM/yyyy}", resultFecha);

                        DateTime paramFecha = Convert.ToDateTime(fecha);
                        paramFechaString = String.Format("{0:dd/MM/yyyy}", paramFecha);
                    }
                    catch (Exception e)
                    {
                        log.Info(e.Message);
                    }
                    

                    if (paramFechaString != resultFechaString)///comparación 
                    {
                        log.Info("Guia encontrado no corresponde a fecha entregada.");
                        log.Info("La comparación fue efectuada entre " + paramFechaString + " y " + resultFechaString);
                        guia = null;
                    }
                }
                else
                {
                    log.Info("Ningun guia encontrado.");
                }
                
                log.Info("Confirmacion - Fin de llamada a base de datos CMD");
            }
            log.Info("Confirmacion(out)");
            return View(guia);
        }

        [CustomAuthorize(Roles = "AdminLab, TomMuestra, AdminAres, JefePlanta")]
        public ActionResult FichaMuestra(int? id)
        {
            log.Info("FichaMuestra(in)");
            if (id == null)
            {
                log.Error("FichaMuestra - id null");
                log.Info("FichaMuestra(out)");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            
            Muestra ficha = db.Muestra.Find(id);
            if (ficha == null)
            {
                log.Error("FichaMuestra - ficha no encontrada");
                log.Info("FichaMuestra(out)");
                return HttpNotFound();
            }
            var vm = new FichaViewModel();
            vm.muestra = ficha;
            vm.guia = db.GuiaDespacho.Find(ficha.idGuia);
            vm.guia.obra = db.Obra.Find(vm.guia.idObra);
            vm.muestra.probeta = db.Probeta.Where(s => s.idMuestra == ficha.idMuestra).ToList();

            EstadoMuestra Query = null;
            try
            {
                Query = (db.EstadoMuestra.Where(s => s.idMuestra == ficha.idMuestra).FirstOrDefault());
            }
            catch (InvalidOperationException e)
            {
                log.Error(e.Message);
            }

            if (Query==null) { vm.estadoMuestra = new EstadoMuestra { estado = true }; }
            else
            {
                vm.estadoMuestra = db.EstadoMuestra.Where(s => s.idMuestra == ficha.idMuestra).Single();
            }
            log.Info("FichaMuestra(out)");
            return View(vm);
        }

        //called from ingreso action
        [NonAction]
        public void EnvioCorreo(IngresoMuestraViewModel model, string probetasHtml)
        {
            log.Info("EnvioCorreo(in)");
            Obra obra = db.Obra.Where(z => z.codObra == model.obra.codObra).FirstOrDefault();
            List<ContactoObra> contactosObra = db.Contacto.Where(z => z.idObra == obra.idObra && z.estado == true).ToList();
            if (contactosObra != null && contactosObra.Count() > 0)
            {
                string mixero = "";
                string responsable = "";
                if (model.muestra.mixero == true)
                {
                    mixero = "<div class=\"col-md-3 col-xs-3\"> <div class=\"col-md-1 col-xs-1\" style=\"padding-left: 0px; padding-right: 0px;\"><input checked=\"checked\" class=\"check-box\" disabled=\"disabled\" type=\"checkbox\">";
                }
                else
                {
                    mixero = "<div class=\"col-md-3 col-xs-3\"> <div class=\"col-md-1 col-xs-1\" style=\"padding-left: 0px; padding-right: 0px;\"><input class=\"check-box\" disabled=\"disabled\" type=\"checkbox\">";
                }
                if (model.muestra.responsableObra == true)
                {
                    responsable = "<input checked=\"checked\" class=\"check-box\" disabled=\"disabled\" type=\"checkbox\">";
                }
                else
                {
                    responsable = "<input class=\"check-box\" disabled=\"disabled\" type=\"checkbox\">";
                }
                string strMailFrom = System.Configuration.ConfigurationManager.AppSettings["mailFrom"];
                MailMessage message = new MailMessage();

                string subject = string.Format("Ingreso de muestra # {0}", model.muestra.numeroMuestra);

                message.From = new MailAddress(strMailFrom);
                string list_enviados = "";
                message.Subject = subject;
                message.IsBodyHtml = true;
                message.Body = "<head> <link href=\"http://www.ares.cbb.cl/content/bootstrap.css\" rel=\"stylesheet\"> </head> <style>fieldset{border-radius: 3px; border: 2px solid black; margin: 5px; padding: 10px;}</style><div> <fieldset> <legend> Guia Despacho </legend> <div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-6\"> Guia Despacho: </div><div class=\"col-md-5 col-xs-6\">" + model.guia.numeroGuia + "</div><div class=\"col-md-2 col-xs-6\"> Código de Obra </div><div class=\"col-md-2 col-xs-6\">" + model.obra.codObra + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-3\"> Empresa Contructora: </div><div class=\"col-md-9 col-xs-9\">" + model.obra.nombreCliente + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-3\"> Nombre Obra </div><div class=\"col-md-9 col-xs-9\">" + model.obra.nombreObra + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-3\"> Dirección obra: </div><div class=\"col-md-9 col-xs-9\">" + model.obra.direccionObra + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-12\"> <div class=\"col-md-6 col-xs-6\" style=\"padding:0px 0px\">Centro</div><div class=\"col-md-6 col-xs-6\" style=\"padding:0px 0px\">" + model.guia.Centro + "</div></div><div class=\"col-md-6 col-xs-12\"> <div class=\"col-md-4 col-xs-6\" style=\"padding:0px 0px\">Código Hormigon</div><div class=\"col-md-8 col-xs-6\" style=\"padding:0px 0px\">" + model.guia.codigoHormigon + "</div></div><div class=\"col-md-3 col-xs-12\"> <div class=\"col-md-6 col-xs-6\" style=\"padding: 0px 0px\">Cantidad</div><div class=\"col-md-6 \">"
                 + model.guia.cantidad + "(m3)</div></div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-6\"> <b>Operador Mixer</b> </div> <div class=\"col-md-9 col-xs-6\">" + model.guia.chofer + "</div></div></fieldset></div><div> <fieldset> <legend> Datos de la Muestra </legend> <div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-6\"> Fecha Hora Muestra : </div><div class=\"col-md-3 col-xs-6\">" + model.muestra.fechaMuestra.ToString("dd/MM/yyyy") + " - " + model.muestra.horaMuestra + "</div><div class=\"col-md-3 col-xs-6\"> # Estado </div><div class=\"col-md-3 col-xs-6\"> <div>"
                + "Vigente</div></div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-6\"> Hora de Salida de planta : </div><div class=\"col-md-3 col-xs-6\">" + model.guia.hr_salida_planta + "</div><div class=\"col-md-3 col-xs-6\"> Hora Inicio Descarga : </div><div class=\"col-md-3 col-xs-6\">" + model.muestra.horaInicioDescrga + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-6\"> # Muestra : </div><div class=\"col-md-3 col-xs-6\">" + model.muestra.numeroMuestra + "</div><div class=\"col-md-3 col-xs-6\"> Tipo Compactacion : </div><div class=\"col-md-3 col-xs-6\">" + model.muestra.tipoCompactacion + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-6\"> T° Ambiente : </div><div class=\"col-md-3 col-xs-6\">" + model.muestra.tAmbiente + "</div><div class=\"col-md-3 col-xs-6\"> T° Hormigón : </div><div class=\"col-md-3 col-xs-6\">" + model.muestra.tHormigon + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-6\"> Tipo Probeta : </div><div class=\"col-md-3 col-xs-6\">" + model.muestra.tipoProbeta + "</div><div class=\"col-md-3 col-xs-6\"> Aditivo en Obra : </div><div class=\"col-md-3 col-xs-6\">" + model.muestra.aditivo + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-6\"> Asentamiento : </div><div class=\"col-md-3 col-xs-6\">"
                + model.muestra.asentamiento + "</div><div class=\"col-md-3 col-xs-6\"> Curado En Obra : </div><div class=\"col-md-3 col-xs-6\" style=\"padding-left: 0px;\"> <div class=\"col-md-4 col-xs-4\">" + model.muestra.curadoEnObra + "</div><div class=\"col-md-4 col-xs-4\">" + model.muestra.TaguaCiba + "</div><div class=\"col-md-4 col-xs-4\">" + model.muestra.numeroCiba
                + "</div></div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-6\"> Colocado En : </div><div class=\"col-md-9 col-xs-6\">" + model.muestra.ColocadoEn + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-3 col-xs-6\"> Muestreado Por: </div><div class=\"col-md-5 col-xs-6\">"
                + model.muestra.muestreadoPor + "</div><div class=\"col-md-2 col-xs-6\" style=\"padding-left:0px\"> <div class=\"col-md-6 col-xs-6\"> Llegada: </div><div class=\"col-md-6 col-xs-6\">"
                + model.muestra.horaLlegada + "</div></div><div class=\"col-md-2 col-xs-6\"> <div class=\"col-md-6 col-xs-6\"> Salida: </div><div class=\"col-md-6 col-xs-6\">" + model.muestra.horaSalida
                + "</div></div></div><div class=\"row\"> <div class=\"col-md-6 col-xs-12\" style=\"margin-top:10px\"> <div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-5 col-xs-5\"> Ensayo presenciado por: </div>"
                + mixero
                + "</div><div class=\"col-md-11 col-xs-11\" style=\"padding-left: 10px; padding-right: 0px;\"> Mixero</div></div><div class=\"col-md-4 col-xs-4\"> <div class=\"col-md-1 col-xs-1\" style=\"padding-left: 0px; padding-right: 0px;\">"
                + responsable + "</div><div class=\"col-md-11 col-xs-11\" style=\"padding-left: 10px; padding-right: 0px;\"> Resp. Obra </div></div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-6 col-xs-6\"> Muestra se extrae a: </div><div class=\"col-md-6 col-xs-6\">" + model.muestra.muestraSeExtraeA
                + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-6 col-xs-6\"> N° Cono : </div><div class=\"col-md-6 col-xs-6\">"
                + model.muestra.NumeroCono + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-6 col-xs-6\"> N° Termometro : </div><div class=\"col-md-6 col-xs-6\">"
                + model.muestra.NumeroTermometro + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-6 col-xs-6\"> N° Flexómetro : </div><div class=\"col-md-6 col-xs-6\">"
                + model.muestra.NumeroFlexometro + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-6 col-xs-6\"> N° Vibrador : </div><div class=\"col-md-6 col-xs-6\">"
                + model.muestra.NumeroVibra + "</div></div><div class=\"row\" style=\"margin-top:10px\"> <div class=\"col-md-6 col-xs-6\"> N° Sonda : </div><div class=\"col-md-6 col-xs-6\">"
                + model.muestra.NumeroSonda
                + "</div></div></div><body><div class=\"col-md-6 col-xs-12\" style=\"margin-top:10px\"> <div class=\"table-responsive\"> <div id=\"tabla_wrapper\" class=\"dataTables_wrapper form-inline dt-bootstrap no-footer\"><div class=\"row\"><div class=\"col-sm-6\"></div><div class=\"col-sm-6\"></div></div><div class=\"row\"><div class=\"col-sm-12\"><div class=\"dataTables_scroll\"><div class=\"dataTables_scrollHead\" style=\"overflow: hidden; position: relative; border: 0px; width: 100%;\"><div class=\"dataTables_scrollHeadInner\" style=\"box-sizing: content-box; width: 438px; padding-right: 0px;\"><table class=\"display dataTable no-footer\" cellspacing=\"0\" width=\"100%\" role=\"grid\" style=\"margin-left: 0px;\"><thead> <tr style=\"font-size:10px\" role=\"row\"> <th class=\"col-md-2 sorting_asc\" tabindex=\"0\" aria-controls=\"tabla\" rowspan=\"1\" colspan=\"1\" aria-sort=\"ascending\" aria-label=\" #Probeta : activate to sort column descending\"> #Probeta </th><th class=\"col-md-3 sorting\" tabindex=\"0\" aria-controls=\"tabla\" rowspan=\"1\" colspan=\"1\" aria-label=\" Edad Ensayo días : activate to sort column ascending\"> Edad Ensayo días </th></tr></thead> <tbody>"
                + probetasHtml
                + "</tbody> </table></div></div></div></div><div class=\"row\"><div class=\"col-sm-5\"></div><div class=\"col-sm-7\"></div></div></div></div></div></div></body>";

                SmtpClient cliente = new SmtpClient();
                cliente.Host = System.Configuration.ConfigurationManager.AppSettings["mailHost"];
                cliente.Port = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["mailPort"]);
                cliente.EnableSsl = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["mailEnableSsl"]);
                cliente.Credentials = new System.Net.NetworkCredential(System.Configuration.ConfigurationManager.AppSettings["mailCredentialsUser"], System.Configuration.ConfigurationManager.AppSettings["mailCredentialsPass"]);

                if (contactosObra.Count() != 0)
                {
                    foreach (ContactoObra contacto in contactosObra)
                    {
                        message.To.Clear();
                        message.To.Add(contacto.email);
                        list_enviados += contacto.nombre + ";";
                        try
                        {
                            cliente.Send(message);
                            log.Info("Mail de confirmacion de ingreso de muestra enviado a: " + list_enviados);
                        }
                        catch (SmtpException ex)
                        {
                            string msg = "mail no enviado:";
                            msg += ex.Message;
                            log.Error("Fracaso de envio de mail de ingreso de muestra. ", ex);
                        }
                        catch (InvalidOperationException ex)
                        {
                            log.Error("Fracaso de envio de mail de ingreso de muestra. ", ex);
                        }
                        catch (Exception e)
                        {
                            log.Error("Fracaso de envio de mail de ingreso de muestra. ", e);
                        }
                    }
                    //We send mail only if there is a contacto obra associated to the obra
                }
            }
            else {
                log.Info(string.Format("La Obra {0} no posee contactos al que se le pueda enviar correo", obra.nombreObra.ToString()));
            }
            log.Info("EnvioCorreo(out)");
        }

/*
        public ActionResult getGuias()
        {
            var abcd = "6921279,6921305,6921351,6921477,6936812,6936803,6936821,6936834,6936871,6936917,6936952,6893053,6893072,6893104,6893082,6893101,6893104,6893104,6893103,6893103,6893103,6893103,6893104,6893093,6893139,6893144,6893173,6893193,6893211,6893234,6893248,6893284,6893340,6893325,6893300,6893363,6893380,6893401,6893409,6893481,6893462,6893439,6893421,6935503,6907397,6907437,6907475,6907465,6907544,6907559,6907673,6907642,6907696,6907720,6907793,6907891,6907890,6905123,6905176,6905283,6905328,6905365,6905360,6905333,6905362,6905343,6905470,6919539,6919546,6919709,6919732,6919736,6919721,6919722,6919814,6919909";
            List<string> guias = abcd.Split(',').ToList();
            guias = guias.Distinct().ToList();
            foreach (var guiaString in guias)
            {
                int numeroGuia = int.Parse(guiaString);
                CmdGuia model = new CmdGuia();
                var idParam = new SqlParameter
                {
                    ParameterName = "guia",
                    Value = numeroGuia
                };

                //get query en webConfig
                
                string query = "[dbo].[p_consulta_guia] @guia";

                model = db2.Database.SqlQuery<CmdGuia>(query, idParam).FirstOrDefault();
                GuiaDespacho guia = new GuiaDespacho();
                guia.numeroGuia = int.Parse(model.guia);
                guia.fecha = Convert.ToDateTime(model.fecha);
                guia.chofer = model.chofer;
                guia.cantidad = decimal.Parse(model.cant, CultureInfo.InvariantCulture);
                guia.Centro = model.centro;
                guia.codigoHormigon = model.cod_producto;
                guia.nombreProducto = model.nom_prod;
                guia.hr_salida_planta = model.hr_salida_planta;
                guia.numeroCamion = int.Parse(model.camion);
                guia.nv = model.nv;
                Obra obra = new Obra();
                obra.codCliente = model.cod_cliente;
                obra.rutCliente = model.rut_clte;
                obra.nombreCliente = model.nom_clte;
                obra.codObra = int.Parse(model.cod_obra);
                obra.nombreObra = model.obra;
                obra.direccionObra = model.direccion_obra;
                GuiaDespacho guiadb = new GuiaDespacho();
                guiadb = db.GuiaDespacho.Where(g => g.numeroGuia == guia.numeroGuia && g.fecha == guia.fecha).FirstOrDefault();
                if (guiadb == null)
                {
                    db.GuiaDespacho.Add(guia);
                }
                else
                {
                    string zxcv = "dsadsad";
                }
            }
            return View();
        }
        */
    }
}
