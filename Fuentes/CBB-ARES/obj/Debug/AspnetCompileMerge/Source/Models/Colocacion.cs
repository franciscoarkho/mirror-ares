using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models
{
    [Table("tp_colocacion", Schema = "dbo")]
    public class Colocacion
    {
        [Key]
        public int idColocacion { get; set; }

        public string cod_colocacion { get; set; }

        public string descr_colocacion { get; set; }
    }
}