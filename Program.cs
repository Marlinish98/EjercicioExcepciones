bool NumeroNotas = true;
int Cantidad = 0;
List<double> ListaNotas = new List<double>();
bool validadorNota = true;


while (NumeroNotas)
{
    try
    {
        Console.Write("Ingrese la cantidad de Notas: ");
        Cantidad = int.Parse(Console.ReadLine()!);

        if (Cantidad <= 0)
        {
            throw new Exception("El número de notas debe ser mayor que cero");
        }

        NumeroNotas = false;
    }
    catch (FormatException)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("ERROR: Solo es permitido numeros enteros");
        Console.ResetColor();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"ERROR INESPERADO: {ex.Message}");
        Console.ResetColor();
    }
}


while (validadorNota)
{
    try
    {
        for (int i = 1; i <= Cantidad; i++)
        {
            Console.Write($"Ingrese la nota#{i}: ");
            double nota = double.Parse(Console.ReadLine()!);
            if (nota < 0 || nota > 100)
            {
                throw new Exception("El numero se encuentra fuera de rango");
            }
            ListaNotas.Add(nota);
            validadorNota = false;
        }

    }

    catch (FormatException)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("ERROR: Solo es permitido numeros enteros");
        Console.ResetColor();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"ERROR INESPERADO: {ex.Message}");
        Console.ResetColor();
    }
}
double suma = 0;
foreach (double nota in ListaNotas)
{
    suma += nota;
}
//Resultados totales
double promedio = suma / ListaNotas.Count;
Console.WriteLine("");
Console.WriteLine("RESULTADO DE LAS NOTAS");
Console.WriteLine($"El promedio total es las {ListaNotas.Count} Notas es: {promedio}%");
Console.WriteLine("");