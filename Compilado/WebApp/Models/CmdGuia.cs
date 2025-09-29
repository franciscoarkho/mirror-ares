using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models
{
    public class CmdGuia
    {
        public string guia { get; set; }
        public string fecha { get; set; }
        public string nv { get; set; }
        public string cod_cliente { get; set; }
        public string rut_clte { get; set; }
        public string nom_clte { get; set; }
        public string obra { get; set; }
        public string cod_producto { get; set; }
        public string nom_prod { get; set; }
        public string cant { get; set; }
        //public string nombre_planta { get; set; }
        //public string cod_anula_guia { get; set; }
        //public string MT3_BOMBEO { get; set; }
        //public string hr_programada { get; set; }
        public string hr_salida_planta { get; set; }
        //public string hr_llegada_obra { get; set; }
        //public string hr_inicio_descarga { get; set; }
        //public string hr_salida_obra { get; set; }
        //public string hr_ingreso_planta { get; set; }
        //public string fec_salida_planta { get; set; }
        //public string fec_llegada_obra { get; set; }
        //public string fec_inicio_descarga { get; set; }

        //public string fec_salida_obra { get; set; }
        //public string fec_ingreso_planta { get; set; }
        public string centro { get; set; }
        public string cod_obra { get; set; }
        public string direccion_obra { get; set; }
        public string camion { get; set; }
        //public string estado { get; set; }
        public string hr_carga { get; set; }
        public string chofer { get; set; }
        //public bool GPS { get; set; }
        //public string pedido { get; set; }
        //public string fecha_pedido { get; set; }
        //public string fecha_carga  { get; set; }
    }
}