using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CBB_ARES.Models
{
    [Table("Certificado", Schema = "dbo")]
    public class Certificado
    {
        [Key]
        [InverseProperty("certificado")]
        public int id { get; set; }

        public string pathToFile { get; set; }

        [Display(Name = "Sucursal")]
        public string sucursal { get; set; }

        [Display(Name = "Nombre del certificado")]
        public string nombre { get; set; }

        public int idLaboratorio { get; set; }
        [ForeignKey("idLaboratorio")]
        public Laboratorio laboratorio { get; set; }
    }
}