
using cbbAres.ws;
using log4net;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Caching;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace cbbAres.ws
{
    public class svcCBBMuestras : IsvcCBBMuestras
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private string[] gf = new string[50];

        public GuiaDespachoResult getDatosGuia(string fecha, string nroGuia)
        {
            svcCBBMuestras.log.Info((object)"getDatosGuia(in) - Guia Nro: " + nroGuia);
            GuiaDespachoResult guiaDespachoResult1 = new GuiaDespachoResult();
            DateTime exact;
            try
            {
                exact = DateTime.ParseExact(fecha, "dd/MM/yyyy", (IFormatProvider)CultureInfo.InstalledUICulture);
            }
            catch
            {
                svcCBBMuestras.log.Error((object)(" Formato de Fecha Incorrecto " + fecha));
                guiaDespachoResult1.resultCode = svcResultCode.FormatoFechaIncorrecto;
                return guiaDespachoResult1;
            }
            if (nroGuia == "0" || nroGuia == "" || nroGuia == null)
            {
                svcCBBMuestras.log.Error((object)("Error el campo guia Vacio o Nulo " + nroGuia));
                guiaDespachoResult1.resultCode = svcResultCode.GuiaNoExiste;
                return guiaDespachoResult1;
            }
            else
            {
                svcCBBMuestras.log.Debug((object)"Se intenta obtener datos guía (ExecuteReader)");
                SqlParameter sqlParameter = new SqlParameter("guia", nroGuia);
                _ContextoCmd db2 = new _ContextoCmd();
                CmdGuia cmdGuia2 = db2.Database.SqlQuery<CmdGuia>("[dbo].[p_consulta_guia] @guia", (object)sqlParameter).SingleOrDefault<CmdGuia>();
                try
                {
                    if (DateTime.Parse(cmdGuia2.fecha) == exact)
                    {
                        svcCBBMuestras.log.Debug((object)"objeto guía para listar");

                        SqlParameter par = new SqlParameter("descr", cmdGuia2.nom_prod);
                        Hormigon hormigon = db2.Database.SqlQuery<Hormigon>("[dbo].[spGetHormigon] @descr", (object)par).SingleOrDefault<Hormigon>();
                        if (hormigon == null)
                        {
                            svcCBBMuestras.log.Debug((object)"Hormigón no existe en BD ARES");
                            string[] elementos = cmdGuia2.nom_prod.Split('-');
                            hormigon = new Hormigon();
                            hormigon.descr = cmdGuia2.nom_prod;
                            hormigon.item_code = cmdGuia2.cod_producto;

                            if (elementos.Count() > 4 && elementos[0].Length > 7)
                            {
                                int edad = 0;
                                if (Int32.TryParse(elementos[4], out edad))
                                {
                                    string[] nivel = elementos[0].Split('(');
                                    hormigon.tipo_Hormigon = elementos[0].Substring(0, 1);
                                    hormigon.resistencia = elementos[0].Substring(1, 3);
                                    hormigon.nivelConfianza = nivel[1].Substring(0, 2);
                                    hormigon.tamanno_Maximo = elementos[1];
                                    hormigon.cono = elementos[2];
                                    hormigon.edad = elementos[4];
                                    hormigon.tipoColocacion = elementos[5].Substring(0, 1);
                                }
                                else
                                {
                                    string[] nivel = elementos[0].Split('(');
                                    hormigon.tipo_Hormigon = elementos[0].Substring(0, 1);
                                    hormigon.resistencia = elementos[0].Substring(1, 3);
                                    hormigon.nivelConfianza = nivel[1].Substring(0, 2);
                                    hormigon.tamanno_Maximo = elementos[1];
                                    hormigon.cono = elementos[2];
                                    hormigon.edad = elementos[3];
                                    hormigon.tipoColocacion = elementos[4].Substring(0, 1);
                                }
                                hormigon.Add(hormigon);
                                svcCBBMuestras.log.Debug((object)"Se insertó nuevo Hormigón: " + cmdGuia2.nom_prod.ToString().Trim());
                            } else
                            {
                                svcCBBMuestras.log.Debug((object)"El Hormigón: " + cmdGuia2.nom_prod.ToString().Trim() + " no cumple con la estructura y no se pudo almacenar.");
                            }
                        }
                        else
                        {
                            svcCBBMuestras.log.Debug((object)"Hormigón: " + cmdGuia2.nom_prod.ToString().Trim() + " existente en BD.");
                        }


                        Obra obra = new Obra();
                        GuiaDespacho guiaDespacho = new GuiaDespacho();
                        obra.nombreCliente = cmdGuia2.nom_clte;
                        obra.codObra = int.Parse(cmdGuia2.cod_obra);
                        obra.nombreObra = cmdGuia2.obra;
                        obra.direccionObra = cmdGuia2.direccion_obra;
                        obra.codCliente = cmdGuia2.cod_cliente;
                        obra.rutCliente = cmdGuia2.rut_clte;
                        guiaDespacho.nombreProducto = cmdGuia2.nom_prod.IsNull("Sin Producto");
                        guiaDespacho.obra = obra;
                        guiaDespacho.cantidad = cmdGuia2.cant;
                        guiaDespacho.centro = cmdGuia2.centro;
                        guiaDespacho.chofer = cmdGuia2.chofer.IsNull("Sin Chofer");
                        guiaDespacho.numeroCamion = cmdGuia2.camion;
                        guiaDespacho.nv = cmdGuia2.nv;
                        guiaDespacho.fecha = cmdGuia2.fecha;
                        guiaDespacho.codigoHormigon = cmdGuia2.cod_producto;
                        guiaDespacho.numeroGuia = nroGuia;
                        guiaDespacho.hr_salida_planta = cmdGuia2.hr_salida_planta.IsNull("1900-01-01");
                        guiaDespachoResult1.datosGuia = guiaDespacho;
                        guiaDespachoResult1.resultCode = svcResultCode.Ok;
                    }
                    else
                    {
                        svcCBBMuestras.log.Error((object)("Error la fecha " + fecha + "no corresponde a la guia Nº: " + nroGuia));
                        guiaDespachoResult1.resultCode = svcResultCode.GuiaDeOtraFecha;
                    }
                }
                catch (Exception ex)
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(guiaDespachoResult1.GetType());
                    StringWriter stringWriter1 = new StringWriter();
                    // StringWriter stringWriter2 = stringWriter1;
                    GuiaDespachoResult guiaDespachoResult2 = guiaDespachoResult1;
                    xmlSerializer.Serialize((TextWriter)stringWriter1, (object)guiaDespachoResult2);
                    svcCBBMuestras.log.Error((object)("Error al intentar recuperar datos de la Guia " + nroGuia.ToString() + " con fecha " + fecha.ToString() + " \r\n " + ex.Message + stringWriter1.ToString()));
                    guiaDespachoResult1.resultCode = svcResultCode.Error;
                }
                finally
                {
                    db2.Database.Connection.Close();
                    db2.Database.Connection.Dispose();
                }
                svcCBBMuestras.log.Info((object)"getDatosGuia(out)");
                return guiaDespachoResult1;
            }
        }

        public svcResultCode anularMuestra(EstadoMuestra estado)
        {
            svcResultCode result = new svcResultCode();
            svcCBBMuestras.log.Info((object)"AnularMuestra (in) - Muestra nro: " + estado.numeroMuestra.ToString());
            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ares_connection"].ConnectionString);
            SqlCommand sqlCommand = new SqlCommand("dbo.spPutEstado", connection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@fechaAnulacion", (object)DateTime.Parse(estado.fechaAnulacion));
            sqlCommand.Parameters.AddWithValue("@estado", (object)estado.estado);
            sqlCommand.Parameters.AddWithValue("@idlab", (object)estado.idlab);
            sqlCommand.Parameters.AddWithValue("@numeroMuestra", (object)estado.numeroMuestra);
            sqlCommand.Parameters.AddWithValue("@observacion", (object)estado.observacion);
            sqlCommand.Parameters.AddWithValue("@urlCertificado", (object)estado.urlCertificado);
            try
            {
                svcCBBMuestras.log.Debug((object)"Ejecutando... dbo.spPutEstado ");
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                svcCBBMuestras.log.Debug((object)"Ejecutado dbo.spPutEstado OK!");
                result = svcResultCode.Ok;
            }
            catch (Exception ex)
            {
                XmlSerializer xmlSerializer = new XmlSerializer(estado.GetType());
                StringWriter stringWriter1 = new StringWriter();
                //StringWriter stringWriter2 = stringWriter1;
                EstadoMuestra estadoMuestra = estado;
                xmlSerializer.Serialize((TextWriter)stringWriter1, (object)estadoMuestra);
                string str = stringWriter1.ToString();
                svcCBBMuestras.log.Error((object)("Error al ejecutar el procedimiento dbo.spPutEstado. \r\n" + ex.Message + str));
                result = svcResultCode.Error;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
            svcCBBMuestras.log.Info((object)"AnularMuestra (out)");
            return result;
        }

        private int putDatosGuiaAres(GuiaDespacho guia)
        {
            svcCBBMuestras.log.Info((object)"putDatosGuiaAres(in)");

            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ares_connection"].ConnectionString);
            SqlCommand sqlCommand = new SqlCommand("dbo.spPutGuia", connection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@fecha", (object)DateTime.Parse(guia.fecha));
            sqlCommand.Parameters.AddWithValue("@numeroGuia", (object)int.Parse(guia.numeroGuia));
            sqlCommand.Parameters.AddWithValue("@Centro", (object)guia.centro);
            sqlCommand.Parameters.AddWithValue("@codigoHormigon", (object)guia.codigoHormigon);
            sqlCommand.Parameters.AddWithValue("@cantidad", (object)guia.cantidad);
            sqlCommand.Parameters.AddWithValue("@numeroCamion", (object)int.Parse(guia.numeroCamion));
            sqlCommand.Parameters.AddWithValue("@hr_salida_planta", (object)guia.hr_salida_planta);
            sqlCommand.Parameters.AddWithValue("@chofer", (object)guia.chofer);
            sqlCommand.Parameters.AddWithValue("@nv", guia.nv == null ? (object)(guia.nv = "0") : (object)guia.nv);
            sqlCommand.Parameters.AddWithValue("@nombreProducto", (object)guia.nombreProducto);
            sqlCommand.Parameters.AddWithValue("@codCliente", guia.obra.codCliente == null ? (object)(guia.obra.codCliente = "0") : (object)guia.obra.codCliente);
            sqlCommand.Parameters.AddWithValue("@rutCliente", guia.obra.rutCliente == null ? (object)(guia.obra.rutCliente = "0") : (object)guia.obra.rutCliente);
            sqlCommand.Parameters.AddWithValue("@nombreCliente", (object)guia.obra.nombreCliente);
            sqlCommand.Parameters.AddWithValue("@nombreObra", (object)guia.obra.nombreObra);
            sqlCommand.Parameters.AddWithValue("@codObra", (object)guia.obra.codObra);
            sqlCommand.Parameters.AddWithValue("@direccionObra", (object)guia.obra.direccionObra);
            try
            {
                svcCBBMuestras.log.Debug((object)"ejecutando... dbo.spPutGuia");
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                svcCBBMuestras.log.Debug((object)"ejecutado dbo.spPutGuia OK!");
            }
            catch (Exception ex)
            {
                XmlSerializer xmlSerializer = new XmlSerializer(guia.GetType());
                StringWriter stringWriter1 = new StringWriter();
                GuiaDespacho guiaDespacho = guia;
                xmlSerializer.Serialize((TextWriter)stringWriter1, (object)guiaDespacho);
                svcCBBMuestras.log.Error((object)("Error al ejecutar el procedimiento dbo.spPutGuia\n\r " + ex.Message + stringWriter1.ToString()));
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
            svcCBBMuestras.log.Info((object)"putDatosGuiaAres(out)");
            return 0;
        }

        public svcResultCode updateDatosMuestra(Muestra muestra)
        {
            //
            //  Código de validación antes de actualizar la muestra y sus probetas
            //  la regla es que no se puede actualizar nada de una muestra si la fecha de la muestra es superior a 90 días.
            //
            svcCBBMuestras.log.Info((object)" updateDatosMuestra(in) - Muestra Nro: " + muestra.numeroMuestra.ToString());
            if ((muestra.fechaMuestra.CompareTo(DateTime.Now) > 0) || ((DateTime.Now - muestra.fechaMuestra).TotalDays > 90))
            {
                svcCBBMuestras.log.Info((object)"La muestra número " + muestra.numeroMuestra.ToString() + " del laboratorio " + muestra.idLab.ToString() + " tiene más de 90 días y no se permite actualizar datos de ella.");
                return svcResultCode.FueraPlazo;
            }
            string appSetting1 = ConfigurationManager.AppSettings["minResistencia"];
            string appSetting2 = ConfigurationManager.AppSettings["maxResistencia"];
            string appSetting3 = ConfigurationManager.AppSettings["minDensidad"];
            string appSetting4 = ConfigurationManager.AppSettings["maxDensidad"];
            double num1 = Convert.ToDouble(appSetting2);
            double num2 = Convert.ToDouble(appSetting1);
            double num3 = Convert.ToDouble(appSetting4);
            double num4 = Convert.ToDouble(appSetting3);
            svcResultCode estadoCheck = this.checkMuestra(muestra);

            if (estadoCheck == svcResultCode.MuestraNoIncluyeProbetas)
            {
                this.insertMuestra(muestra);
                return svcResultCode.Ok;
            }
            if (estadoCheck == svcResultCode.Ok)
            {
                svcCBBMuestras.log.Debug((object)" Validar valores de resistencia y densidad en probetas (in)");

                foreach (Probeta probeta in muestra.probeta)
                {
                    double? nullable = probeta.resistencia;
                    double num5 = num1;
                    if ((nullable.GetValueOrDefault() > num5 ? (nullable.HasValue ? 1 : 0) : 0) != 0)
                    {
                        svcCBBMuestras.log.Debug((object)("Fuera del rango máximo " + appSetting2 + " para resistencia (out)"));
                        return svcResultCode.Maxresistencia;
                    }
                    nullable = probeta.resistencia;
                    double num6 = num2;
                    if ((nullable.GetValueOrDefault() < num6 ? (nullable.HasValue ? 1 : 0) : 0) != 0)
                    {
                        svcCBBMuestras.log.Debug((object)("Fuera del rango mínimo " + appSetting1 + " para resistencia (out)"));
                        return svcResultCode.Minresistencia;
                    }
                    nullable = probeta.densidad;
                    double num7 = num3;
                    if ((nullable.GetValueOrDefault() > num7 ? (nullable.HasValue ? 1 : 0) : 0) != 0)
                    {
                        svcCBBMuestras.log.Debug((object)("Fuera del rango mínimo " + appSetting4 + " para densidad (out)"));
                        return svcResultCode.Maxdensidad;
                    }
                    nullable = probeta.densidad;
                    double num8 = num4;
                    if ((nullable.GetValueOrDefault() < num8 ? (nullable.HasValue ? 1 : 0) : 0) != 0)
                    {
                        svcCBBMuestras.log.Debug((object)("Fuera del rango mínimo " + appSetting3 + " para densidad (out)"));
                        return svcResultCode.Mindensidad;
                    }
                }
                muestra.horaInicioDescrga = "00:00";
                if (muestra.linkToCertificado == null || muestra.linkToCertificado == "" ||
                    muestra.horaInicioDescrga == null || muestra.horaInicioDescrga == "" ||
                    muestra.tipoCompactacion == null || muestra.tipoCompactacion == "" ||
                    muestra.tipoProbeta == null || muestra.tipoProbeta == "" ||
                    muestra.asentamiento == null || muestra.asentamiento == "" ||
                    muestra.curadoEnObra == null || muestra.curadoEnObra == "" ||
                    muestra.aditivo == null || muestra.aditivo == "" ||
                    muestra.horaMuestra == null || muestra.horaMuestra == "")
                {
                    svcCBBMuestras.log.Info((object)"La muestra número " + muestra.numeroMuestra.ToString() + " del laboratorio " + muestra.idLab.ToString() + " Contiene valores en null o vacios.");
                    return svcResultCode.ValoresNullOVacio;
                }
                this.insertMuestra(muestra);
                try
                {
                    DateTime dateTime = DateTime.Now;
                    int num5 = 1;
                    int num6 = 0;
                    svcCBBMuestras.log.Debug((object)("Guardado de probetas Nº muestra " + muestra.numeroMuestra.ToString()));


                    SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ares_connection"].ConnectionString);
                    connection.Open();
                    foreach (Probeta probeta2 in muestra.probeta)
                    {
                        probeta2.fechaEnsayo = muestra.fechaMuestra.AddDays((double)probeta2.edadEnsayo);
                        if (probeta2.fechaEnsayo.Date != dateTime.Date)
                        {
                            num5 = 1;
                        }
                        else
                        {
                            ++num5;
                            svcCBBMuestras.log.Debug((object)"Número distinto para una probeta de una misma edad");
                        }
                        SqlCommand sqlCommand = new SqlCommand("dbo.spPutProbeta", connection);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        dateTime = probeta2.fechaEnsayo;
                        sqlCommand.Parameters.AddWithValue("@numeroProbeta", (object)probeta2.numeroProbeta);
                        sqlCommand.Parameters.AddWithValue("@Muestra", (object)muestra.numeroMuestra);
                        sqlCommand.Parameters.AddWithValue("@idlab", (object)muestra.idLab);
                        sqlCommand.Parameters.AddWithValue("@edadEnsayo", (object)probeta2.edadEnsayo);
                        sqlCommand.Parameters.AddWithValue("@fechaEnsayo", (object)probeta2.fechaEnsayo);
                        sqlCommand.Parameters.AddWithValue("@numDistinctProbeta", (object)num5);
                        sqlCommand.Parameters.AddWithValue("@resistencia", (object)probeta2.resistencia);
                        sqlCommand.Parameters.AddWithValue("@densidad", (object)probeta2.densidad);
                        svcCBBMuestras.log.Debug((object)("Ejecutando... dbo.spPutProbeta"));
                        sqlCommand.ExecuteNonQuery();
                        svcCBBMuestras.log.Debug((object)("Ejecutado dbo.spPutProbeta OK!"));

                        ++num6;
                        svcCBBMuestras.log.Debug((object)("Probeta Nº " + (object)num6));
                    }
                    svcCBBMuestras.log.Info((object)(" updateDatosMuestra (out) - IncluyeProbetas > Nº muestra " + muestra.numeroMuestra.ToString()));
                    connection.Close();
                    connection.Dispose();
                    return svcResultCode.Ok;
                }
                catch (Exception ex)
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(muestra.probeta.GetType());
                    StringWriter stringWriter1 = new StringWriter();
                    //StringWriter stringWriter2 = stringWriter1;
                    List<Probeta> probeta = muestra.probeta;
                    xmlSerializer.Serialize((TextWriter)stringWriter1, (object)probeta);
                    string str = stringWriter1.ToString();
                    svcCBBMuestras.log.Error((object)(" updateDatosMuestra(out) - Error al ejecutar el método  dbo.spPutProbeta \n\r " + ex.Message + " " + str));
                    return svcResultCode.Error;
                }
            }
            else
            {
                svcCBBMuestras.log.Info((object)" updateDatosMuestra(out) - checkMuestra() retorna valor <> OK");
                return svcResultCode.Error;
            }
        }

        public void insertMuestra(Muestra muestra)
        {
            svcCBBMuestras.log.Info((object)"insertMuestra(in)/n/rMuestra: idLab = " + muestra.idLab.ToString() + ", numeroMuestra = " + muestra.numeroMuestra.ToString() + ", numeroGuia = " + muestra.numeroGuia.ToString() + ",fechaGuia = " + muestra.fechaGuia.ToString());
            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ares_connection"].ConnectionString);
            SqlCommand sqlCommand = new SqlCommand("dbo.spPutMuestra", connection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            // sqlCommand.Parameters.AddWithValue("@horaInicioDescrga", (object)muestra.horaInicioDescrga);
            sqlCommand.Parameters.AddWithValue("@horaInicioDescrga", (object)muestra.horaMuestra);
            sqlCommand.Parameters.AddWithValue("@numeroMuestra", (object)muestra.numeroMuestra);
            sqlCommand.Parameters.AddWithValue("@tAmbiente", (object)muestra.tAmbiente);
            sqlCommand.Parameters.AddWithValue("@tHormigon", (object)muestra.tHormigon);
            sqlCommand.Parameters.AddWithValue("@tipoCompactacion", (object)muestra.tipoCompactacion);
            sqlCommand.Parameters.AddWithValue("@tipoProbeta", (object)muestra.tipoProbeta);
            sqlCommand.Parameters.AddWithValue("@asentamiento", (object)muestra.asentamiento.Replace(".", ","));
            sqlCommand.Parameters.AddWithValue("@aditivo", (object)muestra.aditivo);
            sqlCommand.Parameters.AddWithValue("@curadoEnObra", (object)muestra.curadoEnObra);
            sqlCommand.Parameters.AddWithValue("@colocadoEn", muestra.ColocadoEn == null ? Convert.DBNull : (object)muestra.ColocadoEn);
            sqlCommand.Parameters.AddWithValue("@taguaCiba", (object)(muestra.TaguaCiba == Decimal.Zero ? Decimal.Zero : muestra.TaguaCiba));
            sqlCommand.Parameters.AddWithValue("@numeroCiba", (object)(muestra.numeroCiba == 0 ? 0 : muestra.numeroCiba));
            sqlCommand.Parameters.AddWithValue("@muestreadoPor", muestra.muestreadoPor == null ? Convert.DBNull : (object)muestra.muestreadoPor);
            sqlCommand.Parameters.AddWithValue("@horaLlegada", muestra.horaLlegada == null ? Convert.DBNull : (object)muestra.horaLlegada);
            sqlCommand.Parameters.AddWithValue("@horaSalida", muestra.horaSalida == null ? Convert.DBNull : (object)muestra.horaSalida);
            sqlCommand.Parameters.AddWithValue("@mixero", (object)muestra.mixero);
            sqlCommand.Parameters.AddWithValue("@responsableObra", (object)muestra.responsableObra);
            sqlCommand.Parameters.AddWithValue("@muestraSeExtraeA", (object)muestra.muestraSeExtraeA);
            sqlCommand.Parameters.AddWithValue("@numeroCono", muestra.NumeroCono == null ? Convert.DBNull : (object)muestra.NumeroCono);
            sqlCommand.Parameters.AddWithValue("@NumeroTermometro", muestra.NumeroTermometro == null ? Convert.DBNull : (object)muestra.NumeroTermometro);
            sqlCommand.Parameters.AddWithValue("@numeroVibra", muestra.NumeroVibra == null ? Convert.DBNull : (object)muestra.NumeroVibra);
            sqlCommand.Parameters.AddWithValue("@NumeroSonda", muestra.NumeroSonda == null ? Convert.DBNull : (object)muestra.NumeroSonda);
            sqlCommand.Parameters.AddWithValue("@idLab", (object)muestra.idLab);
            sqlCommand.Parameters.AddWithValue("@numeroGuia", (object)muestra.numeroGuia);
            sqlCommand.Parameters.AddWithValue("@fechaMuestra", (object)muestra.fechaMuestra);
            sqlCommand.Parameters.AddWithValue("@horaMuestra", (object)muestra.horaMuestra);
            sqlCommand.Parameters.AddWithValue("@NumeroFlexometro", muestra.NumeroFlexometro == null ? Convert.DBNull : (object)muestra.NumeroFlexometro);
            sqlCommand.Parameters.AddWithValue("@observaciones", muestra.observaciones == null ? Convert.DBNull : (object)muestra.observaciones);
            sqlCommand.Parameters.AddWithValue("@fechaGuia", (object)muestra.fechaGuia.ToString("yyyy-MM-dd"));
            sqlCommand.Parameters.AddWithValue("@linkToCertificado", (object)muestra.linkToCertificado);
            sqlCommand.Parameters.AddWithValue("@solicitante", (object)(muestra.solicitante == null ? "" : muestra.solicitante.ToString().ToUpper()));
            sqlCommand.Parameters.AddWithValue("@cantidadMuestras", (object)(muestra.cantidadMuestras == null ? "" : muestra.cantidadMuestras.ToString()));
            try
            {
                svcCBBMuestras.log.Debug((object)"ejecutando... dbo.spPutMuestra");
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                svcCBBMuestras.log.Debug((object)"ejecutado dbo.spPutMuestra OK!");
            }
            catch (Exception ex)
            {
                XmlSerializer xmlSerializer = new XmlSerializer(muestra.GetType());
                StringWriter stringWriter1 = new StringWriter();
                Muestra muestra1 = muestra;
                xmlSerializer.Serialize((TextWriter)stringWriter1, (object)muestra1);
                svcCBBMuestras.log.Error((object)("Error al ejecutar el procedimiento dbo.spPutMuestra \n\r " + ex.Message + stringWriter1.ToString()));
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
            svcCBBMuestras.log.Info((object)"insertMuestra_v2(out)");
        }

        private svcResultCode checkMuestra(Muestra muestra)
        {
            svcCBBMuestras.log.Info((object)"checkMuestra(in) - Muestra Nro: " + muestra.numeroMuestra.ToString());
            svcResultCode svcResultCode = svcResultCode.Ok;
            GuiaDespachoResult datosGuia = this.getDatosGuia(string.Format("{0:dd/MM/yyyy}", (object)muestra.fechaGuia).Replace('-', '/'), muestra.numeroGuia.ToString());
            if (datosGuia.resultCode != svcResultCode.Ok)
                return datosGuia.resultCode;
            if (muestra.probeta.Count == 0)
            {
                this.putDatosGuiaAres(datosGuia.datosGuia);
                return svcResultCode.MuestraNoIncluyeProbetas;
            }
            this.putDatosGuiaAres(datosGuia.datosGuia);
            svcCBBMuestras.log.Info((object)"checkMuestra(out)");
            return svcResultCode;
        }



    }

}