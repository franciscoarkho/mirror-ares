using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CBB_ARES.Models.ViewModels
{
    public class CargaPlantaViewModel
    {
        [Display(Name = "Número de guía")]
        public string numeroGuia { get; set; }

        [Display(Name = "Fecha")]
        public string fecha { get; set; }

        [Display(Name = "Hora inicio")]
        public string horaInicio { get; set; }

        [Display(Name = "Hora termino")]
        public string horaTermino { get; set; }

        [Display(Name = "Hormigón")]
        public string hormigon { get; set; }

        [Display(Name = "Centro")]
        public string centro { get; set; }

        [Display(Name = "Planta")]
        public string planta { get; set; }

        [Display(Name = "Cantidad de carga")]
        public string cantidadCarga { get; set; }

        private List<ComponenteViewModel> _componentes;
        public List<ComponenteViewModel> componentes
        {
            get { if (_componentes == null) _componentes = new List<ComponenteViewModel>(); return _componentes; }
            set { _componentes = value; }
        }



        public class ComponenteViewModel
        {
            public string nombre { get; set; }
            public string cargaExigida { get; set; }
            public string cargaReal { get; set; }
            public string variacion { get; set; }
            public string cargaExigidaUnitaria { get; set; }
            public string cargaRealUnitaria { get; set; }
            public string cantidadActual { get; set; }
            public string porcentajeHumedad { get; set; }
            public string tipoCarga { get; set; }
        }
    }
}
