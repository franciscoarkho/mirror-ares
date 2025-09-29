using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models
{
    [Table("Centro", Schema = "dbo")]
    public class Centro
    {
        [Key]
        public int idCentro { get; set; }

        public string codigoCentro { get; set; }

        public string descr { get; set; }
    }
}