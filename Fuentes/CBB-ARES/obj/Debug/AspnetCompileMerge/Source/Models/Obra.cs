using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CBB_ARES.Models
{
    [Table("Obra", Schema = "dbo")]
    public class Obra
    {
        [Key]
        [InverseProperty("idObra")]
        public int idObra { get; set; }

        [Display(Name = "Código Cliente")]
        public string codCliente { get; set; }

        [Display(Name = "Rut Cliente")]
        public string rutCliente { get; set; }

        [Display(Name = "Nombre Cliente")]
        public string nombreCliente { get; set; }

        [Display(Name = "Nombre Obra")]
        public string nombreObra { get; set; }

        [Display(Name = "Código de Obra")]
        public int codObra { get; set; }

        [Display(Name = "Dirección Obra")]
        public string direccionObra { get; set; }
        
        public List<ContactoObra> contacto { get; set; }
        
    }
}