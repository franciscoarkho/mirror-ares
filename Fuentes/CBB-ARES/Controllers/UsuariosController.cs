using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CBB_ARES.Models;
using System.Security.Claims;
using System.Threading;
using System.Security;
using CBB_ARES.Extensions;
using System.Data.Entity.Validation;

//Action del controlador UsuariosController pueden estar llamado por tos tipos de perfil: AdminAres y AdminLab. La primera parte de las metodos son para el AdminAres, que gestiona los usuarios de manera global, y la segunda parte son para los dos roles.

namespace CBB_ARES.Controllers
{
    [Authorize]
    public class UsuariosController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private _Contexto db = new _Contexto();

        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult Index()
        {
            log.Info("Index(in)");
            //We make sure that the current user is not in the list to avoid self-delete and force edit perfil via EditMyPerfil action
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "idUser").Select(c => c.Value).FirstOrDefault());
            var usuarios = db.Usuario.Include(u => u.laboratorio).Where(u => u.idUser != idCurrentUser);
            log.Info("Index(out)");
            return View(usuarios.ToList());
        }

        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult Details(int? id)
        {
            log.Info("Details(in)");
            if (id == null)
            {
                log.Info("Details(out)");
                log.Error("Details - id nulo");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Usuario usuario = db.Usuario.Find(id);
            if (usuario == null)
            {
                log.Error("Details - usuario no encontrado");
                log.Info("Details(out)");
                return HttpNotFound();
            }
            log.Info("Details(out)");
            return View(usuario);
        }

        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult Create()
        {
            log.Info("Create(in)");
            List<SelectListItem> idsLabs = new SelectList(db.Laboratorio, "idLaboratorio", "razonSocial").ToList();
            idsLabs.Insert(0, (new SelectListItem { Text = "", Value = null }));
            ViewBag.idLaboratorio = idsLabs;

            List<SelectListItem> centros = new List<SelectListItem>();
            var centro = new List<Centro>();
            centro = db.Centro.ToList();
            for (int i = 0; i < centro.Count(); i++)
            {
                var codCentro = centro[i].codigoCentro;
                string descr_centro = centro[i].descr;
                string text = "(" + codCentro + ") - " + descr_centro;
                centros.Insert(i, (new SelectListItem { Text = text, Value = codCentro }));
            }
            centros.Insert(0, (new SelectListItem { Text = "", Value = null }));
            ViewBag.cod_centros = centros;

            log.Info("Create(out)");
            return View();
        }

        [CustomAuthorize(Roles = "AdminAres")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Usuario model)
        {
            log.Info("Create_Post(in)");
            if (ModelState.IsValid)
            {
                model.clave = model.encriptar(model.clave);
                model.clave = model.encriptar(model.claveValida);
                db.Usuario.Add(model);
                db.SaveChanges();
                log.Info("Create_Post(out)");
                return RedirectToAction("Index");
            }
            log.Info("Create_Post(out)");
            return View(model);
        }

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
            Usuario usuario = db.Usuario.Find(id);
            if (usuario == null)
            {
                log.Error("Edit - usuario no encontrado");
                log.Info("Edit(out)");
                return HttpNotFound();
            }
            List<SelectListItem> idsLabs = new SelectList(db.Laboratorio, "idLaboratorio", "razonSocial", usuario.idLaboratorio).ToList();
            idsLabs.Insert(0, (new SelectListItem { Text = "", Value = null }));
            ViewBag.idLaboratorio = idsLabs;

            List<SelectListItem> centros = new List<SelectListItem>();
            var centro = new List<Centro>();
            centro = db.Centro.ToList();
            
            //list of centros for usuarios:
            List<string> cod_Centros = db.Usuario.Where(u => u.idUser == id).FirstOrDefault().cod_centros;

            for (int i = 0; i < centro.Count(); i++)
            {
                var codCentro = centro[i].codigoCentro;
                string descr_centro = centro[i].descr;
                string text = "(" + codCentro + ") - " + descr_centro;
                centros.Insert(i, (new SelectListItem { Text = text, Value = codCentro, Selected = cod_Centros.Contains(codCentro) }));
            }
            centros.Insert(0, (new SelectListItem { Text = "", Value = null }));
            ViewBag.cod_centros = centros;
            usuario.claveValida = usuario.desencriptar(usuario.clave);
            log.Info("Edit(out)");
            return View(usuario);
        }

        [CustomAuthorize(Roles = "AdminAres")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "idUser,usuario,claveValida,estado,rol,direccion,telefono,email,cuidad,comuna,idLaboratorio, cod_centros")] Usuario user)
        {
            log.Info("Edit_Post(in)");
            var modelStateErrors = this.ModelState.Keys.SelectMany(key => this.ModelState[key].Errors);
            if (ModelState.IsValid)
            {
                user.clave = user.encriptar(user.claveValida);
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();
                log.Info("Edit_Post(out)");
                return RedirectToAction("Index");
            }
            ViewBag.idLaboratorio = new SelectList(db.Laboratorio, "idLaboratorio", "razonSocial", user.idLaboratorio);
            log.Info("Edit_Post(out)");
            return View(user);
        }

        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult Delete(int? id)
        {
            log.Info("Delete(in)");
            if (id == null)
            {
                log.Info("Delete(out)");
                log.Error("Delete - id null");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Usuario usuario = db.Usuario.Find(id);
            if (usuario == null)
            {
                log.Error("Delete - usuario non encontrado");
                log.Info("Delete(out)");
                return HttpNotFound();
            }
            log.Info("Delete(out)");
            return View(usuario);
        }

        [CustomAuthorize(Roles = "AdminAres")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int? id)
        {
            log.Info("DeleteConfirmed(in)");
            Usuario usuario = db.Usuario.Find(id);
            var idLab = usuario.idLaboratorio;
            db.Usuario.Remove(usuario);
            db.SaveChanges();
            log.Info("DeleteConfirmed(out)");
            return RedirectToAction("Index");
        }

        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult DeleteList(string ls)
        {
            log.Info("DeleteList(in)");
            if (ls == null || ls == "")
            {
                log.Error("DeleteList - id null");
                log.Info("DeleteList(out)");
                return HttpNotFound();
            }
            var prov = ls.Substring(1, ls.Length - 2);
            string[] idstrings = prov.Split('-');
            List<Usuario> users = new List<Usuario>();
            foreach (string id in idstrings)
            {
                var x = Int32.Parse(id);
                var user = db.Usuario.Find(x);
                users.Add(user);
            }
            log.Info("DeleteList(out)");
            return View("DeleteList", users);
        }

        [HttpPost, ActionName("DeleteList")]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres")]
        public ActionResult DeleteListConfirmed(string ls)
        {
            log.Info("DeleteListConfirmed_Post(in)");
            var prov = ls.Substring(1, ls.Length - 2);
            string[] idstrings = prov.Split('-');
            int? idLabToSendToAction = null;

            foreach (string id in idstrings)
            {
                var x = Int32.Parse(id);
                Usuario user = db.Usuario.Find(x);

                var idLab = user.idLaboratorio;
                if (idLab != null)
                {
                    var labUser = db.Laboratorio.Find(idLab);
                    if (labUser != null)
                    {
                        labUser.usuarios.Remove(user);
                    }
                }

                db.Usuario.Remove(user);
                idLabToSendToAction = idLab;
            }
            db.SaveChanges();
            log.Info("DeleteListConfirmed_Post(out)");
            return RedirectToAction("Index");
        }

        //AdminLab

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult IndexFromLab(int? idLab)
        {
            log.Info("IndexFromLab(in)");
            if (idLab == null)
            {
                log.Error("IndexFromLab - id null");
                log.Info("IndexFromLab(out)");
                return HttpNotFound();
            }
            //if user is AdminLab, check if this is his own lab.
            if (!checkAresAdminOrLabAdmin((int)idLab))
            {
                log.Error("IndexFromLab - usuario no autorisado");
                log.Info("IndexFromLab(out)");
                return new HttpStatusCodeResult(403);
            }
            
            var usuarios = db.Usuario.Where(c => c.idLaboratorio == idLab);

            var lab = db.Laboratorio.Find(idLab);

            if (lab == null)
            {
                log.Error("IndexFromLab - laboratorio no encontrado");
                log.Info("IndexFromLab(out)");
                return HttpNotFound();
            }

            ViewBag.idLab = idLab;
            ViewBag.razonLab = lab.razonSocial;
            ViewBag.rutLab = lab.rut;
            ViewBag.telefonoLab = lab.telefono;
            ViewBag.contactLab = lab.contacto;
            ViewBag.direccion = lab.direccion;
            ViewBag.comunaLab = lab.comuna;
            ViewBag.cuidadLab = lab.cuidad;
            ViewBag.emailLab = lab.email;
            ViewBag.pathToIcon = lab.pathToIcon;
            ViewBag.certificado = lab.certificado;
            ViewBag.estado = lab.estado;
            log.Info("IndexFromLab(out)");
            return View(usuarios);
        }

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult CreateFromLab(int? idLab)
        {
            log.Info("CreateFromLab(in)");
            if (idLab == null)
            {
                log.Info("CreateFromLab(out)");
                log.Error("CreateFromLab - id null");
                return HttpNotFound();
            }
            //if user is AdminLab, check if this is his own lab.
            if (!checkAresAdminOrLabAdmin((int)idLab))
            {
                log.Info("CreateFromLab(out)");
                log.Error("CreateFromLab - usuario no autorisado");
                return new HttpStatusCodeResult(403);
            }

            //We limite roles posibles to roles for a member of a lab (ie none of roles for ARES members)
            var selectList = Enum.GetValues(typeof(Roles))
                .Cast<Roles>()
                .Where(e => e != Roles.AdminAres)
                .Where(e => e != Roles.JefePlanta)
                .Where(e => e != Roles.UsuarioNuevo)
                .Select(e => new SelectListItem
                {
                    Value = ((int)e).ToString(),
                    Text = e.ToString()
                });

            ViewBag.roles = selectList;
            ViewBag.idLab = idLab;
            log.Info("CreateFromLab(out)");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult CreateFromLab(int idLab, Usuario model, string roles)
        {
            log.Info("CreateFromLab_Post(in)");
            if (ModelState.IsValid)
            {
                var rol = (Roles)Int32.Parse(roles);
                model.rol = rol;
                model.idLaboratorio = idLab;
                model.clave = model.encriptar(model.claveValida);
                var lab = db.Laboratorio.Find(idLab);
                db.Usuario.Add(model);
                db.SaveChanges();
                log.Info("CreateFromLab_Post(out)");
                return RedirectToAction("IndexFromLab", new { idLab = idLab });
            }
            log.Info("CreateFromLab_Post(out)");
            return View(model);
        }

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult EditFromLab(int? idLab, int? idUser)
        {
            log.Info("EditFromLab(in)");
            if (idUser == null || idLab == null)
            {
                log.Error("EditFromLab - id null");
                log.Info("EditFromLab(out)");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //if user is AdminLab, check if this is his own lab.
            if (!checkAresAdminOrLabAdmin((int)idLab))
            {
                log.Error("EditFromLab - usuario no autorisado");
                log.Info("EditFromLab(out)");
                return new HttpStatusCodeResult(403);
            }
            Usuario usuario = db.Usuario.Find(idUser);
            if (usuario == null)
            {
                log.Error("EditFromLab - objeto no encontrado");
                log.Info("EditFromLab(out)");
                return HttpNotFound();
            }

            //if the user tries to modify his own perfil, we redirect to ModificarMiPerfil action
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "idUser").Select(c => c.Value).FirstOrDefault());
            if(idCurrentUser == idUser)
            {
                log.Info("EditFromLab(out)");
                return RedirectToAction("ModificarMiPerfil", new { id = idUser });
            }


            var rolUser = usuario.rol;

            //We limite roles posibles to roles for a member of a lab (ie none of roles for ARES members)
            var selectList = Enum.GetValues(typeof(Roles))
                .Cast<Roles>()
                .Where(e => e != Roles.AdminAres)
                .Where(e => e != Roles.JefePlanta)
                .Where(e => e != Roles.UsuarioNuevo)
                .Where(e => e != rolUser)
                .Select(e => new SelectListItem
                {
                    Value = ((int)e).ToString(),
                    Text = e.ToString(),
                });

            //We want the current rol to be selected in view
            var selectList2 = Enum.GetValues(typeof(Roles))
                .Cast<Roles>()
                .Where(e => e == rolUser)
                .Select(e => new SelectListItem
                {
                    Value = ((int)e).ToString(),
                    Text = e.ToString(),
                    Selected = true
                });

            var to = selectList.Concat(selectList2);

            ViewBag.roles = to;
            ViewBag.idLab = idLab;
            usuario.claveValida = usuario.desencriptar(usuario.clave);
            log.Info("EditFromLab(out)");
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult EditFromLab([Bind(Include = "idUser,usuario,claveValida,estado,rol,direccion,telefono,email,cuidad,comuna,idLaboratorio")] Usuario user, int idLab, string roles)
        {
            log.Info("EditFromLab_Post(in)");
            var modelStateErrors = this.ModelState.Keys.SelectMany(key => this.ModelState[key].Errors);
            if (ModelState.IsValid)
            {
                var rol = (Roles)Int32.Parse(roles);
                user.rol = rol;
                user.clave = user.encriptar(user.claveValida);
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();
                log.Info("EditFromLab_Post(out)");
                return RedirectToAction("IndexFromLab", new { idLab = idLab });
            }
            ViewBag.idLab = idLab;
            log.Info("EditFromLab_Post(out)");
            return View(user);
        }

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult DeleteFromLab(int? id)
        {
            log.Info("DeleteFromLab(in)");
            if (id == null)
            {
                log.Error("DeleteFromLab - id null");
                log.Info("DeleteFromLab(out)");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //if user is AdminLab, check if this is his own lab.
            Usuario usuario = db.Usuario.Find(id);
            if (usuario == null)
            {
                log.Error("DeleteFromLab - objeto no encontrado");
                log.Info("DeleteFromLab(out)");
                return HttpNotFound();
            }

            //if the user tries to delete his own perfil, we do nothing
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "idUser").Select(c => c.Value).FirstOrDefault());
            if (idCurrentUser == id)
            {
                log.Info("DeleteFromLab(out)");
                return View("DeleteOwnPerfil");
            }
            log.Info("DeleteFromLab(out)");
            return View("Delete",usuario);
        }

        [HttpPost, ActionName("DeleteFromLab")]
        [ValidateAntiForgeryToken]
        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult DeleteFromLabConfirmed(int? id)
        {
            log.Info("DeleteFromLabConfirmed_Post(in)");
            Usuario usuario = db.Usuario.Find(id);
            var idLab = usuario.idLaboratorio;
            db.Usuario.Remove(usuario);
            db.SaveChanges();
            log.Info("DeleteFromLabConfirmed_Post(out)");
            return RedirectToAction("IndexFromLab", new { idLab = idLab });
        }

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        public ActionResult DeleteListFromLab(string ls)
        {
            log.Info("DeleteListFromLab(in)");
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "idUser").Select(c => c.Value).FirstOrDefault());

            var idLabCurrentUser = 0;

            if (User.IsInRole("AdminLab"))
            {
                idLabCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "Laboratorio").Select(c => c.Value).FirstOrDefault());
            }

            if (ls == null || ls == "")
            {
                log.Error("DeleteListFromLab - list null");
                log.Info("DeleteListFromLab(out)");
                return HttpNotFound();
            }
            var prov = ls.Substring(1, ls.Length - 2);
            string[] idstrings = prov.Split('-');
            List<Usuario> users = new List<Usuario>();
            int? idLab = 0;
            foreach (string id in idstrings)
            {
                var x = Int32.Parse(id);
                
                //if the user tries to delete his own perfil, we do nothing
                if (x == idCurrentUser)
                {
                    continue;
                }
                var user = db.Usuario.Find(x);

                idLab = user.idLaboratorio;
                users.Add(user);
            }
            ViewBag.idLab = idLab;
            log.Info("DeleteListFromLab(out)");
            return View("DeleteList", users);
        }

        [CustomAuthorize(Roles = "AdminAres, AdminLab")]
        [HttpPost, ActionName("DeleteListFromLab")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteListFromLabConfirmed(string ls)
        {
            log.Info("DeleteListFromLabConfirmed_Post(in)");
            var prov = ls.Substring(1, ls.Length - 2);
            string[] idstrings = prov.Split('-');
            int? idLabToSendToAction = null;

            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idCurrentUser = Int32.Parse(identity.Claims.Where(c => c.Type == "idUser").Select(c => c.Value).FirstOrDefault());

            foreach (string id in idstrings)
            {
                var x = Int32.Parse(id);

                //if the user tries to delete his own perfil, we do nothing
                if (x == idCurrentUser)
                {
                    continue;
                }

                Usuario user = db.Usuario.Find(x);

                var idLab = user.idLaboratorio;
                db.Laboratorio.Find(user.idLaboratorio).usuarios.Remove(user);
                db.Usuario.Remove(user);
                idLabToSendToAction = idLab;
            }
            db.SaveChanges();
            log.Info("DeleteListFromLabConfirmed_Post(out)");
            return RedirectToAction("IndexFromLab", new { idLab = idLabToSendToAction });
        }


        //Usuario en su propio perfil
        public ActionResult ModificarMiPerfil(int? id)
        {
            log.Info("ModificarMiPerfil(in)");
            if (id == null)
            {
                log.Info("ModificarMiPerfil(out)");
                log.Error("ModificarMiPerfil - id null");
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            var idUser = Int32.Parse(identity.Claims.Where(m => m.Type == "idUser").Select(v => v.Value).FirstOrDefault());

            if(id != idUser)
            {
                log.Info("ModificarMiPerfil(out)");
                log.Error("ModificarMiPerfil - usuario no autorisado");
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }
            Usuario usuario = db.Usuario.Find(id);
            if (usuario == null)
            {
                log.Error("ModificarMiPerfil - objeto no encontrado");
                log.Info("ModificarMiPerfil(out)");
                return HttpNotFound();
            }
            usuario.claveValida = usuario.desencriptar(usuario.clave);
            log.Info("ModificarMiPerfil(out)");
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ModificarMiPerfil([Bind(Include = "idUser,usuario,claveValida,estado,rol,direccion,telefono,email,cuidad,comuna,idLaboratorio")] Usuario user)
        {
            log.Info("ModificarMiPerfil_Post(in)");
            if (ModelState.IsValid)
            {
                try
                {
                    user.clave = user.encriptar(user.claveValida);
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                    log.Info("ModificarMiPerfil_Post(out)");
                    return RedirectToAction("Index", "Home");
                }
                catch (DbEntityValidationException ex)
                {
                    log.Debug(ex.Message.ToString());
                }
            }
            log.Info("ModificarMiPerfil_Post(out)");
            return View(user);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        [NonAction]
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

        public ActionResult checkUniqueName(Usuario model)
        {
            log.Info("checkUniqueName(in)");
            //returns true if there isn't the object in db.
            string currentName = "";
            if(model.idUser != 0)
            {
                currentName = db.Usuario.Find(model.idUser).usuario;
            }
            var numberUsuarios = db.Usuario.Where(u => u.usuario == model.usuario).Count();
            log.Info("checkUniqueName(out)");
            return Json(numberUsuarios == 0 || currentName == model.usuario, JsonRequestBehavior.AllowGet);
        }

        public ActionResult checkUniqueEmail(Usuario model)
        {
            log.Info("checkUniqueEmail(in)");
            string currentMail = "";
            if(model.idUser != 0)
            {
                currentMail = db.Usuario.Find(model.idUser).email;
            }
            var numberMails = db.Usuario.Where(u => u.email == model.email).Count();
            log.Info("checkUniqueEmail(out)");
            return Json(numberMails == 0 || currentMail == model.email, JsonRequestBehavior.AllowGet);
        }
    }
}
