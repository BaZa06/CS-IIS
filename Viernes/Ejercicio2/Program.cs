// Leer una serie de números hasta que el usuario ingrese el valor de -99 y escriba el número mayor y el número menor.
int num;
int mayor = int.MinValue;
int menor = int.MaxValue;

Console.WriteLine("Ingresa una serie de números (termina con -99):");
while (true)
{
    Console.Write("Ingresa un número: ");
    num = Convert.ToInt32(Console.ReadLine());
    if (num == -99)
        break;

    if (num > mayor)
        mayor = num;
    if (num < menor)
        menor = num;
}

if (mayor != int.MinValue && menor != int.MaxValue)
{
    Console.WriteLine($"El número mayor es: {mayor}");
    Console.WriteLine($"El número menor es: {menor}");
}
else
{
    Console.WriteLine("No se ingresaron números válidos.");
}
    
