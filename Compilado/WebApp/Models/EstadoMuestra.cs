using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CBB_ARES.Models
{
    [Table("EstadoMuestra", Schema = "dbo")]
    public class EstadoMuestra

    {
        [Key]
        public int idEstadoMuestra { get; set; }
        [Display(Name = "# Muestra")]
        public int numeroMuestra { get; set; }
        [Display(Name = "# Estado")]
        public bool estado { get; set; }
        
        [Display(Name = "# Observación")]
        public string observacion { get; set; }
        [Display(Name = "# Certificado")]
        public string urlCertificado { get; set; }
     
        public DateTime fechaAnulacion { get; set; }
        public int idMuestra { get; set; }
        [ForeignKey("idMuestra")]
        public Muestra muestra { get; set; }
    }
}