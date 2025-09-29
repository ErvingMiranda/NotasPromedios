using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NotasPorAsignatura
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
         * Programa: Gestión de notas por asignatura (registros anónimos)
         * ------------------------------------------------------------
         * ¿Qué hace?
         * - Permite registrar conjuntos de 3 cortes (C1, C2, C3) por asignatura, sin nombres de alumno.
         * - Muestra resúmenes por asignatura, promedios por corte globales y todas las notas ordenadas.
         * - Se puede eliminar un registro específico por asignatura o reiniciar todo.
         * - Presentación con colores, tablas y espacios para mejor lectura.
         *
         * Estructura en memoria:
         *   "Asignatura" -> lista de registros, donde cada registro es un arreglo [C1, C2, C3]
         *
         * Ejemplo:
         *   Datos["Matemáticas"] = [ [85,90,95], [70,75,80] ]
         */

        // Asignatura -> lista de registros [C1, C2, C3]
        private static readonly Dictionary<string, List<double[]>> Datos =
            new(StringComparer.OrdinalIgnoreCase);

        private static void Main()
        {
            Console.Title = "Notas por Asignatura (registros anónimos, 3 cortes)";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Encabezado("Menú — Registros por asignatura (3 cortes c/u)", COLOR_MENU);

                Console.WriteLine("1) Agregar registro (asignatura → C1, C2, C3)");
                Console.WriteLine("2) Resumen por asignatura (tabla con promedios)");
                Console.WriteLine("3) Promedios por corte globales (C1/C2/C3)");
                Console.WriteLine("4) Ver notas ordenadas (asc) globales");
                Console.WriteLine("5) Eliminar registro de una asignatura (por índice)");
                Console.WriteLine("6) Reiniciar todo");
                Console.WriteLine("0) Salir");
                Console.Write("\nOpción: ");

                switch (Console.ReadLine())
                {
                    case "1": AgregarRegistro(); Pausa(); break;
                    case "2": MostrarResumenPorAsignatura(); Pausa(); break;
                    case "3": MostrarPromediosPorCorteGlobal(); Pausa(); break;
                    case "4": MostrarOrdenadasGlobales(); Pausa(); break;
                    case "5": EliminarRegistroPorAsignatura(); Pausa(); break;
                    case "6":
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
                    case "0": Info("Saliendo..."); return;
                    default: Error("Opción inválida."); Pausa(); break;
                }
            }
        }

        // ====== Registro ======

        private static void AgregarRegistro()
        {
            Console.Clear();
            Encabezado("Agregar registro (asignatura → C1, C2, C3)", COLOR_MENU);

            string asignatura = LeerNombre("Nombre de la asignatura: ");
            Console.WriteLine();

            double c1 = LeerNota("Corte 1 (0–100): ");
            double c2 = LeerNota("Corte 2 (0–100): ");
            double c3 = LeerNota("Corte 3 (0–100): ");

            if (!Datos.ContainsKey(asignatura))
                Datos[asignatura] = new List<double[]>();

            Datos[asignatura].Add(new[] { c1, c2, c3 });
            Ok($"Guardado: {asignatura} (C1={c1:F2}, C2={c2:F2}, C3={c3:F2})");
        }

        // ====== Borrado de registros ======

        private static void EliminarRegistroPorAsignatura()
        {
            Console.Clear();
            Encabezado("Eliminar registro por asignatura", COLOR_MENU);

            if (!Datos.Any())
            {
                Info("No hay asignaturas registradas.");
                return;
            }

            string asignatura = LeerNombre("Nombre de la asignatura: ");
            if (!Datos.ContainsKey(asignatura) || Datos[asignatura].Count == 0)
            {
                Info($"La asignatura '{asignatura}' no existe o no tiene registros.");
                return;
            }

            // Mostrar la tabla para que el usuario vea los índices
            var filas = new List<string[]>();
            int i = 1;
            foreach (var reg in Datos[asignatura])
            {
                filas.Add(new[]
                {
                    i.ToString("D2"),
                    asignatura,
                    reg[0].ToString("F2", CultureInfo.InvariantCulture),
                    reg[1].ToString("F2", CultureInfo.InvariantCulture),
                    reg[2].ToString("F2", CultureInfo.InvariantCulture),
                    reg.Average().ToString("F2", CultureInfo.InvariantCulture)
                });
                i++;
            }

            RenderTabla(
                $"Asignatura: {asignatura} — Registros",
                new[] { "#", "Asignatura", "C1", "C2", "C3", "Promedio" },
                filas
            );

            int idx = LeerIndice("Número de registro a eliminar (#): ", 1, Datos[asignatura].Count) - 1;

            var regSel = Datos[asignatura][idx];
            Info($"Seleccionado: #{idx + 1} → {asignatura} (C1={regSel[0]:F2}, C2={regSel[1]:F2}, C3={regSel[2]:F2})");

            if (!Confirmar("¿Eliminar este registro? (S/N): "))
            {
                Info("Operación cancelada.");
                return;
            }

            Datos[asignatura].RemoveAt(idx);
            Ok("Registro eliminado.");

            if (Datos[asignatura].Count == 0)
            {
                Info($"La asignatura '{asignatura}' quedó sin registros.");
                if (Confirmar($"¿También deseas eliminar la asignatura '{asignatura}'? (S/N): "))
                {
                    Datos.Remove(asignatura);
                    Ok($"Asignatura '{asignatura}' eliminada por completo.");
                }
                else
                {
                    Info("La asignatura se mantiene sin registros.");
                }
            }
        }

        // ====== Resúmenes ======

        private static void MostrarResumenPorAsignatura()
        {
            Console.Clear();
            Encabezado("Resumen por asignatura (tabla con promedios)", COLOR_RESUMEN);

            if (!Datos.Any()) { Info("No hay asignaturas registradas."); return; }

            foreach (var (asignatura, registros) in Datos)
            {
                Console.WriteLine();
                if (registros.Count == 0)
                {
                    Info($"> {asignatura} (sin registros)");
                    continue;
                }

                var filas = new List<string[]>();
                var acumulado = new List<double>();
                double maxG = double.MinValue, minG = double.MaxValue;

                int i = 1;
                foreach (var cortes in registros)
                {
                    double prom = cortes.Average();
                    acumulado.AddRange(cortes);
                    maxG = Math.Max(maxG, cortes.Max());
                    minG = Math.Min(minG, cortes.Min());

                    filas.Add(new[]
                    {
                        i.ToString("D2"),
                        asignatura,
                        cortes[0].ToString("F2", CultureInfo.InvariantCulture),
                        cortes[1].ToString("F2", CultureInfo.InvariantCulture),
                        cortes[2].ToString("F2", CultureInfo.InvariantCulture),
                        prom.ToString("F2", CultureInfo.InvariantCulture)
                    });
                    i++;
                }

                RenderTabla(
                    $"Asignatura: {asignatura} — Registros",
                    new[] { "#", "Asignatura", "C1", "C2", "C3", "Promedio" },
                    filas
                );

                if (acumulado.Count > 0)
                {
                    var promG = acumulado.Average().ToString("F2", CultureInfo.InvariantCulture);
                    Console.WriteLine($"Promedio general de {asignatura}: {promG} | Mayor: {maxG:F2} | Menor: {minG:F2}\n");
                }
            }
        }

        // Promedios por corte globales (considera todos los registros de todas las asignaturas)
        private static void MostrarPromediosPorCorteGlobal()
        {
            Console.Clear();
            Encabezado("Promedios por corte globales (C1/C2/C3)", COLOR_PROMEDIO);

            if (!Datos.Any() || Datos.All(kv => kv.Value.Count == 0))
            {
                Info("No hay registros para calcular promedios globales.");
                return;
            }

            var c1s = new List<double>(); var c2s = new List<double>(); var c3s = new List<double>();

            foreach (var (_, registros) in Datos)
            {
                foreach (var cortes in registros)
                {
                    if (cortes.Length == 3)
                    {
                        c1s.Add(cortes[0]); c2s.Add(cortes[1]); c3s.Add(cortes[2]);
                    }
                }
            }

            var filas = new List<string[]>
            {
                new[] { "Global", "C1", c1s.Count.ToString(), (c1s.Count>0? c1s.Average().ToString("F2", CultureInfo.InvariantCulture): "—") },
                new[] { "Global", "C2", c2s.Count.ToString(), (c2s.Count>0? c2s.Average().ToString("F2", CultureInfo.InvariantCulture): "—") },
                new[] { "Global", "C3", c3s.Count.ToString(), (c3s.Count>0? c3s.Average().ToString("F2", CultureInfo.InvariantCulture): "—") },
            };

            RenderTabla(
                "Promedios por corte (global)",
                new[] { "Ámbito", "Corte", "Cantidad", "Promedio" },
                filas
            );
        }

        // Notas ordenadas globales (aplana todas las asignaturas y cortes)
        // Lambdas:
        //   SelectMany: transforma {Mat:[[85,90,95],[70,75,80]], His:[[...]]}
        //     en una lista plana de tuplas (Asignatura, Corte, Nota) por cada registro y corte.
        //   OrderBy: ordena la lista por la nota.
        private static void MostrarOrdenadasGlobales()
        {
            Console.Clear();
            Encabezado("Notas ordenadas (asc) globales", COLOR_ORDENADO);

            if (!Datos.Any() || Datos.All(kv => kv.Value.Count == 0))
            {
                Info("No hay registros para ordenar.");
                return;
            }

            var ordenadas = Datos
                .SelectMany(parAsign => parAsign.Value.SelectMany(registro =>
                    registro.Select((nota, idx) =>
                        (Asignatura: parAsign.Key, Corte: idx + 1, Nota: nota))))
                .OrderBy(x => x.Nota)
                .ToList();

            var filas = new List<string[]>();
            int i = 1;
            foreach (var it in ordenadas)
            {
                filas.Add(new[]
                {
                    i.ToString("D2"),
                    it.Asignatura,
                    $"C{it.Corte}",
                    it.Nota.ToString("F2", CultureInfo.InvariantCulture)
                });
                i++;
            }

            RenderTabla(
                "Notas ordenadas (global)",
                new[] { "#", "Asignatura", "Corte", "Nota" },
                filas
            );
        }

        // ====== Entrada / validación ======

        // Lee un nombre (asignatura). No permite vacío ni números.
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

        // Lee una nota entre 0 y 100. Acepta decimales y redondea a 2 decimales.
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

        // Lee un índice # en [min..max]
        private static int LeerIndice(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                var txt = Console.ReadLine();
                if (int.TryParse(txt, out int n) && n >= min && n <= max)
                    return n;

                Error($"Índice inválido. Debe estar entre {min} y {max}.");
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
