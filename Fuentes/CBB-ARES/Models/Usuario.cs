using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using System.Text;
using System.Security.Cryptography;
//using static APIAPA;

namespace CBB_ARES.Models
{
    public enum Roles { AdminLab, TomMuestra, IngresoResultados, AdminAres, JefePlanta, UsuarioNuevo, ConsultaReporte };
    //rol ares: adminAres, JefePlanta, ConsultaReporte
    [Table("Usuario", Schema = "dbo")]
    public class Usuario
    {
        [Key]
        public int idUser { get; set; }

        [Remote("checkUniqueName", "Usuarios", ErrorMessage = "Este nombre de usuario ya existe.", AdditionalFields = "idUser")]
        [Display(Name = "Usuario")]
        public string usuario { get; set; }
        [NotMapped]
        [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[$@!%*?&_#.-]).{8,213}$", ErrorMessage = "Contraseña debe contener al menos 1 mayuscula, Contraseña debe contener al menos 1 miniscula,  Contraseña debe contener al menos 1 numero, Contraseña debe contener al menos 1 caracter especial, Contraseña debe contener al menos 8 caracteres")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string claveValida { get; set; }
        public string clave { get; set; }
        [Display(Name = "Activo")]
        public bool estado { get; set; }
        [Display(Name = "Rol")]
        public Roles rol { get; set; }
        [Display(Name = "Dirección")]
        public string direccion { get; set; }
        [Display(Name = "Telefono")]

        [DataType(DataType.PhoneNumber)]
        public string telefono { get; set; }

        [Remote("checkUniqueEmail", "Usuarios", ErrorMessage = "Este correo de usuario ya existe.", AdditionalFields = "idUser")]
        [Display(Name = "Email")]
        [DataType(DataType.EmailAddress)]
        public string email { get; set; }
        [Display(Name = "Ciudad")]
        public string cuidad { get; set; }
        [Display(Name = "Comuna")]
        public string comuna { get; set; }

        [Display(Name = "Laboratorio")]
        public int? idLaboratorio { get; set; }
        [ForeignKey("idLaboratorio")]
        [Display(Name = "Laboratorio")]
        public Laboratorio laboratorio { get; set; }

        [Display(Name = "Centros")]
        public virtual List<string> cod_centros { get { return _cod_centros; } set{ _cod_centros = value; } }

        private List<string> _cod_centros;

        public string cod_centros_serialized
        {
            get { if(_cod_centros == null) { return ""; } else { return String.Join(";", _cod_centros); } }
            set { _cod_centros = value.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList(); }
        }
        public string encriptar(string clave)
        {
            try
            {

                string key = "Ares"; //llave para encriptar datos

                byte[] keyArray;

                byte[] Arreglo_a_Cifrar = UTF8Encoding.UTF8.GetBytes(clave);

                //Se utilizan las clases de encriptación MD5

                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();

                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));

                hashmd5.Clear();

                //Algoritmo TripleDES
                TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();

                tdes.Key = keyArray;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                ICryptoTransform cTransform = tdes.CreateEncryptor();

                byte[] ArrayResultado = cTransform.TransformFinalBlock(Arreglo_a_Cifrar, 0, Arreglo_a_Cifrar.Length);

                tdes.Clear();

                //se regresa el resultado en forma de una cadena
                clave = Convert.ToBase64String(ArrayResultado, 0, ArrayResultado.Length);

            }
            catch (Exception)
            {
                clave = "";
            }
            return clave;
        }
        public string desencriptar(string clave)
        {
            try
            {
                string key = "Ares";
                byte[] keyArray;
                byte[] Array_a_Descifrar = Convert.FromBase64String(clave);

                //algoritmo MD5
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();

                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));

                hashmd5.Clear();

                TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();

                tdes.Key = keyArray;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                ICryptoTransform cTransform = tdes.CreateDecryptor();

                byte[] resultArray = cTransform.TransformFinalBlock(Array_a_Descifrar, 0, Array_a_Descifrar.Length);

                tdes.Clear();
                clave = UTF8Encoding.UTF8.GetString(resultArray);

            }
            catch (Exception)
            {
                clave = "";
            }
            return clave;
        }


        // ------- tests API APA

        //public bool tieneRolAPA(string p_User, string sys_AppName, string sys_RolPEL)
        //{
        //    APIAPA oAPIAPA = new APIAPA();
        //    Array roles = oAPIAPA.fn_RolesUserApl(p_User, sys_AppName);

        //    int i = 0;
        //    while (i < roles.Length && roles.GetValue(i).ToString() != sys_RolPEL)
        //    {
        //        ++i;
        //    }

        //    return i != roles.Length;
        //}

        //public void InicilizarCon_UserPrincipalName(string strUserPrincipalName, string strDomino, string strAppName)
        //{
        //    APIAPA oApiAPA = new APIAPA();
        //ActiveDirectory.CBBAPIAPA oApiApa_ = new ActiveDirectory.CBBAPIAPA();

        //oApiApa.Login = strUserPrincipalName.Split('@')[0];
        //oApiApa.Dominio = strDomino;
        //oApiApa.userPrincipalName = strUserPrincipalName;
        //this.usuario = strUserPrincipalName;
        //this.Nombre = oApiAPA.fn_UserAtrib(usuario, "usr_displayname");

        //this.Rut = oApiAPA.fn_UserAtrib(usuario, "usr_rut");
        //this.DVRut = oApiAPA.fn_UserAtrib(usuario, "USR_DIGITO");
        //this.RutEmpresa = oApiAPA.fn_UserAtrib(usuario, "USR_RUT_EMPRESA");
        //this.DVRutEmpresa = oApiAPA.fn_UserAtrib(usuario, "USR_DIG_EMPRESA");
        //this.NombreEmpresa = oApiAPA.fn_UserAtrib(usuario, "USR_NOMBRE_EMPRESA");
        //this.Email = oApiAPA.fn_UserAtrib(usuario, "usr_email");
        //this.login = strUserPrincipalName.Split('@')[0];
        //    Array arrRoles = oApiAPA.fn_RolesUserApl(usuario, strAppName);
        //    string roles = "|";
        //    foreach (string rol in arrRoles) {
        //        roles = roles + rol + "|";
        //    }
        //}        
    }
}