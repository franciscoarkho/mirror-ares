using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc;

namespace CBB_ARES.Models
{
    //Importante: muchos campos del modelo laboratorio son manualmente añados en el ViewModel del modelo.
    [Table("Laboratorio", Schema = "dbo")]
    public class Laboratorio
    {
        [Key]
        [InverseProperty("laboratorio")]
        public int idLaboratorio { get; set; }
        //public int cod_laboratorio { get; set; }
        [Display(Name = "Razón Social")]
        public string razonSocial { get; set; }

        [Display(Name = "RUT")]
        public string rut { get; set; }

        [Display(Name = "Icono del laboratorio")]
        [DataType(DataType.ImageUrl)]
        public string pathToIcon { get; set; }

        [Display(Name = "Activo")]
        public bool estado { get; set; }

        [Display(Name = "Certificado")]
        public bool certificado { get; set; }

        [Display(Name = "Visible")]
        public bool visible { get; set; }

        [Display(Name = "Dirección")]
        public string direccion { get; set; }

        [Display(Name = "Teléfono")]
        [DataType(DataType.PhoneNumber, ErrorMessage = "El numeor de telefono entregado no es correcto.")]
        public string telefono { get; set; }

        [Display(Name = "Cuidad")]
        public string cuidad { get; set; }

        [Display(Name = "Comuna")]
        public string comuna { get; set; }

        [Display(Name = "Contacto")]
        public string contacto { get; set; }

        [Display(Name = "E-mail")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Su correo electronico no es valido.")]
        public string email { get; set; }

        [Display(Name = "Usuarios")]
        public List<Usuario> usuarios { get; set; }

        [Display(Name = "Certificados")]
        public List<Certificado> certificados { get; set; }

        internal static object Where(Func<object, bool> p)
        {
            throw new NotImplementedException();
        }

        public Laboratorio()
        {
            visible = true;
            usuarios = new List<Usuario>();
            certificados = new List<Certificado>();
        }
    }
}