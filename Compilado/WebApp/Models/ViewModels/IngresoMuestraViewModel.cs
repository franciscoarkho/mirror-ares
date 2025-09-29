using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CBB_ARES.Models.ViewModels
{
    public class IngresoMuestraViewModel
    {
        public Obra obra { get; set; }
        public Muestra muestra { get; set; }
        public GuiaDespacho guia { get; set; }
    }
}