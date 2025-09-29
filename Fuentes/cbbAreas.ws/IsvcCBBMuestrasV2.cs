using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace cbbAres.ws
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IsvcCBBMuestrasV2" en el código y en el archivo de configuración a la vez.
    [ServiceContract]
    public interface IsvcCBBMuestrasV2
    {
      
        [OperationContract]
        GuiaDespachoResult getDatosGuiaV2(string fecha, string nroGuia);
        [OperationContract]
        svcResultCodeV2 updateDatosMuestraV2(Muestra datos);
        [OperationContract]
        svcResultCodeV2 anularMuestraV2(EstadoMuestra datosEstado);
    }
   
    public enum svcResultCodeV2 
    {
        Ok = 0,
        [EnumMemberAttribute(Value = "Error!_Guia_no_existe")]
        GuiaNoExiste = 1,
        [EnumMemberAttribute(Value = "Error!_Fecha_de_la_guia_no_corresponde")]
        GuiaDeOtraFecha = 2,
        [EnumMemberAttribute(Value = "Error!_Formato_de_fecha_incorrecto")]
        FormatoFechaIncorrecto = 3,
        [EnumMemberAttribute(Value = "Error!_La muestra_debe_incluir_a_lo_menos_una_probeta")]
        MuestraNoIncluyeProbetas = 4,
        [EnumMemberAttribute(Value = "Error!_Excede_el_valor_máximo_para_resistencia")]
        Maxresistencia = 5,
        [EnumMemberAttribute(Value = "Error!_Excede_el_valor_Mínimo_para_resistencia")]
        Minresistencia = 6,
        [EnumMemberAttribute(Value = "Error!_Excede_el_valor_máximo_para_densidad")]
        Maxdensidad = 7,
        [EnumMemberAttribute(Value = "Error!_Excede_el_valor_mínimo_para_densidad")]
        Mindensidad = 8,
        [EnumMemberAttribute(Value = "Error!_la_muestra_tiene_más_de_90_días,_no_puede_ser_actualizada")]
        FueraPlazo = 9,
        [EnumMemberAttribute(Value = "Error!_Hay_valores_vacios_o_nulos")]
        ValoresNullOVacio = 10,
        [EnumMemberAttribute(Value = "Error!_Solicitante_debe_ser:_Constructora,_Hormigonera,_o_Frecuencia")]
        ErrSolicitante = 11,
        Error = 99
    }
    public enum enumSolicitante
    {
        [EnumMemberAttribute(Value = "Constructora")]
        Constructora = 1,
        [EnumMemberAttribute(Value = "Hormigonera")]
        Hormigonera = 2,
        [EnumMemberAttribute(Value = "Frecuencia")]
        Frecuencia = 3
    }
}
