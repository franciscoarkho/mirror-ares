using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using log4net;

namespace cbb_ares.DistribQuerys
{
    public class InformeResultados
    {
        public string fechaInicio { get; set; }
        public string fechaFin { get; set; }
        public string centro { get; set; }
        public string hormigon { get; set; }
        public string tipo_hormigon { get; set; }
        public string grado { get; set; }
        public string nivel_confianza { get; set; }
        public string tamano_maximo { get; set; }
        public string cono { get; set; }
        public string cemento { get; set; }
        public string colocacion { get; set; }
        public string guia { get; set; }
        public string cod_obra { get; set; }
        public string edad { get; set; }
        public string usuario { get; set; }
        public List<String> centro_usuario { get; set; }

        public System.Data.DataTable tablaInforme { get; set; }
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


        public InformeResultados()
        {
            tablaInforme = new DataTable();
            DataColumn dc = new DataColumn("Fecha"); tablaInforme.Columns.Add(dc);

            dc = new DataColumn("N° Muestra"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn(" "); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("N° Guía"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Centro"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Obra"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Cod"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Hormigón"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Cono de Control"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Tipo Probeta"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Teorico"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Real"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("R1"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("R3"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("R7"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("R28 1"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("R28 2"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("R7/R28"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("R56"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("R90"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Link"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Laboratorio"); tablaInforme.Columns.Add(dc);

            dc = new DataColumn("D1"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("D3"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("D7"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("D28_1"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("D28_2"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("D56"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("D90"); tablaInforme.Columns.Add(dc);

            dc = new DataColumn("Chofer"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("H.Carga"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("H.Sal.Pl."); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("H.Lleg.Ob."); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("H.In.Desc"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("H.Ext.Muest."); tablaInforme.Columns.Add(dc);

            dc = new DataColumn("H.Sal.Ob."); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("H.Lleg.Pl."); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Tipo Cemento"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Aditivo 1"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Cant. Adit. 1"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("UM Adit. 1"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Aditivo 2"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Cant. Adit. 2"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("UM Adit. 2"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Laboratorista"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("T° Hormigón"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("T° Ambiente"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Cod. Obra"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Estado"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Solicitante"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Cantidad Probetas"); tablaInforme.Columns.Add(dc);
            dc = new DataColumn("Filler"); tablaInforme.Columns.Add(dc);
        }

        public void ejecutarInformeOriginal()
        {
            try
            {


                SqlConnection conAres = new SqlConnection(lib.Default.ares);

                SqlConnection conCmd = new SqlConnection(lib.Default.cmdSeries);

                SqlCommand cmd = new SqlCommand("[dbo].[spGetInformeResultado]", conAres);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                DateTime Inicio = DateTime.Parse(fechaInicio);
                DateTime Fin = DateTime.Parse(fechaFin);


                cmd.Parameters.AddWithValue("@fec1", Inicio);
                cmd.Parameters.AddWithValue("@fec2", Fin);
                cmd.Parameters.AddWithValue("@centro", centro);
                cmd.Parameters.AddWithValue("@hormigon", hormigon);
                cmd.Parameters.AddWithValue("@tipo_hormigon", tipo_hormigon);
                cmd.Parameters.AddWithValue("@grado", grado);
                cmd.Parameters.AddWithValue("@nivel_confianza", nivel_confianza);
                cmd.Parameters.AddWithValue("@tamano_maximo", tamano_maximo);
                cmd.Parameters.AddWithValue("@cono", cono);
                cmd.Parameters.AddWithValue("@cemento", cemento);
                cmd.Parameters.AddWithValue("@colocacion", colocacion);
                cmd.Parameters.AddWithValue("@guia", guia);
                cmd.Parameters.AddWithValue("@cod_obra", cod_obra);
                cmd.Parameters.AddWithValue("@edad", edad);
                cmd.Parameters.AddWithValue("@usuario", usuario);


                conAres.Open(); conCmd.Open();

                SqlDataReader rdrSp = cmd.ExecuteReader();
                SqlDataReader rdrDataCBB = null;


                SqlCommand cmdDatosCS = new SqlCommand("spAresGetDatosResultados", conCmd);


                cmdDatosCS.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter nroG = new SqlParameter();

                nroG.ParameterName = "@nroGuia";
                nroG.Direction = ParameterDirection.Input;
                nroG.SqlDbType = SqlDbType.Char;

                cmdDatosCS.Parameters.Add(nroG);

                tablaInforme.Clear();

                while (rdrSp.Read())
                {
                    var test = rdrSp["Centro"];
                    if (true)//centro_usuario.Count == 0 || centro_usuario.Contains(rdrSp["Centro"]))
                    {

                        DataRow dr = tablaInforme.NewRow();

                        //  ***********************    LOCAL DATA   *********************** 

                        dr["Fecha"] = rdrSp["fechaMuestra"].IsNull("");
                        dr["N° Muestra"] = rdrSp["numeroMuestra"].IsNull("");
                        dr["N° Guía"] = rdrSp["numeroGuia"].IsNull("");
                        dr["Centro"] = rdrSp["Centro"].IsNull("");
                        dr["Obra"] = rdrSp["nombreObra"].IsNull("");
                        dr["Cod"] = rdrSp["codObra"].IsNull("");
                        dr["Hormigón"] = rdrSp["nombreProducto"].IsNull(""); ;
                        dr["Cono de Control"] = rdrSp["asentamiento"].IsNull("");
                        dr["Tipo Probeta"] = rdrSp["tipoProbeta"].IsNull("");
                        dr["Cod. Obra"] = rdrSp["codObra"].IsNull("");
                        dr["chofer"] = rdrSp["chofer"].IsNull("");
                        dr["Tipo Cemento"] = "";
                        dr["Link"] = rdrSp["linkToCertificado"].IsNull("");


                        //  ***********************    ARES ESPECIFICO DATA   ***********************


                        dr["T° Hormigón"] = string.Format("{0:0.#}", rdrSp["tHormigon"].IsNull(0));
                        dr["T° Ambiente"] = string.Format("{0:0.#}", rdrSp["tAmbiente"].IsNull(0));
                        dr["estado"] = Convert.ToBoolean(rdrSp["Estado"]) ? "Vigente" : "Anulada";
                        dr["Laboratorio"] = rdrSp["Laboratorio"].IsNull("");
                        dr["Laboratorista"] = rdrSp["muestreadoPor"].IsNull("");
                        dr["H.Ext.Muest."] = rdrSp["horaMuestra"].IsNull("");

                        dr["D1"] = string.Format("{0:0.#}", rdrSp["D1"].IsNull(0)); ;
                        dr["D3"] = string.Format("{0:0.#}", rdrSp["D3"].IsNull(0)); ;
                        dr["D7"] = string.Format("{0:0.#}", rdrSp["D7"].IsNull(0));
                        dr["D28_1"] = string.Format("{0:0.#}", rdrSp["D28_1"].IsNull(0)); ;
                        dr["D28_2"] = string.Format("{0:0.#}", rdrSp["D28_2"].IsNull(0)); ;
                        dr["D56"] = string.Format("{0:0.#}", rdrSp["D56"].IsNull(0)); ;
                        dr["D90"] = string.Format("{0:0.#}", rdrSp["D90"].IsNull(0)); ;

                        dr["R1"] = string.Format("{0:0.#}", rdrSp["R1"].IsNull(0));
                        dr["R3"] = string.Format("{0:0.#}", rdrSp["R3"].IsNull(0));
                        dr["R7"] = string.Format("{0:0.#}", rdrSp["R7"].IsNull(0));
                        dr["R28 1"] = string.Format("{0:0.#}", rdrSp["R28_1"].IsNull(0));
                        dr["R28 2"] = string.Format("{0:0.#}", rdrSp["R28_2"].IsNull(0));
                        dr["R7/R28"] = 0;
                        dr["R56"] = string.Format("{0:0.#}", rdrSp["R56"].IsNull(0));
                        dr["R90"] = string.Format("{0:0.#}", rdrSp["R90"].IsNull(0)); ;

                        //  ***********************    CBB  DATA   ***********************

                        nroG.Value = rdrSp["numeroGuia"].IsNull("");
                        rdrDataCBB = cmdDatosCS.ExecuteReader();

                        if (rdrDataCBB.Read())
                        {
                            dr["H.Carga"] = rdrDataCBB["hora_carga"].IsNull("");
                            dr["H.Sal.Pl."] = rdrDataCBB["hora_salida_planta"].IsNull("");
                            dr["H.Lleg.Ob."] = rdrDataCBB["hora_llegada_obra"].IsNull("");
                            dr["H.In.Desc"] = rdrDataCBB["hora_inicio_descarga"].IsNull("");

                            dr["Teorico"] = rdrDataCBB["cantidad_teorica"].IsNull(0);
                            dr["Real"] = rdrDataCBB["cantidad_real"].IsNull(0);
                            dr["Aditivo 1"] = rdrDataCBB["aditivo_1"].IsNull(0);
                            dr["UM Adit. 1"] = rdrDataCBB["um_adit1"].IsNull("");
                            dr["Cant. Adit. 1"] = rdrDataCBB["cantidad_aditivo_1"].IsNull(0);

                            dr["Aditivo 2"] = rdrDataCBB["aditivo_2"].IsNull(0);
                            dr["UM Adit. 2"] = rdrDataCBB["um_adit2"].IsNull("");
                            dr["Cant. Adit. 2"] = rdrDataCBB["cantidad_aditivo_2"].IsNull(0);

                        }
                        else
                        {
                            dr["H.Carga"] = "";
                            dr["H.Sal.Pl."] = "";
                            dr["H.Lleg.Ob."] = "";
                            dr["H.In.Desc"] = "";

                            dr["Teorico"] = "";
                            dr["Real"] = "";
                            dr["Aditivo 1"] = "";
                            dr["UM Adit. 1"] = "";
                            dr["Cant. Adit. 1"] = "";

                            dr["Aditivo 2"] = "";
                            dr["UM Adit. 2"] = "";
                            dr["Cant. Adit. 2"] = "";
                        }

                        dr["Solicitante"] = rdrDataCBB["solicitante"].IsNull(0);
                        dr["Cantidad Probetas"] = rdrDataCBB["cantidadMuestras"].IsNull(0);
                        
                        rdrDataCBB.Close();
                        tablaInforme.Rows.Add(dr);
                    }
                }

            }
            catch (Exception ex)
            {
                log.Debug(ex.Message.ToString());
                tablaInforme.Clear();
            }
        }

        public void ejecutarInforme()
        {
            DataTable dtGuias = new DataTable();
            dtGuias.Columns.Add("numeroGuia");
            dtGuias.Columns.Add("fechaGuia", typeof(DateTime));
            try
            {
                SqlConnection conAres = new SqlConnection(lib.Default.ares);
                SqlConnection conCmd = new SqlConnection(lib.Default.cmdSeries);
                SqlCommand cmd = new SqlCommand("[dbo].[spGetInformeResultado]", conAres);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                DateTime Inicio = DateTime.Parse(fechaInicio);
                DateTime Fin = DateTime.Parse(fechaFin);
                cmd.Parameters.AddWithValue("@fec1", Inicio);
                cmd.Parameters.AddWithValue("@fec2", Fin);
                cmd.Parameters.AddWithValue("@centro", centro);
                cmd.Parameters.AddWithValue("@hormigon", hormigon);
                cmd.Parameters.AddWithValue("@tipo_hormigon", tipo_hormigon);
                cmd.Parameters.AddWithValue("@grado", grado);
                cmd.Parameters.AddWithValue("@nivel_confianza", nivel_confianza);
                cmd.Parameters.AddWithValue("@tamano_maximo", tamano_maximo);
                cmd.Parameters.AddWithValue("@cono", cono);
                cmd.Parameters.AddWithValue("@cemento", cemento);
                cmd.Parameters.AddWithValue("@colocacion", colocacion);
                cmd.Parameters.AddWithValue("@guia", guia);
                cmd.Parameters.AddWithValue("@cod_obra", cod_obra);
                cmd.Parameters.AddWithValue("@edad", edad);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.CommandTimeout = 60;

                conAres.Open(); conCmd.Open();

                SqlDataReader rdrSp = cmd.ExecuteReader();
                SqlDataReader rdrDataCBB = null;

                tablaInforme.Clear();

                while (rdrSp.Read())
                {
                    var test = rdrSp["Centro"];
                    if (centro_usuario.Count == 0 || centro_usuario.Contains(rdrSp["Centro"]))
                    {

                        DataRow dr = tablaInforme.NewRow();

                        //  ***********************    LOCAL DATA   *********************** 

                        dr["Fecha"] = rdrSp["fechaMuestra"].IsNull("");
                        dr["N° Muestra"] = rdrSp["numeroMuestra"].IsNull("");
                        dr["N° Guía"] = rdrSp["numeroGuia"].IsNull("");
                        dr["Centro"] = rdrSp["Centro"].IsNull("");
                        dr["Obra"] = rdrSp["nombreObra"].IsNull("");
                        dr["Cod"] = rdrSp["codigoHormigon"].IsNull("");
                        dr["Hormigón"] = rdrSp["nombreProducto"].IsNull(""); ;
                        dr["Cono de Control"] = rdrSp["asentamiento"].IsNull("");
                        dr["Tipo Probeta"] = rdrSp["tipoProbeta"].IsNull("");
                        dr["Cod. Obra"] = rdrSp["codObra"].IsNull("");
                        dr["chofer"] = rdrSp["chofer"].IsNull("");
                        dr["Tipo Cemento"] = "";
                        dr["Link"] = rdrSp["linkToCertificado"].IsNull("");


                        //  ***********************    ARES ESPECIFICO DATA   ***********************


                        dr["T° Hormigón"] = rdrSp["tHormigon"].IsNull("").ToString() == "0" ? "" : string.Format("{0:0.#}", rdrSp["tHormigon"]);
                        dr["T° Ambiente"] = rdrSp["tAmbiente"].IsNull("").ToString() == "0" ? "" : string.Format("{0:0.#}", rdrSp["tAmbiente"]);
                        dr["estado"] = Convert.ToBoolean(rdrSp["Estado"]) ? "Vigente" : "Anulada";
                        dr["Laboratorio"] = rdrSp["Laboratorio"].IsNull("");
                        dr["Laboratorista"] = rdrSp["muestreadoPor"].IsNull("");
                        dr["H.Ext.Muest."] = rdrSp["horaMuestra"].IsNull("");

                        dr["D1"] = string.Format("{0:0.#}", rdrSp["D1"].IsNull("")); ;
                        dr["D3"] = string.Format("{0:0.#}", rdrSp["D3"].IsNull("")); ;
                        dr["D7"] = string.Format("{0:0.#}", rdrSp["D7"].IsNull(""));
                        dr["D28_1"] = string.Format("{0:0.#}", rdrSp["D28_1"].IsNull("")); ;
                        dr["D28_2"] = string.Format("{0:0.#}", rdrSp["D28_2"].IsNull("")); ;
                        dr["D56"] = string.Format("{0:0.#}", rdrSp["D56"].IsNull("")); ;
                        dr["D90"] = string.Format("{0:0.#}", rdrSp["D90"].IsNull("")); ;

                        dr["R1"] = string.Format("{0:0.#}", rdrSp["R1"].IsNull(""));
                        dr["R3"] = string.Format("{0:0.#}", rdrSp["R3"].IsNull(""));
                        dr["R7"] = string.Format("{0:0.#}", rdrSp["R7"].IsNull(""));
                        dr["R28 1"] = string.Format("{0:0.#}", rdrSp["R28_1"].IsNull(""));
                        dr["R28 2"] = string.Format("{0:0.#}", rdrSp["R28_2"].IsNull(""));
                        dr["R7/R28"] = "";
                        decimal r28Prom = 0;
                        if (dr["R28 1"].ToString() == "" || dr["R28 2"].ToString() == "")
                        {
                            r28Prom = decimal.Round(decimal.Parse(dr["R28 1"].ToString() == "" ? "0" : dr["R28 1"].ToString()) + decimal.Parse(dr["R28 2"].ToString() == "" ? "0" : dr["R28 2"].ToString()) , 2, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            r28Prom = decimal.Round((decimal.Parse(dr["R28 1"].ToString()) + decimal.Parse(dr["R28 2"].ToString())) / 2, 2, MidpointRounding.AwayFromZero);
                        }
                        if (r28Prom != 0 && dr["R7"].ToString() != "")
                        {
                            dr["R7/R28"] = decimal.Round(decimal.Parse(dr["R7"].ToString()) / r28Prom, 2, MidpointRounding.AwayFromZero);
                        }
                        dr["R56"] = string.Format("{0:0.#}", rdrSp["R56"].IsNull(""));
                        dr["R90"] = string.Format("{0:0.#}", rdrSp["R90"].IsNull("")); 

                        //  ***********************    CBB  DATA   Se completa en cilco siguiente***********************
                        dr["H.Carga"] = "";
                        dr["H.Sal.Pl."] = "";
                        dr["H.Lleg.Ob."] = "";
                        dr["H.In.Desc"] = "";

                        dr["Teorico"] = "";
                        dr["Real"] = "";
                        dr["Aditivo 1"] = "";
                        dr["UM Adit. 1"] = "";
                        dr["Cant. Adit. 1"] = "";

                        dr["Aditivo 2"] = "";
                        dr["UM Adit. 2"] = "";
                        dr["Cant. Adit. 2"] = "";

                        dr["Solicitante"] =  rdrSp["solicitante"].IsNull("");
                        dr["Cantidad Probetas"] =rdrSp["cantidadMuestras"].IsNull("");
                        tablaInforme.Rows.Add(dr);

                        // ************  Agregar numero de guia tabla que sera usada como parametro ********  //

                        dtGuias.Rows.Add(rdrSp["numeroGuia"].IsNull(""), (DateTime)rdrSp["fecha"].IsNull(""));
                    }

                }
                /************************************************************************************************************/
                //                    var sqlCommandGetDatosResults = lib.Default.spAresGetDatosResultados;

                //foreach (DataRow g in dtGuias.Rows)
                //{
                //    System.Console.WriteLine(g["numeroGuia"]);
                //}

                SqlCommand cmdDatosCS = new SqlCommand("spAresGetDatosResultados", conCmd);
                cmdDatosCS.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter tNroGuias = cmdDatosCS.Parameters.AddWithValue("@datos", dtGuias);
                tNroGuias.SqlDbType = SqlDbType.Structured;
                tNroGuias.TypeName = "[dbo].[ARES_datosGuiaType]";
                rdrDataCBB = cmdDatosCS.ExecuteReader();

                while (rdrDataCBB.Read())
                {
                    //var a = rdrDataCBB[0];
                    //System.Console.WriteLine(string.Format("{0}", a));
                    // ********** Buscar a en datatable tablaInforme  ***** //
                    string findstr = "";
                    findstr = string.Format("[{0}] Like '%{1}%'", tablaInforme.Columns[3].ColumnName, rdrDataCBB["tkt_code"].ToString().Trim());
                    DataRow[] filas = tablaInforme.Select(findstr);
                    foreach (DataRow dr in filas)
                    {
                        dr["H.Carga"] = rdrDataCBB["hora_carga"].IsNull("");
                        dr["H.Sal.Pl."] = rdrDataCBB["hora_salida_planta"].IsNull("");
                        dr["H.Lleg.Ob."] = rdrDataCBB["hora_llegada_obra"].IsNull("");
                        dr["H.In.Desc"] = rdrDataCBB["hora_inicio_descarga"].IsNull("");
                        dr["H.Sal.Ob."] = rdrDataCBB["hora_salida_obra"].IsNull("");
                        dr["H.Lleg.Pl."] = rdrDataCBB["hora_llegada_planta"].IsNull("");
                        dr["Tipo Cemento"] = rdrDataCBB["tipo_cemento"].IsNull("");

                        dr["Teorico"] = decimal.Round(decimal.Parse(rdrDataCBB["cantidad_teorica"].IsNull(0).ToString()), 1, MidpointRounding.AwayFromZero);
                        dr["Real"] = decimal.Round(decimal.Parse(rdrDataCBB["cantidad_real"].IsNull(0).ToString()), 1, MidpointRounding.AwayFromZero);
                        dr["Aditivo 1"] = rdrDataCBB["aditivo_1"].IsNull("");
                        dr["UM Adit. 1"] = rdrDataCBB["um_adit1"].IsNull("");
                        dr["Cant. Adit. 1"] = rdrDataCBB["cantidad_aditivo_1"].IsNull(null) == null ? "" : Convert.ToString(decimal.Round(decimal.Parse(rdrDataCBB["cantidad_aditivo_1"].IsNull(0).ToString().Replace(".",",")), 2, MidpointRounding.AwayFromZero));

                        dr["Aditivo 2"] = rdrDataCBB["aditivo_2"].IsNull("");
                        dr["UM Adit. 2"] = rdrDataCBB["um_adit2"].IsNull("");
                        dr["Filler"] = rdrDataCBB["filler_real"].IsNull("");

                    }
                }

                rdrDataCBB.Close();

                /****************************************************************************************************/

            }
            catch (Exception ex)
            {
                tablaInforme.Clear();
                throw ex;
            }
        }
    }

}
