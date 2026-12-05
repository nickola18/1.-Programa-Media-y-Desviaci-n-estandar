using System;
using System.IO;
using System.Text;

namespace ContadorLOCPSP
{
    /// <summary>
    /// Cuenta las líneas lógicas de código (LOC) de un archivo fuente C#
    /// según el estándar de conteo definido en la sección 3.
    /// </summary>
    public static class ContadorLOC
    {
        /// <summary>
        /// Elimina comentarios y contenido de literales de texto
        /// para que no afecten el conteo de LOC.
        /// </summary>
        public static string LimpiarCodigo(string codigo)
        {
            StringBuilder limpio = new StringBuilder();
            int i = 0;

            while (i < codigo.Length)
            {
                char c = codigo[i];
                char siguiente = (i + 1 < codigo.Length) ? codigo[i + 1] : ' ';

                if (c == '/' && siguiente == '/')
                {
                    // Comentario de línea (// y ///)
                    while (i < codigo.Length && codigo[i] != '\n')
                    {
                        i++;
                    }
                }
                else if (c == '/' && siguiente == '*')
                {
                    // Comentario de bloque
                    i += 2;
                    while (i + 1 < codigo.Length &&
                           !(codigo[i] == '*' && codigo[i + 1] == '/'))
                    {
                        i++;
                    }
                    i += 2;
                }
                else if (c == '"' || c == '\'')
                {
                    // Literal de texto o de carácter: se conservan solo las comillas
                    char comilla = c;
                    limpio.Append(comilla);
                    i++;
                    while (i < codigo.Length && codigo[i] != comilla)
                    {
                        if (codigo[i] == '\\')
                        {
                            i++;
                        }
                        i++;
                    }
                    limpio.Append(comilla);
                    i++;
                }
                else
                {
                    limpio.Append(c);
                    i++;
                }
            }

            return limpio.ToString();
        }

        /// <summary>
        /// Cuenta las LOC lógicas: cada sentencia terminada en ';' y cada
        /// encabezado de bloque (namespace, clase, método, if, for, etc.).
        /// </summary>
        public static int Contar(string codigo)
        {
            if (codigo == null)
            {
                throw new ArgumentException("El código fuente no puede ser nulo.");
            }

            string texto = LimpiarCodigo(codigo);
            StringBuilder encabezado = new StringBuilder();
            int total = 0;
            int profundidadParentesis = 0;
            int profundidadInicializador = 0;

            foreach (char c in texto)
            {
                if (c == '(')
                {
                    profundidadParentesis++;
                    encabezado.Append(c);
                    continue;
                }

                if (c == ')')
                {
                    profundidadParentesis--;
                    encabezado.Append(c);
                    continue;
                }

                if (profundidadParentesis > 0)
                {
                    continue;
                }

                if (c == ';')
                {
                    total++;
                    encabezado.Clear();
                }
                else if (c == '{')
                {
                    string textoEncabezado = encabezado.ToString();
                    bool esInicializador = textoEncabezado.Contains("=") ||
                                           textoEncabezado.Contains("new ");

                    if (esInicializador)
                    {
                        profundidadInicializador++;
                    }
                    else
                    {
                        if (textoEncabezado.Trim().Length > 0)
                        {
                            total++;
                        }
                        encabezado.Clear();
                    }
                }
                else if (c == '}')
                {
                    if (profundidadInicializador > 0)
                    {
                        profundidadInicializador--;
                    }
                    else
                    {
                        encabezado.Clear();
                    }
                }
                else
                {
                    encabezado.Append(c);
                }
            }

            return total;
        }

        /// <summary>
        /// Cuenta las líneas físicas del archivo (incluye vacías y comentarios).
        /// </summary>
        public static int ContarLineasFisicas(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
            {
                return 0;
            }
            return codigo.TrimEnd('\r', '\n').Split('\n').Length;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Programa PSP 0.1: Contador de LOC ===");

            string ruta = (args.Length > 0) ? args[0] : PedirRuta();

            try
            {
                if (!File.Exists(ruta))
                {
                    throw new FileNotFoundException("No se encontró el archivo: " + ruta);
                }

                string codigo = File.ReadAllText(ruta);
                int fisicas = ContadorLOC.ContarLineasFisicas(codigo);
                int logicas = ContadorLOC.Contar(codigo);

                Console.WriteLine($"\nArchivo analizado: {Path.GetFileName(ruta)}");
                Console.WriteLine($"Líneas físicas: {fisicas}");
                Console.WriteLine($"LOC lógicas: {logicas}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en el conteo: {ex.Message}");
            }
        }

        static string PedirRuta()
        {
            Console.Write("Ingrese la ruta del archivo fuente: ");
            return Console.ReadLine();
        }
    }
}
