using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace cbbAres.ws
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "svcCBBMuestrasV2" en el código, en svc y en el archivo de configuración a la vez.
    // NOTA: para iniciar el Cliente de prueba WCF para probar este servicio, seleccione svcCBBMuestrasV2.svc o svcCBBMuestrasV2.svc.cs en el Explorador de soluciones e inicie la depuración.
    public class svcCBBMuestrasV2 : IsvcCBBMuestrasV2
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public GuiaDespachoResult getDatosGuiaV2(string fecha, string nroGuia)
        {
            svcCBBMuestrasV2.log.Info((object)"getDatosGuiaV2(in) - Guia Nro: " + nroGuia);
            svcCBBMuestras aux = new svcCBBMuestras();
            return aux.getDatosGuia(fecha, nroGuia);
        }
        public svcResultCodeV2 updateDatosMuestraV2(Muestra muestra)
        {
            svcCBBMuestrasV2.log.Info((object)"updateDatosMuestraV2(in) - Guia Nro: " + muestra.numeroGuia.ToString());
            svcCBBMuestras auxMuestra = new svcCBBMuestras();
            svcResultCode auxResultCode = new svcResultCode();
            //
            string[] arr;
            bool errorSolicitante = true;
            string conf = System.Configuration.ConfigurationManager.AppSettings["valoresSolicitante"];
            arr = conf.Split(',');
            if (muestra.solicitante == null) {
                svcCBBMuestrasV2.log.Debug((object)("Valor para Solicitante no válido (out)"));
                return svcResultCodeV2.ErrSolicitante;
            }
            foreach (string aux in arr)
            {
                if (aux.ToUpper() == muestra.solicitante.ToString().ToUpper())
                {
                    errorSolicitante = false;
                    break;
                }
            }
            if (errorSolicitante)
            {
                svcCBBMuestrasV2.log.Debug((object)("Valor para Solicitante no válido (out)"));
                return svcResultCodeV2.ErrSolicitante;
            }
            //  

            auxResultCode = auxMuestra.updateDatosMuestra(muestra);
            svcResultCodeV2 objResultCodeV2 = auxResultCode.Cast<svcResultCodeV2>();
            return objResultCodeV2;
        }
        public svcResultCodeV2 anularMuestraV2(EstadoMuestra datosEstado)
        {
            svcCBBMuestrasV2.log.Info((object)"anularMuestraV2(in)");
            svcCBBMuestras auxMuestra = new svcCBBMuestras();
            svcResultCode auxResultCode = new svcResultCode();
            auxResultCode = auxMuestra.anularMuestra(datosEstado);
            svcResultCodeV2 objRResultCodeV2 = auxResultCode.Cast<svcResultCodeV2>();
            return objRResultCodeV2;
        }
    }
}
    
