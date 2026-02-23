using System;
using System.Collections.Generic;
using System.Linq;

namespace VacunacionCOVID
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            // UNIVERSO (U): 500 ciudadanos
            HashSet<string> ciudadanos = new HashSet<string>();

            for (int i = 1; i <= 500; i++)
            {
                ciudadanos.Add($"Ciudadano {i}");
            }

            List<string> listaCiudadanos = ciudadanos.ToList();

            // Conjunto P: 75 vacunados con Pfizer (aleatorio)
            HashSet<string> pfizer = new HashSet<string>();
            while (pfizer.Count < 75)
            {
                string ciudadano = listaCiudadanos[random.Next(listaCiudadanos.Count)];
                pfizer.Add(ciudadano);
            }

            // Conjunto A: 75 vacunados con AstraZeneca (aleatorio)
            HashSet<string> astraZeneca = new HashSet<string>();
            while (astraZeneca.Count < 75)
            {
                string ciudadano = listaCiudadanos[random.Next(listaCiudadanos.Count)];
                astraZeneca.Add(ciudadano);
            }

            // Unión P ∪ A
            HashSet<string> union = new HashSet<string>(pfizer);
            union.UnionWith(astraZeneca);

            // U - (P ∪ A) → No vacunados
            HashSet<string> noVacunados = new HashSet<string>(ciudadanos);
            noVacunados.ExceptWith(union);

            // P ∩ A → Ambas dosis
            HashSet<string> ambasDosis = new HashSet<string>(pfizer);
            ambasDosis.IntersectWith(astraZeneca);

            // P - A → Solo Pfizer
            HashSet<string> soloPfizer = new HashSet<string>(pfizer);
            soloPfizer.ExceptWith(astraZeneca);

            // A - P → Solo AstraZeneca
            HashSet<string> soloAstra = new HashSet<string>(astraZeneca);
            soloAstra.ExceptWith(pfizer);

            Console.WriteLine("========== RESULTADOS ==========\n");

            Console.WriteLine("Ciudadanos NO vacunados: " + noVacunados.Count);
            foreach (var c in noVacunados)
            {
                Console.WriteLine(c);
            }

            Console.WriteLine("\nCiudadanos con AMBAS dosis: " + ambasDosis.Count);
            foreach (var c in ambasDosis)
            {
                Console.WriteLine(c);
            }

            Console.WriteLine("\nCiudadanos SOLO Pfizer: " + soloPfizer.Count);
            foreach (var c in soloPfizer)
            {
                Console.WriteLine(c);
            }

            Console.WriteLine("\nCiudadanos SOLO AstraZeneca: " + soloAstra.Count);
            foreach (var c in soloAstra)
            {
                Console.WriteLine(c);
            }

            Console.ReadLine(); // Mantiene la consola abierta
        }
    }
}