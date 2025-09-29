using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CBB_ARES.Models.ViewModels
{
    public class ExcelResultadosViewModel
    {
        public int numberOfRows { get; set; }
        public List<Change> listChanges { get; set; }
        public List<AddValue> listNewValues { get; set; }
        public List<Error> listErrors { get; set; }
        
        public class Change
        {
            public int numMuestra;

            public double? oldValue;

            public double newValue;

            public int edadProbeta;

            public int numProbeta;

            public string type;
        }

        public class AddValue
        {
            public int numMuestra;

            public double newValue;

            public int edadProbeta;

            public int numProbeta;

            public string type;
        }

        public class Error
        {
            public int? numMuestra;

            public int linea;

            public int? column;

            public bool muestraInList;

            public string mensaje;
        }
    }
}