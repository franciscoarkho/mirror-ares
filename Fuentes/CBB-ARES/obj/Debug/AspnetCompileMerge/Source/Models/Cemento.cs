using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models
{
    [Table("tp_cemento", Schema = "dbo")]
    public class Cemento
    {
        [Key]
        public int idCemento { get; set; }

        public string cod_tipo_cemento { get; set; }

        public string etiqueta { get; set; }
    }
}