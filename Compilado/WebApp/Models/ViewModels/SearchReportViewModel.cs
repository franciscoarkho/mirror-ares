using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CBB_ARES.Models.ViewModels
{
    public class SearchReportViewModel
    {
        [Display(Name = "Centro")]
        public List<SelectListItem> centros { get; set; }
        [Display(Name = "Grado")]
        public List<SelectListItem> grados { get; set; }
        [Display(Name = "Tamaño Max.")]
        public List<SelectListItem> tamanoMax { get; set; }
        [Display(Name = "Cemento")]
        public List<SelectListItem> cemento { get; set; }
        [Display(Name = "Colocacion")]
        public List<SelectListItem> colocacion { get; set; }

        [Display(Name = "# Guía")]
        [RegularExpression("([0-9]+)")]
        public string numGuia { get; set; }

        [Display(Name = "Hormigón")]
        public List<SelectListItem> hormigon { get; set; }

        [Display(Name = "Tipo Hormigón")]
        public List<SelectListItem> tipoHormigon { get; set; }

        [Display(Name = "Nivel confianza")]
        public List<SelectListItem> nivelConfianza { get; set; }
        [Display(Name = "Cono")]
        public List<SelectListItem> conos { get; set; }
        [Display(Name = "Edad")]
        public List<SelectListItem> edad { get; set; }

        [Display(Name = "Obra")]
        public List<SelectListItem> obra { get; set; }

        [DataType(DataType.Date)]
        public DateTime? fromFecha { get; set; }

        [DataType(DataType.Date)]
        public DateTime? toFecha { get; set; }
    }
}