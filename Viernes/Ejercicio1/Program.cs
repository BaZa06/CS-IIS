// Clacular independientemente la suma de los número pares e impares desde el 1 a 200.
int i, SumaPares = 0, SumaImpares = 0;
Console.WriteLine("Suma de números pares e impares del 1 al 200");
for (i = 1; i <= 200; i++)
{
    if (i % 2 == 0)
    {
        SumaPares = SumaPares + i;
    }
    else
    {
        SumaImpares = SumaImpares + i;
    }
}
Console.WriteLine($"\nLa suma de los números pares es: {SumaPares}, \nLa suma de los números impares es: {SumaImpares}");