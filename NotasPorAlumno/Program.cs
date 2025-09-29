using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NotasPorAlumno
{
    internal static class Program
    {
        // ====== Paleta de colores ======
        // Pantallas (ajustables)
        private const ConsoleColor COLOR_MENU     = ConsoleColor.Blue;
        private const ConsoleColor COLOR_RESUMEN  = ConsoleColor.Yellow;
        private const ConsoleColor COLOR_PROMEDIO = ConsoleColor.Green;
        private const ConsoleColor COLOR_ORDENADO = ConsoleColor.Magenta;

        // Mensajes (fijos)
        private const ConsoleColor COLOR_OK    = ConsoleColor.Green;
        private const ConsoleColor COLOR_ERROR = ConsoleColor.Red;
        private const ConsoleColor COLOR_INFO  = ConsoleColor.Yellow;

        /*
         * Programa: Gestión de notas por alumno
         * ------------------------------------------------------------
         * ¿Qué hace?
         * - Registra/edita asignaturas con 3 cortes (C1, C2, C3) por alumno.
         * - Muestra resúmenes, promedios por corte y notas ordenadas.
         * - Permite eliminar una asignatura específica o borrar un alumno.
         * - Presentación: colores, tablas y saltos de línea para que se vea más estético.
         *
         * Estructura de datos en memoria:
         *   "Alumno" -> ("Asignatura" -> [C1, C2, C3])
         */

        private static readonly Dictionary<string, Dictionary<string, double[]>> Datos =
            new(StringComparer.OrdinalIgnoreCase);

        private static void Main()
        {
            Console.Title = "Notas por Alumno (3 cortes por asignatura)";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Encabezado("Menú — Alumnos con asignaturas (3 cortes c/u)", COLOR_MENU);

                Console.WriteLine("1) Agregar/editar alumno y sus asignaturas");
                Console.WriteLine("2) Resumen por alumno (tabla por asignatura)");
                Console.WriteLine("3) Promedios por corte (C1/C2/C3) entre todas sus asignaturas");
                Console.WriteLine("4) Ver notas ordenadas (asc) por alumno");
                Console.WriteLine("5) Reiniciar todo");
                Console.WriteLine("6) Eliminar asignatura de un alumno");
                Console.WriteLine("7) Eliminar alumno");
                Console.WriteLine("0) Salir");
                Console.Write("\nOpción: ");

                switch (Console.ReadLine())
                {
                    case "1": RegistrarAlumno(); Pausa(); break;
                    case "2": MostrarResumenPorAlumno(); Pausa(); break;
                    case "3": MostrarPromediosPorCorteAlumno(); Pausa(); break;
                    case "4": MostrarOrdenadasPorAlumno(); Pausa(); break;
                    case "5":
                        if (Confirmar("¿Seguro que deseas borrar todos los datos? (S/N): "))
                        {
                            Datos.Clear();
                            Ok("Datos reiniciados.");
                        }
                        else
                        {
                            Info("Operación cancelada.");
                        }
                        Pausa();
                        break;
                    case "6": EliminarAsignatura(); Pausa(); break;
                    case "7": EliminarAlumno(); Pausa(); break;
                    case "0": Info("Saliendo..."); return;
                    default: Error("Opción inválida."); Pausa(); break;
                }
            }
        }

        // ====== Registro / edición ======

        private static void RegistrarAlumno()
        {
            Console.Clear();
            Encabezado("Registro / Edición de alumno", COLOR_MENU);

            string alumno = LeerNombre("Nombre del alumno: ");

            if (!Datos.ContainsKey(alumno))
                Datos[alumno] = new Dictionary<string, double[]>(StringComparer.OrdinalIgnoreCase);

            while (true)
            {
                Console.WriteLine();
                string asignatura = LeerNombre("Nombre de la asignatura: ");
                Console.WriteLine();

                double c1 = LeerNota("Corte 1 (0–100): ");
                double c2 = LeerNota("Corte 2 (0–100): ");
                double c3 = LeerNota("Corte 3 (0–100): ");

                if (Datos[alumno].ContainsKey(asignatura))
                {
                    var actuales = Datos[alumno][asignatura];
                    Info($"La asignatura '{asignatura}' ya existe para {alumno} con valores actuales: " +
                         $"C1={actuales[0]:F2}, C2={actuales[1]:F2}, C3={actuales[2]:F2}");
                    if (!Confirmar("¿Deseas sobrescribir estos datos? (S/N): "))
                    {
                        Info("No se modificó la asignatura existente.");
                    }
                    else
                    {
                        Datos[alumno][asignatura] = new[] { c1, c2, c3 };
                        Ok($"Sobrescrito: {alumno} - {asignatura} (C1={c1:F2}, C2={c2:F2}, C3={c3:F2})");
                    }
                }
                else
                {
                    Datos[alumno][asignatura] = new[] { c1, c2, c3 };
                    Ok($"Guardado: {alumno} - {asignatura} (C1={c1:F2}, C2={c2:F2}, C3={c3:F2})");
                }

                Console.Write("¿Agregar/editar otra asignatura para este alumno? (S/N): ");
                string? seguir = Console.ReadLine();
                if (!string.Equals(seguir, "S", StringComparison.OrdinalIgnoreCase))
                    break;
            }
        }

        // ====== Borrados ======

        private static void EliminarAsignatura()
        {
            Console.Clear();
            Encabezado("Eliminar asignatura de un alumno", COLOR_MENU);

            if (!Datos.Any())
            {
                Info("No hay alumnos registrados.");
                return;
            }

            string alumno = LeerNombre("Nombre del alumno: ");
            if (!Datos.ContainsKey(alumno))
            {
                Error($"El alumno '{alumno}' no existe.");
                return;
            }

            if (!Datos[alumno].Any())
            {
                Info($"El alumno '{alumno}' no tiene asignaturas registradas.");
                return;
            }

            string asignatura = LeerNombre("Nombre de la asignatura a eliminar: ");
            if (!Datos[alumno].ContainsKey(asignatura))
            {
                Error($"La asignatura '{asignatura}' no existe para {alumno}.");
                return;
            }

            if (!Confirmar($"¿Eliminar la asignatura '{asignatura}' de {alumno}? (S/N): "))
            {
                Info("Operación cancelada.");
                return;
            }

            Datos[alumno].Remove(asignatura);
            Ok($"Asignatura '{asignatura}' eliminada para {alumno}.");

            // Si quedó sin asignaturas, ofrecer borrar al alumno
            if (!Datos[alumno].Any())
            {
                Info($"El alumno '{alumno}' quedó sin asignaturas.");
                if (Confirmar($"¿También deseas eliminar al alumno '{alumno}'? (S/N): "))
                {
                    Datos.Remove(alumno);
                    Ok($"Alumno '{alumno}' eliminado.");
                }
                else
                {
                    Info("El alumno se mantiene registrado sin asignaturas.");
                }
            }
        }

        private static void EliminarAlumno()
        {
            Console.Clear();
            Encabezado("Eliminar alumnoz", COLOR_MENU);

            if (!Datos.Any())
            {
                Info("No hay alumnos registrados.");
                return;
            }

            string alumno = LeerNombre("Nombre del alumno a eliminar: ");
            if (!Datos.ContainsKey(alumno))
            {
                Error($"El alumno '{alumno}' no existe.");
                return;
            }

            int cantAsig = Datos[alumno].Count;
            if (!Confirmar($"Esto eliminará a '{alumno}' y sus {cantAsig} asignatura(s). ¿Continuar? (S/N): "))
            {
                Info("Operación cancelada.");
                return;
            }

            Datos.Remove(alumno);
            Ok($"Alumno '{alumno}' eliminado por completo.");
        }

        // ====== Resúmenes ======

        private static void MostrarResumenPorAlumno()
        {
            Console.Clear();
            Encabezado("Resumen por alumno (tabla por asignatura)", COLOR_RESUMEN);

            if (!Datos.Any()) { Info("No hay alumnos registrados."); return; }

            foreach (var (alumno, asignaturas) in Datos)
            {
                Console.WriteLine();
                if (!asignaturas.Any())
                {
                    Info($"> {alumno} (sin asignaturas)");
                    continue;
                }

                var filas = new List<string[]>();
                var acumulado = new List<double>();
                double maxG = double.MinValue, minG = double.MaxValue;

                foreach (var (asig, cortes) in asignaturas)
                {
                    double prom = cortes.Average();
                    acumulado.AddRange(cortes);
                    maxG = Math.Max(maxG, cortes.Max());
                    minG = Math.Min(minG, cortes.Min());

                    filas.Add(new[]
                    {
                        alumno, asig,
                        cortes[0].ToString("F2", CultureInfo.InvariantCulture),
                        cortes[1].ToString("F2", CultureInfo.InvariantCulture),
                        cortes[2].ToString("F2", CultureInfo.InvariantCulture),
                        prom.ToString("F2", CultureInfo.InvariantCulture)
                    });
                }

                RenderTabla(
                    $"Alumno: {alumno} — Notas por asignatura",
                    new[] { "Alumno", "Asignatura", "C1", "C2", "C3", "Promedio" },
                    filas
                );

                if (acumulado.Count > 0)
                {
                    var promG = acumulado.Average().ToString("F2", CultureInfo.InvariantCulture);
                    Console.WriteLine($"Promedio general de {alumno}: {promG} | Mayor: {maxG:F2} | Menor: {minG:F2}\n");
                }
            }
        }

        private static void MostrarPromediosPorCorteAlumno()
        {
            Console.Clear();
            Encabezado("Promedios por corte del alumno (C1/C2/C3) entre sus asignaturas", COLOR_PROMEDIO);

            if (!Datos.Any()) { Info("No hay alumnos registrados."); return; }

            foreach (var (alumno, asignaturas) in Datos)
            {
                Console.WriteLine();
                if (!asignaturas.Any())
                {
                    Info($"> {alumno} (sin asignaturas)");
                    continue;
                }

                var c1s = new List<double>(); var c2s = new List<double>(); var c3s = new List<double>();

                foreach (var (_, cortes) in asignaturas)
                {
                    if (cortes.Length == 3)
                    {
                        c1s.Add(cortes[0]); c2s.Add(cortes[1]); c3s.Add(cortes[2]);
                    }
                }

                var filas = new List<string[]>
                {
                    new[] { alumno, "C1", c1s.Count.ToString(), (c1s.Count>0? c1s.Average().ToString("F2", CultureInfo.InvariantCulture): "—") },
                    new[] { alumno, "C2", c2s.Count.ToString(), (c2s.Count>0? c2s.Average().ToString("F2", CultureInfo.InvariantCulture): "—") },
                    new[] { alumno, "C3", c3s.Count.ToString(), (c3s.Count>0? c3s.Average().ToString("F2", CultureInfo.InvariantCulture): "—") },
                };

                RenderTabla(
                    $"Alumno: {alumno} — Promedios por corte",
                    new[] { "Alumno", "Corte", "Cantidad", "Promedio" },
                    filas
                );
            }
        }

        private static void MostrarOrdenadasPorAlumno()
        {
            Console.Clear();
            Encabezado("Notas ordenadas (asc) por alumno", COLOR_ORDENADO);

            if (!Datos.Any()) { Info("No hay alumnos registrados."); return; }

            foreach (var (alumno, asignaturas) in Datos)
            {
                Console.WriteLine();
                if (!asignaturas.Any()) { Info($"> {alumno} (sin asignaturas)"); continue; }

                var ordenadas = asignaturas
                    // SelectMany: aplana {Mat:[85,90],His:[70,80]}
                    //   en [(Mat,1,85),(Mat,2,90),(His,1,70),(His,2,80)]
                    .SelectMany(kv => kv.Value.Select((nota, idx) =>
                        (Asignatura: kv.Key, Corte: idx + 1, Nota: nota)))
                    .OrderBy(x => x.Nota)
                    .ToList();

                var filas = new List<string[]>();
                int i = 1;
                foreach (var it in ordenadas)
                    filas.Add(new[]
                    {
                        i++.ToString("D2"),
                        alumno,
                        it.Asignatura,
                        $"C{it.Corte}",
                        it.Nota.ToString("F2", CultureInfo.InvariantCulture)
                    });

                RenderTabla(
                    $"Alumno: {alumno} — Notas ordenadas",
                    new[] { "#", "Alumno", "Asignatura", "Corte", "Nota" },
                    filas
                );
            }
        }

        // ====== Entrada / validación ======

        private static string LeerNombre(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s))
                {
                    Error("El nombre no puede estar vacío.");
                    continue;
                }
                if (s.Any(char.IsDigit))
                {
                    Error("El nombre no debe contener números.");
                    continue;
                }
                return s.Trim();
            }
        }

        private static double LeerNota(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var txt = Console.ReadLine();
                if (double.TryParse(txt, NumberStyles.Float, CultureInfo.InvariantCulture, out double n)
                    && n >= 0 && n <= 100)
                    return Math.Round(n, 2);

                Error("Nota inválida. Debe ser un número entre 0 y 100.");
            }
        }

        private static bool Confirmar(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? r = Console.ReadLine();

                if (string.Equals(r, "S", StringComparison.OrdinalIgnoreCase)) return true;
                if (string.Equals(r, "N", StringComparison.OrdinalIgnoreCase)) return false;

                Error("Respuesta inválida. Escribe S para sí o N para no.");
            }
        }

        // ====== Presentación ======

        private static void RenderTabla(string titulo, string[] headers, List<string[]> filas)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n" + titulo);
            Console.ResetColor();

            if (filas.Count == 0) { Info("(sin datos)"); return; }

            var widths = new int[headers.Length];
            for (int c = 0; c < headers.Length; c++) widths[c] = headers[c].Length;
            foreach (var row in filas)
                for (int c = 0; c < headers.Length; c++)
                    widths[c] = Math.Max(widths[c], row[c].Length);

            void PrintLine()
            {
                Console.Write("+");
                foreach (var w in widths) { Console.Write(new string('-', w + 2)); Console.Write("+"); }
                Console.WriteLine();
            }
            void PrintRow(IEnumerable<string> cols)
            {
                int i = 0; Console.Write("|");
                foreach (var col in cols) { Console.Write(" " + col.PadRight(widths[i++]) + " |"); }
                Console.WriteLine();
            }

            PrintLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            PrintRow(headers);
            Console.ResetColor();
            PrintLine();
            foreach (var r in filas) PrintRow(r);
            PrintLine();
            Console.WriteLine();
        }

        private static void Encabezado(string titulo, ConsoleColor color = ConsoleColor.Cyan)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(new string('=', 74));
            Console.WriteLine($" {titulo}");
            Console.WriteLine(new string('=', 74) + "\n");
            Console.ResetColor();
        }

        private static void Ok(string msg)
        {
            Console.ForegroundColor = COLOR_OK;
            Console.WriteLine(msg + "\n");
            Console.ResetColor();
        }

        private static void Error(string msg)
        {
            Console.ForegroundColor = COLOR_ERROR;
            Console.WriteLine(msg + "\n");
            Console.ResetColor();
        }

        private static void Info(string msg)
        {
            Console.ForegroundColor = COLOR_INFO;
            Console.WriteLine(msg + "\n");
            Console.ResetColor();
        }

        private static void Pausa()
        {
            Console.Write("Presiona una tecla para continuar...");
            Console.ReadKey(true);
            Console.WriteLine("\n");
        }
    }
}
