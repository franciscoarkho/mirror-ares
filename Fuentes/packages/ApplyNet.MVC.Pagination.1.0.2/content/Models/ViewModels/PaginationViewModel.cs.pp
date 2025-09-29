using System;
using System.Collections.Generic;

namespace $rootnamespace$.Models.ViewModels
{
    public class PaginaViewModel<T>
    {
        private PaginaCabeceraViewModel _Cabecera;
        public PaginaCabeceraViewModel Cabecera
        {
            get
            {
                if (_Cabecera == null) _Cabecera = new PaginaCabeceraViewModel();
                return _Cabecera;
            }
            set
            {
                _Cabecera = value;
            }
        }
        public List<T> Listado { get; set; }
    }
    public class PaginaCabeceraViewModel
    {
        public PaginaCabeceraViewModel()
        {
            etiquetaFiltroEstado = "Estado";
            funcionPaginadora = "ShowPagina";
        }
        public int pagina { get; set; }
        public int filas { get; set; }
        public string texto { get; set; }
        public string propiedadOrden { get; set; }
        public bool propiedadOrdenAscendente { get; set; }
        public string etiquetaCabecera { get; set; }
        public string etiquetaFiltroEstado { get; set; }
        public string funcionPaginadora { get; set; }
        public string urlPagina { get; set; }
        public string urlBuscador { get; set; }
        public string urlOrdenar { get; set; }
        public string etiquetaBotonCrearNuevo { get; set; }
        public string urlBotonCrearNuevo { get; set; }
        public string urlCambioEstado { get; set; }
        public DateTime fecha { get; set; }

        private int _filasPorPagina = 15;
        public int filasPorPagina
        {
            get
            {
                return _filasPorPagina;
            }
            set
            {
                _filasPorPagina = value;
            }
        }
        public int saltar
        {
            get
            {
                return (pagina - 1) * filasPorPagina;
            }
        }

        public int paginas
        {
            get
            {
                return filas / this.filasPorPagina + ((filas % this.filasPorPagina == 0) ? 0 : 1);
            }
        }
        public Dictionary<int, string> paginasMostradas
        {
            get
            {
                int ppp = 10;
                int pps = paginas;
                int ppa = 1;
                int ini = (ppa - 1) * ppp + 1;
                int fin = ini + ppp - 1;
                while (fin < pagina)
                {
                    ppa += 1;
                    ini = (ppa - 1) * ppp + 1;
                    fin = ini + ppp - 1;
                }
                if (fin > pps) fin = pps;
                var arrPags = new Dictionary<int, string>();
                if (ppp <= ini) arrPags.Add(ini - ppp, "...");
                for (int p = ini; p <= fin; p++) arrPags.Add(p, p.ToString());
                if (fin < pps) arrPags.Add(fin + 1, "...");
                return arrPags;
            }
        }
        public int estado { get; set; }

        private List<PaginaListItemViewModel> _Estados;
        public List<PaginaListItemViewModel> Estados
        {
            get
            {
                if (_Estados == null) _Estados = new List<PaginaListItemViewModel>();
                return _Estados;
            }
            set
            {
                _Estados = value;
            }
        }
        public string etiquetaBuscador { get; set; }
    }
    public class PaginaListItemViewModel
    {
        public int id { get; set; }
        public string nombre { get; set; }
    }
}