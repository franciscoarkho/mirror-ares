using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models
{
    [Table("tp_grado", Schema = "dbo")]
    public class Grado
    {
        [Key]
        public int idGrado { get; set; }

        public string cod_tipo_grado { get; set; }

        public string descr_tipo_grado { get; set; }
    }
}