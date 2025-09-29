using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CBB_ARES.Models
{
    [Table("Probeta", Schema = "dbo")]
    public class Probeta
    {
        [Key]
        [InverseProperty("probeta")]
        public int idProbeta { get; set; }

        [Display(Name = "Número Probeta")]
        public int numeroProbeta { get; set; }

        [Display(Name = "Edad Ensayo")]
        public int edadEnsayo { get; set; }

        [Display(Name = "Fecha Ensayo")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime fechaEnsayo { get; set; }
        public int idMuestra { get; set; }
        [ForeignKey("idMuestra")]
        public Muestra muestra { get; set; }

        public double? resistencia { get; set; }
        public double? densidad { get; set; }

        public int numDistinctProbeta { get; set; }
    }
}