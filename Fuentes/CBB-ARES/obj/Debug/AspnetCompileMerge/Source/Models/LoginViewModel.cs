using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models
{
    public class LoginViewModel
    {
        [Display(Name = "Flag")]
        public bool flag { get; set; }
        [Required]
        [Display(Name = "Nombre de usuario")]
        public string usuario { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Clave")]
        public string clave { get; set; }

        [Display(Name = "Recordarme")]
        public bool recordarme { get; set; }
    }
}