using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CBB_ARES.Models
{
    [Table("tp_edad", Schema = "dbo")]
    public class Edad
    {
        [Key]
        public int idEdad { get; set; }

        public string cod_edad { get; set; }

        public string descr_edad { get; set; }

        public int edad { get; set; }
    }
}