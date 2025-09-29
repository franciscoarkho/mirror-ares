using cbbAres.ws;
using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using log4net;
using System.Reflection;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Xml;


namespace cbbAres.ws
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IsvcCBBMuestras" en el código y en el archivo de configuración a la vez.
    [ServiceContract]
    public interface IsvcCBBMuestras
    {
        [OperationContract]
        GuiaDespachoResult getDatosGuia(string fecha, string nroGuia);
        [OperationContract]
        svcResultCode updateDatosMuestra(Muestra datos);
        [OperationContract]
        svcResultCode anularMuestra(EstadoMuestra datosEstado);
    }


    [AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
    internal sealed class OptionalAttribute : Attribute { }

    // Utilice un contrato de datos, como se ilustra en el ejemplo siguiente, para agregar tipos compuestos a las operaciones de servicio.
    [DataContract]
    public class Muestra
    {
        //public int idMuestra { get; set; }
        [DataMember]
        public DateTime fechaGuia { get; set; }
        [DataMember]
        public DateTime fechaMuestra { get; set; }
        [DataMember]
        public string horaMuestra { get; set; }
        [DataMember]
        public string horaInicioDescrga { get; set; }
        [DataMember]
        public int numeroMuestra { get; set; }
        [DataMember]
        public decimal tAmbiente { get; set; }
        [DataMember]
        public decimal tHormigon { get; set; }
        [DataMember]
        public string tipoCompactacion { get; set; }
        [DataMember]
        public string tipoProbeta { get; set; }
        [DataMember]
        public string asentamiento { get; set; }
        [DataMember]
        public string aditivo { get; set; }
        [DataMember]
        public string curadoEnObra { get; set; }
        [DataMember]
        public string ColocadoEn { get; set; }
        [DataMember]
        public decimal TaguaCiba { get; set; }
        [DataMember]
        public int numeroCiba { get; set; }
        [DataMember]
        public string muestreadoPor { get; set; }
        [DataMember]
        public string horaLlegada { get; set; }
        [DataMember]
        public string horaSalida { get; set; }
        [DataMember]
        public bool mixero { get; set; }
        [DataMember]
        public bool responsableObra { get; set; }
        [DataMember]
        public int muestraSeExtraeA { get; set; }
        [DataMember]
        public string NumeroCono { get; set; }
        [DataMember]
        public string NumeroTermometro { get; set; }
        [DataMember]
        public string NumeroFlexometro { get; set; }
        [DataMember]
        public string NumeroVibra { get; set; }
        [DataMember]
        public string NumeroSonda { get; set; }
        [DataMember]
        public string observaciones { get; set; }
        [DataMember]
        public int idLab { get; set; }
        [DataMember]
        public int numeroGuia { get; set; }
        [DataMember]
        public List<Probeta> probeta { get; set; }
        //public int idGuia { get; set; }
        //public string observacionConfirmacion { get; set; }
        //public Laboratorio laboratorio { get; set; }
        //public GuiaDespacho guia { get; set; }
        //public string numeroCertificado { get; set; }
        [DataMember]
        public string linkToCertificado { get; set; }

        //public bool uploadCertif { get; set; }
        //public int nivelConfianza { get; set; }
     
        [DataMember]
        public string solicitante {get;set;}
        //private string _cantidadMuestras = "";
   
        [DataMember]
        public string cantidadMuestras { get; set; }
        //public string cantidadMuestras
        //{
        //    get
        //    {
        //        return _cantidadMuestras;
        //    }
        //    set
        //    {
        //        _cantidadMuestras = value;
        //    }
        //}

    }
    [DataContract]
    public class GuiaDespacho
    {
        public int idGuia { get; set; }
        [DataMember]
        public string numeroGuia { get; set; }
        [DataMember]
        public string fecha { get; set; }
        public int idObra { get; set; }
        [DataMember]
        public string centro { get; set; }
        [DataMember]
        public string codigoHormigon { get; set; }
        [DataMember]
        public string cantidad { get; set; }
        [DataMember]
        public string numeroCamion { get; set; }
        [DataMember]
        public string hr_salida_planta { get; set; }
        [DataMember]
        public string chofer { get; set; }
        [DataMember]
        public string nv { get; set; }
        [DataMember]
        public string nombreProducto { get; set; }
        [DataMember]
        public Obra obra { get; set; }
    }
    public class Obra
    {
        public string codCliente { get; set; }
        [DataMember]
        public string rutCliente { get; set; }
        [DataMember]
        public string nombreCliente { get; set; }
        [DataMember]
        public string nombreObra { get; set; }
        [DataMember]
        public int codObra { get; set; }
        [DataMember]
        public string direccionObra { get; set; }
    }
    public class GuiaDespachoResult
    {
        public GuiaDespacho datosGuia { get; set; }
        public svcResultCode resultCode { get; set; } = svcResultCode.GuiaNoExiste;
    }
    public class Probeta
    {
        public int numeroProbeta { get; set; }
        public int edadEnsayo { get; set; }
        public DateTime fechaEnsayo { get; set; }
        public double? resistencia { get; set; }
        public double? densidad { get; set; }

    }
    [DataContract]
    public class EstadoMuestra
    {
        [DataMember]
        public int numeroMuestra { get; set; }
        [DataMember]
        public bool estado { get; set; }
        [DataMember]
        public string observacion { get; set; }
        [DataMember]
        public string urlCertificado { get; set; }
        [DataMember]
        public string fechaAnulacion { get; set; }
        [DataMember]
        public int idlab { get; set; }
    }
    public enum svcResultCode
    {
        Ok = 0,
        GuiaNoExiste = 1,
        GuiaDeOtraFecha = 2,
        FormatoFechaIncorrecto = 3,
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
        ValoresNullOVacio = 10,
        Error = 99
    }
    [DataContract]
    public class Hormigon
    {
        public int idHormigon { get; set; }
        [DataMember]
        public string item_code { get; set; }
        [DataMember]
        public string descr { get; set; }
        [DataMember]
        public string tipo_Hormigon { get; set; }
        [DataMember]
        public string resistencia { get; set; }
        [DataMember]
        public string nivelConfianza { get; set; }
        [DataMember]
        public string tamanno_Maximo { get; set; }
        [DataMember]
        public string cono { get; set; }
        [DataMember]
        public string edad { get; set; }
        [DataMember]
        public string tipoColocacion { get; set; }

        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public svcResultCode Add(Hormigon _hormigon)
        {
            svcResultCode result = new svcResultCode();
            log.Info((object)"Hormigon.Add (in) - Item Code: " + _hormigon.item_code.ToString());
            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ares_connection"].ConnectionString);
            SqlCommand sqlCommand = new SqlCommand("dbo.spPutHormigon", connection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@cono", (object)_hormigon.cono.ToString());
            sqlCommand.Parameters.AddWithValue("@descr", (object)_hormigon.descr.ToString());
            sqlCommand.Parameters.AddWithValue("@edad", (object)_hormigon.edad.ToString());
            sqlCommand.Parameters.AddWithValue("@item_code", (object)_hormigon.item_code.ToString());
            sqlCommand.Parameters.AddWithValue("@nivelConfianza", (object)_hormigon.nivelConfianza.ToString());
            sqlCommand.Parameters.AddWithValue("@resistencia", (object)_hormigon.resistencia.ToString());
            sqlCommand.Parameters.AddWithValue("@tamanno_Maximo", (object)_hormigon.tamanno_Maximo.ToString());
            sqlCommand.Parameters.AddWithValue("@tipoColocacion", (object)_hormigon.tipoColocacion.ToString());
            sqlCommand.Parameters.AddWithValue("@tipo_Hormigon", (object)_hormigon.tipo_Hormigon.ToString());
            SqlParameter par = new SqlParameter("@idHormigon", SqlDbType.Int);
            par.Direction = ParameterDirection.Output;
            sqlCommand.Parameters.Add(par);

            try
            {
                log.Debug((object)"Ejecutando... dbo.spPutHormigon ");
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                log.Debug((object)"Ejecutado dbo.spPutHormigon OK!");
                result = svcResultCode.Ok;
            }
            catch (Exception ex)
            {
                log.Error((object)("Error al ejecutar el procedimiento dbo.spPutHormigon. \r\n" + ex.Message));
                result = svcResultCode.Error;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
            log.Info((object)"Hormigon.Add (out)");
            return result;
        }

    }
 
}
