using System.Linq;
using System.Linq.Expressions;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa el numero de candidatos");
            int Num_Candidatos = int.Parse(Console.ReadLine());

            List<Candidato> candidatos = new List<Candidato>();

            for (int i = 0; i < Num_Candidatos; i++)
            {
                Candidato candidato = new Candidato();
                candidato.numero = i + 1; // Asignar número único automáticamente
                Console.WriteLine($"Capture el nombre del candidato: {i + 1}");
                candidato.nombre = Console.ReadLine();
                Console.WriteLine($"Ingresa el nombre del partido de {candidato.nombre}: ");
                candidato.partido = Console.ReadLine();
                candidatos.Add(candidato);
            }
                
            Console.WriteLine("Ingresa el numero de votantes");
            int Num_Votantes = int.Parse(Console.ReadLine());

            List<Votante> votantes = new List<Votante>();
            HashSet<string> votantesUnicos = new HashSet<string>();

            foreach (var c in candidatos)
            {
                Console.WriteLine($"{c.numero} {c.nombre} {c.partido}");
            }

            for (int i = 0; i < Num_Votantes; i++)
            {
                Votante votante = new Votante();
                Console.WriteLine($"Ingrese su nombre votante {i + 1}:");
                votante.nombre = Console.ReadLine();

                // Si el votante ya existe, no se cuenta
                if (votantesUnicos.Contains(votante.nombre))
                {
                    Console.WriteLine("Este votante ya ha votado. No se contará este voto.");
                    continue;
                }

                Console.WriteLine($"Ingresa el numero del candidato: ");
                votante.Num_Voto = int.Parse(Console.ReadLine());

                votantes.Add(votante);
                votantesUnicos.Add(votante.nombre);
            }

            // Calcular votos por candidato
            foreach (var candidato in candidatos)
            {
                int votos = votantes.Count(v => v.Num_Voto == candidato.numero);
                double porcentaje = votantes.Count > 0 ? (votos * 100.0) / votantes.Count : 0;
                Console.WriteLine($"Candidato: {candidato.nombre} ({candidato.partido}) - Votos: {votos} - Porcentaje: {porcentaje:F2}%");
            }
        }
    }
}
