using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models.ViewModels
{
    public class FichaViewModel
    {
        public GuiaDespacho guia { get; set; }
        public Muestra muestra { get; set; }
        public EstadoMuestra estadoMuestra { get; set; }
    }
}