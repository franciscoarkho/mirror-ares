using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CBB_ARES.Models
{
    [Table("tp_tipo_hormigo", Schema = "dbo")]
    public class TipoHormigon
    {
        [Key]
        public int idTipo { get; set; }

        public string cod_tipo { get; set; }

        public string descr_tipo { get; set; }
    }
}