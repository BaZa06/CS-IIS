// Pedir un número entre 1 y 7 y mostrar el día de la semana con switch.
using System;
class Program
{
    static void Main(string[] args)
    {
        int día;
        Console.WriteLine("Determina el día de la semana");
        Console.WriteLine("Digite un número entre 1 y 7: ");
        día = Convert.ToInt32(Console.ReadLine());
        switch (día)
        {
            case 1:
                Console.WriteLine("El día es Lunes");
                break;
            case 2:
                Console.WriteLine("El día es Martes");
                break;
            case 3:
                Console.WriteLine("El día es Miércoles");
                break;
            case 4:
                Console.WriteLine("El día es Jueves");
                break;
            case 5:
                Console.WriteLine("El día es Viernes");
                break;
            case 6:
                Console.WriteLine("El día es Sábado");
                break;
            case 7:
                Console.WriteLine("El día es Domingo");
                break;
            default:
                Console.WriteLine("Número no válido, debe estar entre 1 y 7");
                break;
        }
    }
}