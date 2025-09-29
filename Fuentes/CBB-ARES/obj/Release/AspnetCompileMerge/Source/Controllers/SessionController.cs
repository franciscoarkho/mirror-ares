using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using CBB_ARES.Models;
using System.Net.Mail;
using System.Threading;

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private _Contexto db = new _Contexto();
        [AllowAnonymous]
        public ActionResult Iniciar()
        {
            log.Info("Iniciar(in - out)");
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Iniciar(LoginViewModel model)
        {
            log.Info("Iniciar_Post(in)");
            if (ModelState.IsValid)
            {
                /*
                 1. First check against APIAPA.
                 */
                //var apa = new APIAPA();
                //var auth = apa.fn_ValidaClave(model.usuario, model.clave);


                /*
                 2. If user not in APIAPA database, check againt Ares own database.
                 */
                Usuario user = new Usuario();
                string clave = "";
                clave = user.encriptar(model.clave);
                var connectedUser = db.Usuario.Where(u => u.usuario == model.usuario && u.clave == clave).FirstOrDefault();
                if (connectedUser == null)
                {
                    log.Info("Tentativa de conexion fallada, nombre de usuario: " + model.usuario);
                    log.Info("Iniciar_Post(out)");
                    return View("ContrasenaIncorrecta");
                }
                else
                {
                    if (!connectedUser.estado)
                    {
                        log.Info("Iniciar_Post(out)");
                        return (View("UsuarioDesactivado"));
                    }
                    var claims = new List<Claim>();
                    claims.Add(new Claim(ClaimTypes.Name, model.usuario));
                    claims.Add(new Claim(ClaimTypes.NameIdentifier, model.usuario));
                    claims.Add(new Claim(ClaimTypes.Email, connectedUser.email));
                    claims.Add(new Claim("Laboratorio", connectedUser.idLaboratorio.ToString()));
                    claims.Add(new Claim(ClaimTypes.Role, connectedUser.rol.ToString()));
                    claims.Add(new Claim("idUser", connectedUser.idUser.ToString()));
                    var usuario = new ClaimsIdentity(claims, DefaultAuthenticationTypes.ApplicationCookie);

                    //recuperar las infos del usuario en cualquier lugar del software
                    var claimsPrincipal = new ClaimsPrincipal(usuario);
                    Thread.CurrentPrincipal = claimsPrincipal;

                    var props = new AuthenticationProperties { IsPersistent = model.recordarme };

                    HttpContext.GetOwinContext().Authentication.SignOut();
                    HttpContext.GetOwinContext().Authentication.SignIn(props, usuario);

                    log.Info("Usuario " + connectedUser.usuario + " autentificado.");
                    log.Info("Iniciar_Post(out)");
                    return RedirectToAction("Index", "Home");
                }
            }
            return View(model);
        }

        public ActionResult Cerrar()
        {
            log.Info("Cerrar(in)");
            log.Info("Usuario " + User.Identity.Name + ": sesion cerrada");

            //killing documenation cookie
            if(Request.Cookies["rol_cookie"] != null)
            {
                HttpCookie rol_cookie = new HttpCookie("rol_cookie");
                rol_cookie.Expires = DateTime.Now.AddDays(-1d);
                Response.Cookies.Add(rol_cookie);
            }

            HttpContext.GetOwinContext().Authentication.SignOut();
            log.Info("Cerrar(out)");
            return Redirect("Iniciar");
        }

        [AllowAnonymous]
        public ActionResult Recuperar()
        {
            log.Info("Recuperar(in - out)");
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public ActionResult Recuperar(Usuario model)
        {
            log.Info("Recuperar_Post(in)");
            var test = ModelState.IsValid;
            if (ModelState.IsValid)
            {
                Usuario UsuarioDb = db.Usuario.Where(u => u.email == model.email && u.usuario == model.usuario).FirstOrDefault();
                if (UsuarioDb != null)
                {
                    UsuarioDb.claveValida = UsuarioDb.desencriptar(UsuarioDb.clave);
                    string receptor = UsuarioDb.email;
                    string strMailFrom = System.Configuration.ConfigurationManager.AppSettings["mailFrom"];
                    string asunto = "Recuperacion clave";
                    string mensaje = "Su clave es: " + UsuarioDb.claveValida + ".\n\n\n " +
                        "<br> Nota: Se recomienda cambiar contraseña.</br>\n\n" +
                        "Para cambiar contraseña: hacer click en boton de configuracion del menu principal.";
                    MailMessage message = new MailMessage();

                    message.From = new MailAddress(strMailFrom);
                    message.To.Add(receptor);
                    message.Subject = asunto;
                    message.IsBodyHtml = true;
                    message.Body = mensaje;

                    SmtpClient nombreCliente = new SmtpClient();
                    nombreCliente.Host = System.Configuration.ConfigurationManager.AppSettings["mailHost"];
                    nombreCliente.Port = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["mailPort"]);
                    nombreCliente.EnableSsl = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["mailEnableSsl"]);
                    nombreCliente.Credentials = new System.Net.NetworkCredential(System.Configuration.ConfigurationManager.AppSettings["mailCredentialsUser"], System.Configuration.ConfigurationManager.AppSettings["mailCredentialsPass"]);
                    try
                    {
                        nombreCliente.Send(message);
                        log.Info("Mail de recuperacio de clave enviado a " + model.usuario);
                    }
                    catch (SmtpException ex)
                    {
                        string msg = "mail no enviado:";
                        msg += ex.Message;
                        log.Error("Fracasso de envio de mail de recuperacio de clave para " + model.usuario, ex);
                        log.Info("Recuperar_Post(out)");
                        return RedirectToAction("Error");
                    }
                }
            }
            log.Info("Recuperar_Post(out)");
            return View(model);
        }


        //Tests Arnaud - implementation API APA
        //    [AllowAnonymous]
        //    [ValidateAntiForgeryToken]
        //    [HttpPost]
        //    public ActionResult IniciarWithAPA(LoginViewModel model, string returnUrl)
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            string p_apl = System.Configuration.ConfigurationManager.AppSettings.Get("p_apl");
        //            string p_mod = System.Configuration.ConfigurationManager.AppSettings.Get("p_mod");
        //            var apiApa = new APIAPA();
        //            bool claveCorrecta = apiApa.fn_ValidaClave(model.usuario, model.clave);
        //            bool accesoApp = apiApa.fn_Access(model.usuario, p_apl, p_mod, string.Empty);
        //            if (claveCorrecta && accesoApp)
        //            {
        //                string nombre = apiApa.fn_UserAtrib(model.usuario, "usr_displayname");

        //                List<Claim> claims = new List<Claim>();
        //                claims.AddRange(new List<Claim>
        //                {
        //                    new Claim(ClaimTypes.Name, nombre),
        //                    new Claim(ClaimTypes.Email, model.usuario),
        //                    new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", model.usuario),
        //                    new Claim("http://schemas.microsoft.com/accesscontrolservice/2010/07/claims/identityprovider", model.usuario)
        //                });

        //                var usuario = new ClaimsIdentity(claims, DefaultAuthenticationTypes.ApplicationCookie);
        //                HttpContext.GetOwinContext().Authentication.SignOut();
        //                HttpContext.GetOwinContext().Authentication.SignIn(new AuthenticationProperties() { IsPersistent = model.recordarme }, usuario);

        //                return RedirectToLocal(returnUrl);
        //            }
        //        }
        //        ModelState.AddModelError("", "Usuario y/o contraseña incorrectos");
        //        return View(model);
        //    }
    }
}