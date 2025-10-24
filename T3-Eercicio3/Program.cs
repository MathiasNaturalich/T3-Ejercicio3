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
            Random rnd = new Random(); //Para generar numeros aleatorios
            List<int> edades = new List<int>(); //Genera una lista de enteros y las guarda

            Console.Write("Ingrese la cantidad de personas: "); //Muestra un mensaje para pedir el numero de personas qque desea ingresar
            int n = int.Parse(Console.ReadLine()); //Lee lo escrito por el usuario y lo convierte en numero entero y lo guarda en variable n

            for (int i = 0; i < n; i++) //Bucle que se repetira n veces 
            {
                int edad = rnd.Next(5, 31); //Devuelve un numero entero mayor o igual a 5 y menor que 31
                edades.Add(edad); //Agrega la edad generada a la lista edades
                Console.WriteLine($"{edad}: {new string('*', edad)}"); //Muestra la edad y sus asteriscos
            }

            int edadMayor = 0, suma = 0; //Declara las variables
            foreach (int edad in edades) //Inicia un bucle
            {
                if (edad > edadMayor) edadMayor = edad; //Compara cada edad con la edad mas alta actual, y si la pasa se reemplazara
                suma += edad; //Suma la edad actual a la variable, acumulando todas las edades necesarias
            }

            double promedio = (double)suma / edades.Count; //Calcula el promdio de edades    double=decimales
            Console.WriteLine($"La edad mayor es: {edadMayor} y el promedio es: {promedio:F2}"); //Muestra los resultados finales    F2 = 2 cifras decimales
        }
    }
}
