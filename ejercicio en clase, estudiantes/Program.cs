using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine(new string('=', 32) + "\nRegistro de notas de estudiantes.\n" + new string('=', 32));

        // Configuración inicial
        Console.Write("Ingrese el número de estudiantes a registrar: ");
        int numeroDeEstudiantes = ValidarEnteroPositivo();

        Console.Write("Ingrese la cantidad de notas por estudiante: ");
        int cantidadDeNotas = ValidarEnteroPositivo();

        // Arreglos para almacenar datos
        string[] nombres = new string[numeroDeEstudiantes];
        double[,] notas = new double[numeroDeEstudiantes, cantidadDeNotas];
        double[] promedios = new double[numeroDeEstudiantes];
        string[] estados = new string[numeroDeEstudiantes];

        // Datos
        IngresarDatosEstudiantes(nombres, notas, numeroDeEstudiantes, cantidadDeNotas);
        CalcularResultados(notas, promedios, estados, numeroDeEstudiantes, cantidadDeNotas);
        MostrarResultados(nombres, notas, promedios, estados, numeroDeEstudiantes, cantidadDeNotas);

        // Opciones extras
        MenuOpcionesExtras(nombres, notas, promedios, estados, numeroDeEstudiantes, cantidadDeNotas);
    }

    static void IngresarDatosEstudiantes(string[] nombres, double[,] notas, int numEstudiantes, int numNotas)
    {
        Console.WriteLine("\nDatos");

        for (int i = 0; i < numEstudiantes; i++)
        {
            Console.WriteLine($"\nEstudiante {i + 1}");

            // Nombre del estudiante
            Console.Write("Ingrese el nombre del estudiante: ");
            nombres[i] = ValidarNombre();

            // Ingreso de notas
            Console.WriteLine($"Ingrese las {numNotas} notas para {nombres[i]}:");
            double sumaNotas = 0;

            for (int j = 0; j < numNotas; j++)
            {
                Console.Write($"Nota {j + 1}: ");
                double nota = ValidarNota();
                notas[i, j] = nota;
                sumaNotas += nota;
            }

            // Validar que la suma esté en rango válido
            while (sumaNotas < 0 || sumaNotas > (numNotas * 100))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: La suma total de notas ({sumaNotas}) no es válida. Vuelva a ingresar las notas.");
                Console.ResetColor();

                sumaNotas = 0;
                for (int j = 0; j < numNotas; j++)
                {
                    Console.Write($"Nota {j + 1}: ");
                    double nota = ValidarNota();
                    notas[i, j] = nota;
                    sumaNotas += nota;
                }
            }
        }
    }

    static void CalcularResultados(double[,] notas, double[] promedios, string[] estados, int numEstudiantes, int numNotas)
    {
        for (int i = 0; i < numEstudiantes; i++) //el ciclo sigue mientras i sea menor al numero de estudiantes
        {
            double suma = 0;
            for (int j = 0; j < numNotas; j++) //el ciclo sigue mientras j sea menor al numero de notas
            {
                suma += notas[i, j]; //suma las notas
            }
            promedios[i] = suma / numNotas;
            estados[i] = ObtenerEstado(promedios[i]); //manda esa suma a la funcion para ver el estado del estudiante
        }
    }

    static void MostrarResultados(string[] nombres, double[,] notas, double[] promedios, string[] estados, int numEstudiantes, int numNotas)
    {
        Console.WriteLine("\n" + new string('-', 40));
        Console.WriteLine("Resultados");
        Console.WriteLine(new string('-', 40));

        for (int i = 0; i < numEstudiantes; i++) //el ciclo sigue mientras i sea menor al numero de estudiantes
        {
            Console.WriteLine($"\nEstudiante: {nombres[i]}"); //muestra el nombre del estudiante
            Console.Write("Notas: ");

            for (int j = 0; j < numNotas; j++) //el ciclo sigue mientras j sea menor al numero de notas
            {
                Console.Write($"{notas[i, j]:F1}"); //muestra las notas con un decimal
                if (j < numNotas - 1) Console.Write(" | ");
            }

            Console.WriteLine($"\nPromedio: {promedios[i]:F2}");
            Console.Write("Estado: ");

            // Color según el estado
            switch (estados[i])
            {
                case "aprobado":
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "reprobado":
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
            }
            Console.WriteLine(estados[i]);
            Console.ResetColor();
            Console.WriteLine(new string('-', 40));
        }

        // Estadísticas generales
        MostrarEstadisticas(promedios, estados);
    }

    static void MostrarEstadisticas(double[] promedios, string[] estados)
    {
        Console.WriteLine("\n===Estadísticas===");
        Console.WriteLine($"Promedio general del grupo: {promedios.Average():F2}");
        Console.WriteLine($"Nota más alta: {promedios.Max():F2}");
        Console.WriteLine($"Nota más baja: {promedios.Min():F2}");
        Console.WriteLine($"Cantidad de aprobados: {estados.Count(e => e == "aprobado")}"); // e => e es una expresión que representa cada elemento en el arreglo estados
        Console.WriteLine($"Cantidad de reprobados: {estados.Count(e => e == "reprobado")}"); // 
    }

    static void MenuOpcionesExtras(string[] nombres, double[,] notas, double[] promedios, string[] estados, int numEstudiantes, int numNotas)
    {
        while (true)
        {
            Console.WriteLine("\n===Opciones extras===");
            Console.WriteLine("1. Buscar estudiante por nombre");
            Console.WriteLine("2. Ver estudiantes aprobados");
            Console.WriteLine("3. Ver estudiantes reprobados");
            Console.WriteLine("4. Modificar nota de estudiante");
            Console.WriteLine("5. Mostrar todos los resultados nuevamente");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    BuscarEstudiante(nombres, notas, promedios, estados, numEstudiantes, numNotas);
                    break;
                case "2":
                    MostrarEstudiantesPorEstado(nombres, notas, promedios, estados, numEstudiantes, numNotas, "aprobado");
                    break;
                case "3":
                    MostrarEstudiantesPorEstado(nombres, notas, promedios, estados, numEstudiantes, numNotas, "reprobado");
                    break;
                case "4":
                    ModificarNota(nombres, notas, promedios, estados, numEstudiantes, numNotas);
                    break;
                case "5":
                    MostrarResultados(nombres, notas, promedios, estados, numEstudiantes, numNotas);
                    break;
                case "6":
                    Console.WriteLine("Saliendo");
                    return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opción no válida. Intente nuevamente.");
                    Console.ResetColor();
                    break;
            }
        }
    }

    static void BuscarEstudiante(string[] nombres, double[,] notas, double[] promedios, string[] estados, int numEstudiantes, int numNotas)
    {
        Console.Write("Ingrese el nombre del estudiante a buscar: ");
        string? nombreBuscado = Console.ReadLine();

        bool encontrado = false;

        for (int i = 0; i < numEstudiantes; i++)
        {
            if (nombres[i].ToLower().Contains(nombreBuscado.ToLower())) //busca un string (nombre) que contenga otro string (nombreBuscado)
            {
                encontrado = true;
                Console.WriteLine($"\n===Resultado===:");
                Console.WriteLine($"Nombre: {nombres[i]}");
                Console.Write("Notas: ");

                for (int j = 0; j < numNotas; j++)
                {
                    Console.Write($"{notas[i, j]:F1}");
                    if (j < numNotas - 1) Console.Write(" | ");
                }

                Console.WriteLine($"\nPromedio: {promedios[i]:F2}");
                Console.WriteLine($"Estado: {estados[i]}");
            }
        }

        if (!encontrado)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("No se encontró ningún estudiante con ese nombre.");
            Console.ResetColor();
        }
    }

    static void MostrarEstudiantesPorEstado(string[] nombres, double[,] notas, double[] promedios, string[] estados, int numEstudiantes, int numNotas, string estado)
    {
        Console.WriteLine($"\nEstudiantes {estado}s");
        bool hayResultados = false;

        for (int i = 0; i < numEstudiantes; i++) // el ciclo sigue mientras i sea menor al numero de estudiantes
        {
            if (estados[i] == estado) //si el estado del estudiante es igual al estado que se busca
            {
                hayResultados = true;
                Console.WriteLine($"\nNombre: {nombres[i]}");
                Console.Write("Notas: ");

                for (int j = 0; j < numNotas; j++)
                {
                    Console.Write($"{notas[i, j]:F1}");
                    if (j < numNotas - 1) Console.Write(" | ");
                }

                Console.WriteLine($"\nPromedio: {promedios[i]:F2}");
            }
        }

        if (!hayResultados)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"No hay estudiantes {estado}s.");
            Console.ResetColor();
        }
    }

    static void ModificarNota(string[] nombres, double[,] notas, double[] promedios, string[] estados, int numEstudiantes, int numNotas)
    {
        Console.Write("Ingrese el nombre del estudiante: ");
        string nombre = Console.ReadLine();

        int indice = -1; //busca el indice del estudiante
        for (int i = 0; i < numEstudiantes; i++) //recorre todos los estudiantes
        {
            if (nombres[i].ToLower() == nombre.ToLower()) //si el nombre del estudiante es igual al nombre que se busca
            {
                indice = i;
                break;
            }
        }

        if (indice == -1) //si no se encuentra el estudiante
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Estudiante no encontrado.");
            Console.ResetColor();
            return;
        }
        // Mostrar notas actuales
        Console.WriteLine($"Notas actuales de {nombres[indice]}:");
        for (int j = 0; j < numNotas; j++)
        {
            Console.WriteLine($"{j + 1}. {notas[indice, j]:F1}");
        }

        Console.Write("Ingrese el número de la nota a modificar: ");
        if (int.TryParse(Console.ReadLine(), out int numeroNota) && numeroNota >= 1 && numeroNota <= numNotas)
        {
            Console.Write("Ingrese la nueva nota: ");
            double nuevaNota = ValidarNota();
            notas[indice, numeroNota - 1] = nuevaNota; //asigna la nueva nota al arreglo

            // Recalcular resultados
            CalcularResultados(notas, promedios, estados, numEstudiantes, numNotas);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Nota modificada exitosamente");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Número de nota no válido.");
            Console.ResetColor();
        }
    }

    static string ObtenerEstado(double promedio)
    {
        if (promedio >= 70) return "aprobado";
        else if (promedio >= 60) return "derecho a reparar";
        else return "reprobado";
    }

    // Métodos de validación
    static int ValidarEnteroPositivo()
    {
        int numero;
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out numero) && numero > 0)
            {
                return numero;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Error: Ingrese un número entero positivo: ");
            Console.ResetColor();
        }
    }

    static double ValidarNota()
    {
        double numero;
        while (true)
        {
            if (double.TryParse(Console.ReadLine(), out numero) && numero >= 0 && numero <= 100)
            {
                return numero;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Error: Ingrese una nota válida (0-100): ");
            Console.ResetColor();
        }
    }

    static string ValidarNombre()
    {
        while (true)
        {
            string entrada = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(entrada) && EsSoloLetras(entrada))
            {
                return entrada;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Error: El nombre solo debe contener letras: ");
            Console.ResetColor();
        }
    }

    static bool EsSoloLetras(string texto)
    {
        foreach (char c in texto)
        {
            if (!char.IsLetter(c) && c != ' ')
                return false;
        }
        return true;
    }
}

//67