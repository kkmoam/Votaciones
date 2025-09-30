using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Candidato
    {
        public int numero { get; set; }
        public string nombre { get; set; }
        public string partido { get; set; }
    }

    internal class Votante
    { 
        public string nombre { get; set; }
        public int Num_Voto { get; set; }
    }
}
