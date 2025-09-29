using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using cbb_ares.DistribQuerys;
using CBB_ARES.Models;
using PoblarDB;
using System.Data.Entity;
using System.Globalization;
using System.Xml.Serialization;
using System.IO;
using System.Threading;
//using cbb_ares.Models;

namespace CBB_ARES
{
    public class PoblarDatos
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        _Contexto db = new _Contexto();
        CultureInfo cultura = CultureInfo.GetCultureInfo("es-ES");
        public void procesar(string fec1, string fec2, string codigoLabs)
        {
            CultureInfo culture = new CultureInfo("es-ES");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            SqlConnection conCmd = new SqlConnection(lib.Default.cmdSeries);
            string queryLab = "";
            if (codigoLabs != "0")
            {
                queryLab = " and l.cod_laboratorio in (" + @codigoLabs + ")";
            }
            SqlCommand cmdGuia = new SqlCommand("select distinct guia = ltrim(rtrim(tick.tkt_code)),"
            + "fecha = convert(varchar, tick.tkt_date, 103),"
            + "nv = ltrim(rtrim(proj.proj_code)),"
            + "cod_cliente = ltrim(rtrim(cust.cust_code)),"
            + "rut_clte = ltrim(rtrim(cust.tax_id_code)),"
            + "nom_clte = ltrim(rtrim(cust.name)),"
            + "obra = ltrim(rtrim(proj.proj_name)),"
            + "cod_producto = ltrim(rtrim(ordl.prod_code)),"
            + "nom_prod = ordl.prod_descr,"
            + "cant = ltrim(rtrim(tktl.delv_qty)),"
            + "nombre_planta = '(' + ltrim(rtrim(p.plant_code)) + ') ' + ltrim(rtrim(p.name)),"
            + "cod_anula_guia = ltrim(rtrim(tick.remove_rsn_code)),"
            + "MT3_BOMBEO = null,"
            + "case when tick.begin_unld_time_print is not null then convert(char(5), tick.begin_unld_time_print, 108) else '00:00' end hr_programada,"
            + "convert(char(5), tick.to_job_time, 108) hr_salida_planta,"
            + "convert(char(5), tick.on_job_time, 108) hr_llegada_obra,"
            + "convert(char(5), tick.begin_unld_time, 108) hr_inicio_descarga,"
            + "convert(char(5), tick.to_plant_time, 108) hr_salida_obra,"
            + "convert(char(5), tick.at_plant_time, 108) hr_ingreso_planta,"
            + "convert(char(10), tick.to_job_time, 103) fec_salida_planta,"
            + "convert(char(10), tick.on_job_time, 103) fec_llegada_obra,"
            + "convert(char(10), tick.begin_unld_time, 103) fec_inicio_descarga,"
            + "convert(char(10), tick.to_plant_time, 103) fec_salida_obra,"
            + "convert(char(10), tick.at_plant_time, 103) fec_ingreso_planta,"
            + "centro = tick.ship_plant_loc_code,"
            + "cod_obra = proj.cust_job_num,"
            + "direccion_obra = substring(convert(varchar, proj.delv_addr), 1, 40),"
            + "camion = tick.truck_code,"
            + "estado = case when tick.remove_rsn_code is not null then 'ANULADA' else 'EMITIDA' end,"
            + "hr_carga = convert(char(5), load_time, 108),"
            + "chofer = (select distinct empl.name from empl(NOLOCK) where empl.empl_code = tick.driv_empl_code),"
            + "GPS = (select distinct truc.gps_flag from truc(NOLOCK) where truc.truck_code = tick.truck_code),"
            + "pedido = ordr.order_code,"
            + "fecha_pedido = convert(varchar(10), ordr.order_date, 103),"
            + "fecha_carga = convert(varchar(10), tick.load_time, 103),"
            + "e.numero_muestra,"
            + "temperatura_ambiente,"
            + "temperatura_hormigon,"
            + "compactacion,"
            + "tipo_probeta,"
            + "cono_llegada_obra,"
            + "aditivo,"
            + "curado_en_obra,"
            + "laboratorista,"
            + "hora_retiro_muestras,"
            + "observaciones,"
            + "e.fecha_muestreo,"
            + "hora_muestreo,"
            + "l.cod_laboratorio,"
            + "l.descr_laboratorio,"
            + "e.link"
            + " from tick , tktl , cust , proj , ordl , ordr , plnt p, e_informe_ensayo e left join laboratorio l on l.cod_laboratorio = e.cod_laboratorio"
            + " where tick.order_date = tktl.order_date"
            + " and e.fecha_muestreo >= '" + @fec1 + "'"
            + " and e.fecha_muestreo <= '" + @fec2 + "'"
            + " and tick.order_code = tktl.order_code"
            + " and tick.tkt_code = tktl.tkt_code"
            + " and tick.remove_rsn_code is null"
            + " and tktl.order_date = ordl.order_date"
            + " and tktl.order_code = ordl.order_code"
            + " and tktl.order_intrnl_line_num = ordl.order_intrnl_line_num"
            + " and proj.cust_code = cust.cust_code"
            + " and ordl.order_date = ordr.order_date"
            + " and ordl.order_code = ordr.order_code"
            + " and ordr.cust_code = proj.cust_code"
            + " and ordr.proj_code = proj.proj_code"
            + " and ltrim(rtrim(tick.ship_plant_code)) = ltrim(rtrim(p.plant_code))"
            + " and e.numero_guia = tick.tkt_code"
            + queryLab
            + " order by e.fecha_muestreo asc", conCmd);
            cmdGuia.CommandTimeout = 900;
            cmdGuia.CommandType = System.Data.CommandType.Text;
            conCmd.Open();
            SqlDataReader res = null;
            res = cmdGuia.ExecuteReader();
            int contador = 0;
            while (res.Read())
            {
                contador++;
                System.Console.WriteLine(string.Format("********   Muestra:{0},  Guia: {1},  Count:  {2},   ********", res["numero_muestra"].ToString(), res["guia"].ToString(), contador));
                procesarmuestra(res);
            }
        }

        private int procesarmuestra(SqlDataReader r)
        {
            int nGuia, idM;
            DateTime fecha = new DateTime();
            nGuia = 0; idM = 0;
            GuiaDespacho guia = new GuiaDespacho();
            string strNroGuia = "";
            string strNroMuestra = "";
            try
            {
                string abc = r["fecha_muestreo"].ToString().Substring(0,10);
                fecha = DateTime.Parse(abc, cultura);
                strNroGuia = (string)r["guia"];
                strNroMuestra = ((string)r["numero_muestra"]);
                nGuia = int.Parse((string)r["guia"].IsNull("0"));
                GuiaDespacho fg = new GuiaDespacho();

                string abcd = r["cod_obra"].IsNull("").ToString();
                int codigo = 0;
            try
            {
                codigo = int.Parse(r["cod_obra"].IsNull("").ToString());
                
            }
            catch
            {
                return -1;
            }
            fg.obra = db.Obra.SingleOrDefault(x => x.codObra == codigo);
            if (fg.obra == null)
            {
                Obra obra = new Obra();
                obra.codObra = codigo;
                obra.direccionObra = (string)r["direccion_obra"].IsNull("");
                obra.rutCliente = (string)r["rut_clte"].IsNull("");
                obra.nombreObra = (string)r["obra"].IsNull("");
                obra.nombreCliente = (string)r["nom_clte"].IsNull("");
                obra.codCliente = (string)r["cod_cliente"].IsNull("");
                fg.obra = obra;
            }
            fg.Centro = (string)r["centro"].IsNull("");
            fg.codigoHormigon = (string)r["cod_producto"].IsNull("");
            fg.hr_salida_planta = (string)r["hr_salida_planta"].IsNull("");
            fg.chofer = (string)r["chofer"].IsNull("");
            fg.nv = (string)r["nv"].IsNull("");
            fg.nombreProducto = (string)r["nom_prod"].IsNull("");
            getHormigon(fg.nombreProducto, fg.codigoHormigon);
            try
            {
                fg.idObra = fg.obra.idObra;
                fg.numeroGuia = Int32.Parse((string)r["guia"].IsNull(""));
                string fechaPrueba = DateTime.Parse((string)r["fecha"].IsNull(""), cultura).ToString("dd/MM/yyyy");
                fg.fecha = DateTime.Parse(fechaPrueba, cultura);
                fg.cantidad = decimal.Parse(r["cant"].IsNull("").ToString().Replace(".", ","), cultura);
                fg.numeroCamion = Int32.Parse((string)r["camion"].IsNull(""));
                fg = getIdGuia(fg);
            }
            catch
            {
                Console.WriteLine("********   Error En Guia de Despacho n° " + guia.numeroGuia + "   ********");
            }
            string NroMuestraAux = "";
            if (Int32.TryParse(strNroMuestra, out idM))
            {
                idM = int.Parse(strNroMuestra);
            }
            else
            {
                NroMuestraAux = strNroMuestra;
                strNroMuestra = strNroMuestra.Replace("*", "");
                strNroMuestra = strNroMuestra.Replace("-", "");
                strNroMuestra = strNroMuestra.Replace(".", "");
                strNroMuestra = strNroMuestra.Replace("H", "");
                strNroMuestra = strNroMuestra.Replace("h", "");
                strNroMuestra = strNroMuestra.Replace(",", "");
                strNroMuestra = "900" + strNroMuestra;
                idM = int.Parse(strNroMuestra);
                strNroMuestra = NroMuestraAux;
            }
            Muestra oMuestra = db.Muestra.SingleOrDefault(x => x.numeroMuestra == idM && x.idGuia == fg.idGuia && x.fechaMuestra == fecha);
            if (oMuestra == null)
            {
                oMuestra = new Muestra();
                switch (r["tipo_probeta"] == null ? "0" : r["tipo_probeta"].ToString())
                {
                    case "1":
                        oMuestra.tipoProbeta = "Cubo 15";
                        break;
                    case "2":
                        oMuestra.tipoProbeta = "Cubo 20";
                        break;
                    case "3":
                        oMuestra.tipoProbeta = "Vigueta";
                        break;
                    case "4":
                        oMuestra.tipoProbeta = "Cilindro";
                        break;
                    case "5":
                        oMuestra.tipoProbeta = "Rilem";
                        break;
                    case "6":
                        oMuestra.tipoProbeta = "Testigo";
                        break;
                    case "8":
                        oMuestra.tipoProbeta = "Viga";
                        break;
                    case "15":
                        oMuestra.tipoProbeta = "Otro";
                        break;
                }
                oMuestra.guia = fg;//no se encuentra
                oMuestra.horaInicioDescrga = ""; //no se encuentra
                oMuestra.tipoCompactacion = (string)r["compactacion"].IsNull("");

                oMuestra.asentamiento = r["cono_llegada_obra"].IsNull("").ToString();
                oMuestra.aditivo = r["aditivo"].IsNull("").ToString();
                oMuestra.curadoEnObra = r["curado_en_obra"].ToString() == "" ? "0" : r["curado_en_obra"].ToString();
                oMuestra.ColocadoEn = "";
                oMuestra.TaguaCiba = 0;
                oMuestra.numeroCiba = 0;
                oMuestra.muestreadoPor = (string)r["laboratorista"].IsNull("");
                oMuestra.horaLlegada = "";
                oMuestra.horaSalida = r["hora_retiro_muestras"].ToString() == "" ? "00:00" : r["hora_retiro_muestras"].ToString().Substring(11, 5);
                oMuestra.horaSalida = oMuestra.horaSalida.Substring(4, 1) == ":" ? oMuestra.horaSalida.Substring(0, 4) : oMuestra.horaSalida;
                oMuestra.mixero = false;
                oMuestra.responsableObra = false;
                oMuestra.muestraSeExtraeA = 0;
                oMuestra.NumeroCono = "";
                oMuestra.NumeroTermometro = "";
                oMuestra.NumeroFlexometro = "";
                oMuestra.NumeroVibra = "";
                oMuestra.NumeroSonda = "";
                oMuestra.observaciones = (string)r["observaciones"].IsNull("");
                string cod_laboratorio = r["cod_laboratorio"].ToString();
                string razonSocial = r["descr_laboratorio"].ToString();
                oMuestra.laboratorio = getIdLab(cod_laboratorio, razonSocial);
                oMuestra.horaMuestra = r["hora_muestreo"].ToString() == "" ? "00:00" : r["hora_muestreo"].ToString().Substring(11, 5);
                oMuestra.horaMuestra = oMuestra.horaMuestra.Substring(4, 1) == ":" ? oMuestra.horaMuestra.Substring(0, 4) : oMuestra.horaMuestra;
                oMuestra.nivelConfianza = 0;
                oMuestra.observacionConfirmacion = "";
                oMuestra.numeroCertificado = "";
                oMuestra.linkToCertificado = r["link"].ToString();
                oMuestra.uploadCertif = false;
                try
                {

                    oMuestra.numeroMuestra = idM;
                    oMuestra.tAmbiente = decimal.Parse((r["temperatura_ambiente"].ToString() == "" ? 0 : r["temperatura_ambiente"].IsNull("0")).ToString().Replace(".", ","), cultura);
                    oMuestra.tHormigon = decimal.Parse((r["temperatura_hormigon"].ToString() == "" ? 0 : r["temperatura_hormigon"].IsNull("0")).ToString().Replace(".", ","), cultura);

                    oMuestra.fechaMuestra = DateTime.Parse(r["fecha_muestreo"].ToString().IsNull("01/01/1800"), cultura);

                    oMuestra.probeta = getProbetasMuestra(strNroMuestra, strNroGuia);

                    db.Muestra.Add(oMuestra);
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    try
                    {
                        XmlSerializer x = new XmlSerializer(oMuestra.GetType());

                        string xmlresult = "";
                        StringWriter asd = new StringWriter();
                        x.Serialize(asd, oMuestra);
                        xmlresult = asd.ToString();
                        log.Error(string.Format("Error en ingresar muestra Muestra: {0}, Fecha Muestra {1},  Objeto Muestra: {2}", oMuestra.numeroMuestra, fecha, xmlresult));
                    }
                    catch
                    {
                        log.Error(string.Format("Error en ingresar muestra Muestra: {0}, Fecha Muestra {1}, Error Objeto Muestra", oMuestra.numeroMuestra, fecha));
                    }

                }
            }

            }
            catch (Exception err)
            {
                log.Info(string.Format("Error Muestra: {0}, Numero Guia: {1}, Fecha: {2}", strNroMuestra, (string)r["guia"].IsNull("0"), fecha.ToString("dd/MM/yyyy")));
                System.Console.WriteLine("Error Muestra: {0}, Numero Guia: {1}", strNroMuestra, (string)r["guia"].IsNull("0"));
                return -1;
            }

            return 0;
        }
        private List<Probeta> getProbetasMuestra(string nMuestra, string nGuia)
        {
            List<Probeta> lp = new List<Probeta>();
            SqlConnection conCmd = new SqlConnection(lib.Default.cmdSeries);
            SqlCommand cmd = new SqlCommand(string.Format("select * from d_informe_ensayo where numero_muestra = '{0}' and ltrim(rtrim(numero_guia)) = ltrim(rtrim('{1}'))",
                                        nMuestra, nGuia), conCmd); conCmd.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            Probeta p = null;
            while (rdr.Read())
            {
                p = new Probeta();
                p.densidad = Convert.ToDouble(rdr[10].IsNull(0));
                p.numeroProbeta = rdr.GetInt32(2).IsNull(0);
                p.resistencia = Convert.ToDouble( rdr[9].IsNull(0));
                p.edadEnsayo = Convert.ToInt32(rdr[5].IsNull(0));
                p.fechaEnsayo = DateTime.Parse(rdr[3].ToString(), cultura);
                p.numDistinctProbeta = 1;
                if (p.edadEnsayo == 29)
                {
                    p.edadEnsayo = 28;
                    p.numDistinctProbeta = 2;
                }
                lp.Add(p);
            }
            conCmd.Close();
            return lp;
        }

        private GuiaDespacho getIdGuia(GuiaDespacho guia)
        {
            
            GuiaDespacho fg = db.GuiaDespacho.SingleOrDefault(x => x.numeroGuia == guia.numeroGuia && x.fecha == guia.fecha);
            if (fg == null)
            {
                fg = guia;
                db.GuiaDespacho.Add(fg);
                db.SaveChanges();
            }
            getHormigon(guia.nombreProducto, guia.codigoHormigon);
            return fg;           
        }

        private Laboratorio getIdLab(string cod_laboratorio, string razonSocial)
        {
            int codigoInt = int.Parse(string.IsNullOrEmpty(cod_laboratorio) ? "900" : cod_laboratorio);
            Laboratorio lab = new Laboratorio();//db.Laboratorio.SingleOrDefault(x => x.cod_laboratorio == codigoInt);
            if (lab == null)
            {
                if (codigoInt != 900)
                {
                    lab = new Laboratorio
                    {
                        //cod_laboratorio = int.Parse(cod_laboratorio),
                        razonSocial = razonSocial
                    };
                }
                else
                {
                    lab = new Laboratorio
                    {
                        //cod_laboratorio = codigoInt,
                        razonSocial = "Otros"
                    };
                }
                db.Laboratorio.Add(lab);
                db.SaveChanges();
            }
            return lab;
        }

        private void getHormigon(string nombre, string codigoHormigon)
        {
            Hormigon hormigon = db.Hormigon.SingleOrDefault(x => x.descr == nombre);
            if(hormigon == null)
            {
                hormigon = new Hormigon();
                string[] elementos = nombre.Split('-');
                hormigon.descr = nombre;
                hormigon.item_code = codigoHormigon;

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
                        hormigon.tipoColocacion = elementos[5].Substring(0,1);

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
                }
                db.Hormigon.Add(hormigon);
                db.SaveChanges();
            }
        }
        public void escribirLabs()
        {
            SqlConnection conCmd = new SqlConnection(lib.Default.cmdSeries);
            SqlCommand cmd = new SqlCommand("select * from laboratorio", conCmd);
            cmd.CommandTimeout = 900;
            cmd.CommandType = System.Data.CommandType.Text;
            //cmd.Parameters.AddWithValue("@fec1", fec1);
            //cmd.Parameters.AddWithValue("@fec2", fec2);
            conCmd.Open();
            SqlDataReader res = cmd.ExecuteReader();
            Console.SetCursorPosition(0, 3);
            Console.Write("Codigo Laboratorio");
            Console.SetCursorPosition(20, 3);
            Console.Write("Nombre Laboratorio");
            int contador = 4;
            while (res.Read())
            {
                Console.SetCursorPosition(0, contador);
                Console.Write(res[0].ToString());
                Console.SetCursorPosition(20, contador);
                Console.Write(res[1].ToString());
                contador++;
            }
        }
        public void reescribirProbetas()
        {
            List<Muestra> listaMuestras = db.Muestra.Where(z => z.idMuestra < 35348).OrderByDescending(z => z.idMuestra).ToList();
            var contadorMuestras = 1;
            foreach (var muestra in listaMuestras)
            {
                List<Probeta> listaProbetas = db.Probeta.Where(z => z.idMuestra == muestra.idMuestra).ToList();
                foreach (var probeta in listaProbetas)
                {
                    var contadorProbetasDistinct = listaProbetas.Where(z => z.numDistinctProbeta == probeta.numDistinctProbeta && z.edadEnsayo == probeta.edadEnsayo).ToList();
                    if (contadorProbetasDistinct.Count() > 1)
                    {
                        var contador = 1;
                        foreach(var probetaDistinct in contadorProbetasDistinct)
                        {
                            if(contador > 1)
                            {
                                probetaDistinct.numDistinctProbeta = contador;
                                db.SaveChanges();
                            }
                            contador++;
                        }
                    }
                }
                contadorMuestras++;
            }
        }
    }
}
