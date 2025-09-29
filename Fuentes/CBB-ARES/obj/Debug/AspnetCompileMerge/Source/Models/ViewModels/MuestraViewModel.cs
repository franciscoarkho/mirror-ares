using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models.ViewModels
{
    public class MuestraViewModel
    {
        public int idMuestra { get; set; }

        [Display(Name = "# Muestra")]
        public int numMuestra { get; set; }

        [Display(Name ="Fecha")]
        public DateTime fecha { get; set; }

        public string urlToFicha { get; set; }

        [Display(Name = "Guia despacho CBB")]
        public int codGuiDespacho { get; set; }

        [Display(Name ="Obra")]
        public string nameObra { get; set; }

        [Display(Name = "Direccion Obra")]
        public string direccionObra { get; set; }

        [Display(Name = "Empresa constructora")]
        public string nameEmpresa { get; set; }

        [Display(Name ="Estado")]
        public string estado { get; set; }
    }
}