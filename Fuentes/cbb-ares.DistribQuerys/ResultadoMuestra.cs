using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cbb_ares.DistribQuerys

{
    public class ResultadoMuestra
    {
        public DateTime fecha { get; set; }
        public string numero_muestra { get; set; }
        public string numero_guia { get; set; }
        public string obra { get; set; }
        public string codigo_hormigon { get; set; }
        public string hormigon { get; set; }
        public string tipo { get; set; }
        public string grado { get; set; }
        public string nivel_confianza { get; set; }
        public string tamano_maximo { get; set; }

        public string cono { get; set; }
        public string cemento { get; set; }
        public string colocacion { get; set; }
        public float cono_llegada_obra { get; set; }
        public string tipo_probeta { get; set; }
        public float cem_teo { get; set; }
        public float cem_real { get; set; }
        public float R1 { get; set; }
        public float R3 { get; set; }
        public float R7 { get; set; }

        public float R28_1 { get; set; }
        public float R28_2 { get; set; }
        public float R28_estimado { get; set; }
        public float R7_R28 { get; set; }
        public float fi { get; set; }
        public float fo { get; set; }
        public float fc_k1 { get; set; }
        public float tol { get; set; }
        public string clasificacion { get; set; }
        public string cod_obra { get; set; }

        public string centro { get; set; }
        public string link { get; set; }
        public float R56 { get; set; }
        public float R90 { get; set; }
        public string comentarios { get; set; }
        public string estado { get; set; }
        public string laboratorio { get; set; }
        public float D1 { get; set; }
        public float D3 { get; set; }
        public float D7 { get; set; }

        public float D28_1 { get; set; }
        public float D28_2 { get; set; }
        public float D56 { get; set; }
        public float D90 { get; set; }
        public string operador { get; set; }
        public string hora_carga { get; set; }
        public string hora_salida_planta { get; set; }
        public string hora_llegada_obra { get; set; }
        public string hora_inicio_descarga { get; set; }
        public string hora_extraccion_muestra { get; set; }

        public string hora_termino_descarga { get; set; }
        public string hora_salida_obra { get; set; }
        public string hora_llegada_planta { get; set; }
        public string tipo_cemento { get; set; }
        public string aditivo_1 { get; set; }
        public string aditivo_2 { get; set; }
        public string laboratorista { get; set; }
        public string temperatura_hormigon { get; set; }
        public string temperatura_ambiente { get; set; }
        public string cantidad_aditivo_1 { get; set; }
        public string cantidad_aditivo_2 { get; set; }
        public string um_adit1 { get; set; }
        public string um_adit2 { get; set; }

    }
}
