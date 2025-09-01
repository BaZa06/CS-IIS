int num;
Console.WriteLine("Programa para saber si un número es positivo o negativo");
Console.WriteLine("Digite un número: ");

// Para leer los datos ingresados se ocupa Console.ReadLine()
// Para cpmvertir el dato a entero se utiliza Convert.ToInt32()
num = Convert.ToInt32(Console.ReadLine());
// Los condicionales no llevan punto y coma al final
// La estructura if-else
if (num > 0)
{
    Console.WriteLine("El número es positivo");
}
// else if en C# significa elif
else if (num < 0)
{
    Console.WriteLine("El número es negativo");
}
else
{
    Console.WriteLine("El número es cero");
}