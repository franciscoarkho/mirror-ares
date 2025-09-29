using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using System.Runtime.Serialization;

namespace CBB_ARES.Models
{
    [Table("Muestra", Schema = "dbo")]
    public class Muestra
    {
        [Key]
        [InverseProperty("muestra")]
        public int idMuestra { get; set; }

        [Display(Name = "Fecha Hora Muestra :")]
        [DataType(DataType.Date)]
        public DateTime fechaMuestra { get; set; }
        [Display(Name = "Hora Muestra :")]
        [DataType(DataType.Time)]
        public string horaMuestra { get; set; }
        [Display(Name = "Hora Inicio Descrga :")]
        [DataType(DataType.Time)]
        public string horaInicioDescrga { get; set; }
        [Display(Name = "# Muestra :")]
        [Remote("VerificarMuestra", "IngresoMuestra", ErrorMessage = "Ingrese un numero de muestra valido")]
        public int numeroMuestra { get; set; }
        [Display(Name = "T° Ambiente :")]
        public decimal tAmbiente { get; set; }
        [Display(Name = "T° Hormigón :")]
        public decimal tHormigon { get; set; }
        [Display(Name = "Tipo Compactacion :")]
        public string tipoCompactacion { get; set; }
        [Display(Name = "Tipo Probeta : ")]
        public string tipoProbeta { get; set; }
        [Display(Name = "Asentamiento :")]
        public string asentamiento { get; set; }
        [Display(Name = "Aditivo en Obra :")]
        public string aditivo { get; set; }
        [Display(Name = "Curado En Obra :")]
        public string curadoEnObra { get; set; }
        [Display(Name = "Colocado En :")]
        public string ColocadoEn { get; set; }
        [Display(Name = "T° Agua Ciba:")]
        public decimal TaguaCiba { get; set; }
        [Display(Name = "N° Ciba :")]
        public int numeroCiba { get; set; }
        [Display(Name = "Muestreado Por: ")]
        public string muestreadoPor { get; set; }
        [Display(Name = "Hora llegada :")]
        [DataType(DataType.Time)]
        public string horaLlegada { get; set; }
        [Display(Name = "Hora Salida :")]
        [DataType(DataType.Time)]
        public string horaSalida { get; set; }
        [Display(Name = "Mixero :")]
        public bool mixero { get; set; }
        [Display(Name = "Resp. Obra")]
        public bool responsableObra { get; set; }
        [Display(Name = "Muestra Se Extrae A :")]
        public int muestraSeExtraeA { get; set; }
        [Display(Name = "N° Cono :")]
        public string NumeroCono { get; set; }
        [Display(Name = "N° Termometro :")]
        public string NumeroTermometro { get; set; }
        [Display(Name = "N° Flexómetro :")]
        public string NumeroFlexometro { get; set; }
        [Display(Name = "N° Vibrador :")]
        public string NumeroVibra { get; set; }
        [Display(Name = "N° Sonda :")]
        public string NumeroSonda { get; set; }
        public List<Probeta> probeta { get; set; }
        [Display(Name = "Observaciones :")]
        public string observaciones { get; set; }
        public string observacionConfirmacion { get; set; }
        public int idLab { get; set; }
        [ForeignKey("idLab")]
        public Laboratorio laboratorio { get; set; }
        public int idGuia { get; set; }
        [ForeignKey("idGuia")]
        public GuiaDespacho guia { get; set; }

        public string numeroCertificado { get; set; }
        [Display(Name = "Link Certificado :")]
        public string linkToCertificado { get; set; }

        public bool uploadCertif { get; set; }

        //Campos adiconales que son necesarios; no son presentes en el formulario por el momento
        public int nivelConfianza { get; set; }


        [Display(Name = "Cantidad de Probetas :")]
        public int cantidadMuestras { get; set; }
        [Display(Name = "Solicitante :")]
        [DataType(DataType.Text)]
        public string solicitante { get; set; }
        //[Display(Name = "Solicitante :")]
        //[DataType(DataType.Text)]
        //public EnumSolicitante solicitante {get;set;}



    }
    public enum EnumSolicitante
    {
        [EnumMemberAttribute(Value = "Constructora")]
        Constructora = 1,
        [EnumMemberAttribute(Value = "Hormigonera")]
        Hormigonera = 2,
        [EnumMemberAttribute(Value = "Muestra interna")]
        MuestraInterna = 3,
        [EnumMemberAttribute(Value = "Otro")]
        Otro = 4
    }
}