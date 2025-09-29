using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models
{
    [Table("tp_tamano_maximo", Schema = "dbo")]
    public class TamanoMax
    {
        [Key]
        public int idTamanoMax { get; set; }

        public string cod_tamano_maximo { get; set; }

        public string descr_tamano_maximo { get; set; }
    }
}