using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace CBB_ARES.Models
{
   
    [Table("ContactoObra", Schema = "dbo")]
    public class ContactoObra
    {
        [Key]
        [InverseProperty("obra")]
        public int idContactoObra { get; set; }

        [Display(Name = "Nombre")]
        public string nombre { get; set; }

        [Display(Name = "Email")]
        [DataType(DataType.EmailAddress)]
        public string email { get; set; }
        [Display(Name = "Telefono")]
        public string telefono { get; set; }

        [Display(Name = "Cargo")]
        public string cargo { get; set; }

        [Display(Name = "Estado")]
        public bool estado { get; set; }

        [Display(Name = "Obra")]
        public int idObra { get; set; }

        [ForeignKey("idObra")]
        [Display(Name = "Obra")]
        public Obra obra { get; set; }
    }
}