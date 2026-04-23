using System;

class Program
{
    static void Main()
    {
        Console.Write("¿Cómo te llamas? ");
        string nombre = Console.ReadLine();
        Console.WriteLine("Hola, " + nombre + " ¡Bienvenido a C#!");
        Console.WriteLine("Presiona cualquier tecla para continuar...");
        Console.ReadKey();

        int opcion = -1;

        while (opcion != 0)
        {
            Console.Clear();
            Console.WriteLine("""
                ---------------------------------------------------------------
                        Laboratorio #12: Arreglos Bidimensionales
                ---------------------------------------------------------------
                Elige una opción:
                1. Suma de diagonales
                2. Procedimientos y funciones para numeros pares e impares
                3. Registro de notas
                4.Simetría de una matriz
                5. SALIR DEL PROGRAMA
                """);

            int.TryParse(Console.ReadLine(), out opcion);

            Console.Clear();

            switch (opcion)
            {
                case 1:
                    Ejercicio1();
                    break;

                case 2:
                    Ejercicio2();
                    break;

                case 3:
                    Ejercicio3();
                    break;

                case 4:
                    Ejercicio4();
                    break;

                case 5:
                    Console.WriteLine("Gracias por probar mi código <3...");
                    break;

                default:
                    Console.WriteLine("Error! Prueba con otra opción");
                    break;
            }

            if (opcion != 0)
            {
                Console.WriteLine("\nPresiona cualquier tecla para volver al menú principal");
                Console.ReadKey();
            }
        }
    }

    // Ejercicio 1
    static void Ejercicio1()
    {
        int[,] matriz = new int[5, 5];

        Console.WriteLine("Ejercicio 1: Suma de diagonales");
        Console.WriteLine();

        LlenarMatriz5x5(matriz);

        int sumaPrincipal = SumaDiagonalPrincipal(matriz);
        int sumaSecundaria = SumaDiagonalSecundaria(matriz);

        Console.WriteLine("\nMatriz ingresada:");
        MostrarMatriz5x5(matriz);

        Console.WriteLine("\nSuma de la diagonal principal: " + sumaPrincipal);
        Console.WriteLine("Suma de la diagonal secundaria: " + sumaSecundaria);
    }
    static void LlenarMatriz5x5(int[,] m)
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Console.Write("Ingresa el valor en [" + i + "," + j + "]: ");
                m[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }
    static int SumaDiagonalPrincipal(int[,] m)
    {
        int suma = 0;

        for (int i = 0; i < 5; i++)
        {
            suma += m[i, i];
        }

        return suma;
    }
    static int SumaDiagonalSecundaria(int[,] m)
    {
        int suma = 0;

        for (int i = 0; i < 5; i++)
        {
            suma += m[i, 4 - i];
        }

        return suma;
    }
    static void MostrarMatriz5x5(int[,] m)
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Console.Write(m[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }

    // EJERCICIO 2
    static void Ejercicio2()
    {
        int[,] matriz = new int[4, 6];

        Console.WriteLine("Ejercicio 2: Procedimientos y funciones para numeros pares e impares");
        Console.WriteLine();

        LlenarMatriz4x6(matriz);

        int pares = ContarPares(matriz);
        int impares = ContarImpares(matriz);

        Console.WriteLine("\nMatriz ingresada:");
        MostrarMatriz4x6(matriz);

        Console.WriteLine("\nCantidad de números pares: " + pares);
        Console.WriteLine("Cantidad de números impares: " + impares);
    }
    static void LlenarMatriz4x6(int[,] m)
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                Console.Write("Ingresa el valor en [" + i + "," + j + "]: ");
                m[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }
    static int ContarPares(int[,] m)
    {
        int contador = 0;

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                if (m[i, j] % 2 == 0)
                {
                    contador++;
                }
            }
        }
        return contador;
    }
    static int ContarImpares(int[,] m)
    {
        int contador = 0;

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                if (m[i, j] % 2 != 0)
                {
                    contador++;
                }
            }
        }

        return contador;
    }
    static void MostrarMatriz4x6(int[,] m)
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                Console.Write(m[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }

    // EJERCICIO 3
    static void Ejercicio3()
    {
        float[,] notas = new float[5, 4];

        Console.WriteLine("Ejercicio 3: Registro de notas");
        Console.WriteLine();

        IngresarNotas(notas);
        Console.WriteLine("\nResultados por estudiante:\n");

        for (int i = 0; i < 5; i++)
        {
            float prom = Promedio(notas, i);
            bool aprobado = Aprueba(prom);

            Console.WriteLine("Estudiante " + (i + 1));
            Console.WriteLine("Promedio: " + prom);

            if (aprobado)
            {
                Console.WriteLine("Estado: Aprobado!");
            }
            else
            {
                Console.WriteLine("Estado: Reprobado :(");
            }

            Console.WriteLine();
        }
    }
    static void IngresarNotas(float[,] m)
    {
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Ingresa las 4 notas del estudiante " + (i + 1) + ":");

            for (int j = 0; j < 4; j++)
            {
                Console.Write("Nota " + (j + 1) + ": ");
                m[i, j] = float.Parse(Console.ReadLine());
            }

            Console.WriteLine();
        }
    }
    static float Promedio(float[,] m, int estudiante)
    {
        float suma = 0;

        for (int j = 0; j < 4; j++)
        {
            suma += m[estudiante, j];
        }

        return suma / 4;
    }

    static bool Aprueba(float promedio)
    {
        if (promedio >= 61)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // EJERCICIO 4
    static void Ejercicio4()
    {
        int[,] matriz = new int[3, 3];

        Console.WriteLine("Ejercicio 4: Simetría de una matriz");
        Console.WriteLine();

        LlenarMatriz3x3(matriz);

        Console.WriteLine("\nMatriz ingresada:");
        MostrarMatriz3x3(matriz);

        if (EsSimetrica(matriz))
        {
            Console.WriteLine("\nLa matriz es simétrica");
        }
        else
        {
            Console.WriteLine("\nLa matriz no es simétrica");
        }
    }
    static void LlenarMatriz3x3(int[,] m)
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write("Ingresa el valor en [" + i + "," + j + "]: ");
                m[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }
    static bool EsSimetrica(int[,] m)
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (m[i, j] != m[j, i])
                {
                    return false;
                }
            }
        }

        return true;
    }
    static void MostrarMatriz3x3(int[,] m)
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(m[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}