using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models
{
    [Table("tp_cono", Schema = "dbo")]
    public class Cono
    {
        [Key]
        public int idCono { get; set; }

        public string cod_cono { get; set; }

        public string descr_cono { get; set; }
    }
}