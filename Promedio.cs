using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace ControlNotas
{
    public class Promedio
    {
        public string alumno {  get; set; }
        public double _Materia1 { get; set; }
        public double _Materia2 { get; set; }
        public double _Materia3 { get; set; }    
        public double _Materia4 { get; set; }    
        
            
        public double ClaculaPromedio()
        {
            return (_Materia1 + _Materia2 + _Materia3 + _Materia4) / 4;
        }
        public double CalculaNotaBaja()
        {
            double[] ANotas = { _Materia1, _Materia2, _Materia3, _Materia4 };
            double menor = ANotas.Min();
            return menor;
        }
        public string Condicion()
        {
            double elpromedio = ClaculaPromedio();
            if (elpromedio > 6)
            {
                return ("Aprobado");
            }
            else
            {
                return ("No Aprobado");
            }
        }
    }
}
