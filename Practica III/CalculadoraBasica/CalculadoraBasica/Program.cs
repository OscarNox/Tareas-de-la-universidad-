// Se importa el espacio de nombres System,
// que contiene las herramientas básicas como Console

using System;

class Program
{
    static void Main(string[] args)
    {
        // Pedimos el primer numero
        Console.WriteLine("Digite el primer número: ");
        double num1 = Convert.ToDouble(Console.ReadLine());
        // Console.ReadLine() lee lo que el usuario escribe
        // Convert.ToDouble convierte ese texto en un número decimal

        // Pedimos el segundo número
        Console.WriteLine("Digite el segundo número:");
        double num2 = Convert.ToDouble(Console.ReadLine());

        // Realizar las operaciones básicas
        double suma = num1 + num2;
        double resta = num1 - num2;
        double multiplicacion = num1 * num2;

        // Se muestra un encabezado para los resultados
        // Mostrar resultados formateados
        Console.WriteLine("\nResultados:");
        // Operación de suma
        Console.WriteLine($"Suma: {num1} + {num2} = {suma}");
        // Operación de resta
        Console.WriteLine($"Resta: {num1} - {num2} = {resta}");
        // Operación de multiplicación
        Console.WriteLine($"Multiplicacion: {num1} * {num2} = {multiplicacion}");

        // Validar que el segundo numero no sea 0 para la division
        if (num2 != 0)
        {
            // Si el segundo número no es cero, se realiza la división
            double division = num1 / num2;
            Console.WriteLine($"Division: {num1} / {num2} = {division}");
        }
        else
        {
            // Si el segundo número es cero, se muestra un mensaje de error
            Console.WriteLine("Division: No se puede dividir entre cero (0)");
        }
    }
}
