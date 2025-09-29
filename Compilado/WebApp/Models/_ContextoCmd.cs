using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace CBB_ARES.Models
{
    public class _ContextoCmd : DbContext
    {
        public _ContextoCmd() : base("ConnectionCMD")
        {
        }
        public void Semilla()
        {

        }
        //        Alejandro
        //para obtener la info de la guía de despacho, debes consultar

        ///* Info de Guía de despacho: */
        //[dbo].[p_consulta_guia]
        //        @guia char(8), @fecha smalldatetime = null, @pedido char(12) = null

        //ejemplo: exec p_consulta_guia  6435155


        //servidor: 10.249.83.200 (SQLTIC02-V)
        //BD: CmdSeries
        //usr: e-cfluidos
        //pwd: concmd


        //diferentes nivel de confianza:
        //select cod_nivel_confianza, descr_nivel_confianza from nivel_confianza

        /*
         *  Tipo de hormigón 
        select cod_tipo, descr_tipo from tp_tipo


/* Grado:
select cod_tipo_grado, descr_tipo_grado from tp_grado

/* Nivel de confianza: 
select cod_nivel_confianza, descr_nivel_confianza from nivel_confianza

/*Tamaño máximo
select cod_tamano_maximo, descr_tamano_maximo from tp_tamano_maximo

/*Cono:
select cod_cono, descr_cono from tp_cono

/* Cemento:
select cod_tipo_cemento, etiqueta from tp_cemento

/* Colocación:
select cod_colocacion, descr_colocacion from tp_colocacion

/*Edad: 
select cod_edad, descr_edad, edad from tp_edad

/*Hormigón: 
select distinct item_code, descr from imst where item_cat = 'HORMIG' order by item_code

/* Obra: 
// Nota: también se incorporan los ensayos de plantas que estan autorizados al usuario.

select distinct case 
		when isnumeric(ordr.cust_job_num) = 1 then
            convert(int, ordr.cust_job_num)
		else 
			0 
		end, 
proj.proj_name, ordr.cust_job_num
from e_informe_ensayo e
inner join tick
    on  e.numero_guia = tick.tkt_code
    and tick.remove_rsn_code is null
	and tick.tkt_date >= convert(varchar, dateadd(m, -6, getdate()), 101)
inner join ordr
    on ordr.order_date = tick.order_date
    and ordr.order_code = tick.order_code
    and ordr.cust_job_num is not null
inner join proj
    on ordr.proj_code = proj.proj_code
inner join usuario_ensayo_hormigon_centro u
    on tick.ship_plant_loc_code = u.centro
    and u.usuario = upper('ppalma')
order by 2
         * 
         *
         *
         
         
         */

    }
}