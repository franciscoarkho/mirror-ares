using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CBB_ARES.Models
{
    [Table("GuiaDespacho", Schema = "dbo")]
    public class GuiaDespacho
    {
        [Key]
        [InverseProperty("guia")]
        public int idGuia { get; set; }

        [Display(Name = "Numero de guía")]
        public int numeroGuia { get; set; }

        [Display(Name = "Nota de venta")]
        public string nv { get; set; }
/*
        [Display(Name = "Codigo nombreCliente")]
        public string codigonombreCliente { get; set; }

        [Display(Name = "Rut nombreCliente")]
        public string rutnombreCliente { get; set; }
        
        [Display(Name = "Nombre nombreCliente")]
        public string nombreCliente { get; set; }
*/
        [Display(Name = "Numero de camion")]
        public int numeroCamion{ get; set; }
/*
        [Display(Name = "Constructora")]
        public string constructora { get; set; }
     */
        [Display(Name = "Centro")]
        public string Centro { get; set; }

        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public DateTime fecha { get; set; }

        [Display(Name = "Código Hormigon")]
        public string codigoHormigon { get; set; }

        [Display(Name = "Nombre Producto")]
        public string nombreProducto { get; set; }

        [Display(Name = "Cantidad")]
        public Decimal cantidad { get; set; }

        [Display(Name = "Operador Mixer")]
        public string chofer { get; set; }

        public int idObra { get; set; }
        [ForeignKey("idObra")]
        public Obra obra { get; set; }

        
        //desde cmdGuia - [dbo].[p_consulta_guia]
        public string hr_salida_planta { get; set; }

    }
}