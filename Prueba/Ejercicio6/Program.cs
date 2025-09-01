// Crear un programa que determine si un año es bisiesto usando if y operadores lógicos.
using System;
class Program
{
    static void Main(string[] args)
    {
        int año;
        Console.WriteLine("Determina si un año es bisiesto");
        Console.WriteLine("Digite un año: ");
        año = Convert.ToInt32(Console.ReadLine());
        if ((año % 4 == 0 && año % 100 != 0) || (año % 400 == 0)) //Para poner or en C# se usa || y se usa && para indicar AND
        {
            Console.WriteLine("El año " + año + " es bisiesto");
        }
        else
        {
            Console.WriteLine("El año " + año + " no es bisiesto");
        }
    }
}
