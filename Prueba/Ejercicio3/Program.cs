int calificación;
Console.WriteLine("Programa para determinar si aprobo o no una materia el estudiante");
Console.WriteLine("Digite la calificación del estudiante: ");
calificación = Convert.ToInt32(Console.ReadLine());
if (calificación >= 70)
{
    Console.WriteLine("El estudiante aprobó la materia");
}
else if (calificación >= 50 && calificación <= 69)
{
    Console.WriteLine("El estudiante esta en recuperación");
}
else if (calificación >= 0 && calificación <= 49)
{
    Console.WriteLine("El estudiante ha reprobado la materia");
}
else
{
    Console.WriteLine("La calificación no es válida");
}