using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3_Eercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            List<int> edades = new List<int>();

            Console.Write("Ingrese la cantidad de personas: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                int edad = rnd.Next(5, 31);
                edades.Add(edad);
                Console.WriteLine($"{edad}: {new string('*', edad)}");
            }

            int edadMayor = 0, suma = 0;
            foreach (int edad in edades)
            {
                if (edad > edadMayor) edadMayor = edad;
                suma += edad;
            }

            double promedio = (double)suma / edades.Count;
            Console.WriteLine($"La edad mayor es: {edadMayor} y el promedio es: {promedio:F2}");
        }
    }
}

