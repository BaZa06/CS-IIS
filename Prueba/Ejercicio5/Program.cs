// Repetir el ejercicio anterior usando switch con rangos aproximados.
using System;
class Program
{
    static void Main(string[] args)
    {
        int calificación;
        Console.WriteLine("Determina si el estudiante aprobo o no la materia");
        Console.WriteLine("Digite la calificación del estudiante: ");
        calificación = Convert.ToInt32(Console.ReadLine());
        switch (calificación)
        {
            case >= 70 and <= 100:
                Console.WriteLine("El estudiante aprobó la materia");
                break;
            case >= 50 and <= 69:
                Console.WriteLine("El estudiante esta en recuperación");
                break;
            case >= 0 and <= 49:
                Console.WriteLine("El estudiante ha reprobado la materia");
                break;
            default:
                Console.WriteLine("La calificación no es válida");
                break;
        }
    }
}