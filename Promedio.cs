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
        public double Materia1 { get; set; }
        public double Materia2 { get; set; }
        public double Materia3 { get; set; }    
        public double Materia4 { get; set; }    
        
            
        public double ClaculaPromedio()
        {
            return (Materia1 + Materia2 + Materia3 + Materia4) / 4;
        }
        public double CalculaNotaBaja()
        {
            double[] ANotas = { Materia1, Materia2, Materia3, Materia4 };
            double menor = ANotas.Min();
            return menor;
        }
        public string Condicion()
        {
            double elpromedio = ClaculaPromedio();
            if (elpromedio > 60)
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
