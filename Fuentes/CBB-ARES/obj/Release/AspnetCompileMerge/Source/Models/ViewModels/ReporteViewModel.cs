using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models.ViewModels
{
    public class ReporteViewModel
    {
        public Muestra muestra { get; set; }

        public List<Probeta> probetas { get; set; }

        public GuiaDespacho guiaDespacho { get; set; }

        public Laboratorio laboratorio { get; set; }

        public Obra obra { get; set; }

        public Dictionary<string, string> rProbetasDias = new Dictionary<string, string>();

        public Dictionary<string, string> dProbetasDias = new Dictionary<string, string>();

        public string estado { get; set; }

        public bool estadoBool { get; set; }
    }
}