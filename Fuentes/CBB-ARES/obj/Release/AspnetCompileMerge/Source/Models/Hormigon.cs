using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models
{
    [Table("Hormigon", Schema = "dbo")]
    public class Hormigon
    {
        [Key]
        public int idHormigon { get; set; }
        public string item_code { get; set; }
        public string descr { get; set; }
        public string tipo_Hormigon { get; set; }
        public string resistencia { get; set; }
        public string nivelConfianza  { get; set; }
        public string tamanno_Maximo  { get; set; }
        public string cono  { get; set; }
        public string edad { get; set; }
        public string tipoColocacion  { get; set; }
    }
}