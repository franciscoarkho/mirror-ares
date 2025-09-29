using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CBB_ARES.Models
{
    public class LaboratorioViewModel
    {
        public int idLaboratorio { get; set; }

        [Required]
        [Display(Name = "Razón Social")]
        [Remote("checkUniqueName", "Laboratorios", ErrorMessage = "Este nombre de laboratorio ya existe.", AdditionalFields = "idLaboratorio")]
        public string razonSocial { get; set; }

        [Display(Name = "RUT")]
        public string rut { get; set; }

        [Display(Name = "Logo")]
        [DataType(DataType.Upload)]
        [FileType(new string[] { "png","jpeg", "jpg", "gif" }, ErrorMessage = "Por favor usa un icono con formato de imagen.")]
        public HttpPostedFileBase iconoUpload { get; set; }

        [DataType(DataType.ImageUrl)]
        public string pathToIcon { get; set; }

        [Display(Name = "Activo")]
        public bool estado { get; set; }

        [Display(Name = "Lab. certificado")]
        public bool certificado { get; set; }

        [Display(Name = "Dirección")]
        public string direccion { get; set; }

        [Display(Name = "Teléfono")]
        [DataType(DataType.PhoneNumber, ErrorMessage = "El numero de telefono entregado no es correcto.")]
        public string telefono { get; set; }

        [Display(Name = "Cuidad")]
        public string cuidad { get; set; }

        [Display(Name = "Comuna")]
        public string comuna { get; set; }

        [Display(Name = "Contacto")]
        public string contacto { get; set; }

        [Display(Name = "E-mail")]
        [Required]
        [DataType(DataType.EmailAddress, ErrorMessage = "Su correo electronico no es valido.")]
        [Remote("checkUniqueMail", "Laboratorios", ErrorMessage = "Este correo ya existe.", AdditionalFields = "idLaboratorio")]
        public string email { get; set; }

        [Display(Name = "Usuarios")]
        public List<Usuario> usuarios { get; set; }

        [Display(Name = "Certificados")]
        public List<Certificado> certificados { get; set; }

        [Display(Name = "Certificado del laboratorio")]
        [DataType(DataType.Upload)]
        [FileType(new string[] { "pdf",}, ErrorMessage = "Por favor usa un archivo con formato PDF.")]
        public List<HttpPostedFile> certificadosUpload { get; set; }

        public LaboratorioViewModel()
        {
            usuarios = new List<Usuario>();
            certificados = new List<Certificado>();
        }
    }

    public class FileType : ValidationAttribute
    {
        private string[] _fileExtention;
        public FileType(string[] fileExtention)
        {
            _fileExtention = fileExtention;
        }

        public override bool IsValid(object value)
        {
            if (value == null)
            {
                return true;
            }

            var postedFileName = ((HttpPostedFileBase)value).FileName.ToLower();
            if (!_fileExtention.Contains(postedFileName.Substring(postedFileName.LastIndexOf('.') + 1)))
            {
                return false;
            }
            return true;
        }
    }
}