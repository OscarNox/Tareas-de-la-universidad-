using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("TABLA COMPARATIVA DE TIPOS DE DATOS EN C#");
        Console.WriteLine("---------------------------------------------------------------");
        Console.WriteLine("Tipo\t\tTamaño\t\tRango / Descripción\t\tEjemplo");
        Console.WriteLine("---------------------------------------------------------------");

        Console.WriteLine("int\t\t4 bytes\t\t-2,147,483,648 a 2,147,483,647\tint edad = 25;");
        Console.WriteLine("long\t\t8 bytes\t\tMuy grande\t\t\tlong poblacion = 10000000000;");
        Console.WriteLine("float\t\t4 bytes\t\tDecimales simples\t\tfloat temp = 36.5f;");
        Console.WriteLine("double\t\t8 bytes\t\tAlta precisión\t\t\tdouble precio = 199.99;");
        Console.WriteLine("decimal\t\t16 bytes\t\tDinero y finanzas\t\tdecimal salario = 45000.75m;");
        Console.WriteLine("char\t\t2 bytes\t\tUn solo carácter\t\tchar inicial = 'O';");
        Console.WriteLine("string\t\tVariable\t\tTexto\t\t\tstring nombre = \"Oscar\";");
        Console.WriteLine("bool\t\t1 byte\t\ttrue / false\t\t\tbool activo = true;");
        Console.WriteLine("byte\t\t1 byte\t\t0 a 255\t\t\tbyte edad = 18;");
        Console.WriteLine("short\t\t2 bytes\t\t-32,768 a 32,767\t\tshort anio = 2025;");

        Console.WriteLine("---------------------------------------------------------------");
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
