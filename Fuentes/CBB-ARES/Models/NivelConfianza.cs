using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models
{
    [Table("nivel_confianza", Schema = "dbo")]
    public class NivelConfianza
    {
        [Key]
        public int idNivelConfianza { get; set; }

        public string cod_nivel_confianza { get; set; }

        public string descr_nivel_confianza { get; set; }
    }
}