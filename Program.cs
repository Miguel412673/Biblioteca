using System;
using System.IO;

// Clase Libros
public class Libros
{
    public string Codigo { get; set; }
    public string Autor { get; set; }
    public int Anio { get; set; }
    public string Titulo { get; set; }
    public int NumeroPaginas { get; set; }
    public string Editorial { get; set; }

    // Constructor vacío
    public Libros()
    {
        Codigo = "";
        Autor = "";
        Titulo = "";
        Editorial = "";
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Crear un arreglo para almacenar 5 libros
        Libros[] libros = new Libros[5];

        // Solicitar los datos de los libros
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"\n===== DATOS DEL LIBRO {i + 1} =====");

            Console.Write("Ingrese el código: ");
            string codigo = Console.ReadLine() ?? "";

            Console.Write("Ingrese el título: ");
            string titulo = Console.ReadLine() ?? "";

            Console.Write("Ingrese el autor: ");
            string autor = Console.ReadLine() ?? "";

            int anio;

            while (true)
            {
                Console.Write("Ingrese el año: ");

                if (int.TryParse(Console.ReadLine(), out anio))
                    break;

                Console.WriteLine("Error: debe introducir un número entero.");
            }

            Console.Write("Ingrese la editorial: ");
            string editorial = Console.ReadLine() ?? "";

            int numeroPaginas;

            while (true)
            {
                Console.Write("Ingrese el número de páginas: ");

                if (int.TryParse(Console.ReadLine(), out numeroPaginas))
                    break;

                Console.WriteLine("Error: debe introducir un número entero.");
            }

            // Crear y almacenar el objeto
            libros[i] = new Libros
            {
                Codigo = codigo,
                Titulo = titulo,
                Autor = autor,
                Anio = anio,
                Editorial = editorial,
                NumeroPaginas = numeroPaginas
            };
        }

        Console.WriteLine("\n¡Los 5 libros fueron registrados correctamente!");

        // Mostrar los datos de los libros
        Console.WriteLine("\n===== LISTA DE LIBROS REGISTRADOS =====");

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"\n===== LIBRO {i + 1} =====");
            Console.WriteLine("Código: " + libros[i].Codigo);
            Console.WriteLine("Título: " + libros[i].Titulo);
            Console.WriteLine("Autor: " + libros[i].Autor);
            Console.WriteLine("Año: " + libros[i].Anio);
            Console.WriteLine("Editorial: " + libros[i].Editorial);
            Console.WriteLine("Número de páginas: " + libros[i].NumeroPaginas);
        }

        // Guardar los datos en un archivo de texto
        string ruta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "Libros.txt"
        );

        using (StreamWriter escritor = new StreamWriter(ruta))
        {
            for (int i = 0; i < 5; i++)
            {
                escritor.WriteLine($"===== LIBRO {i + 1} =====");
                escritor.WriteLine("Código: " + libros[i].Codigo);
                escritor.WriteLine("Título: " + libros[i].Titulo);
                escritor.WriteLine("Autor: " + libros[i].Autor);
                escritor.WriteLine("Año: " + libros[i].Anio);
                escritor.WriteLine("Editorial: " + libros[i].Editorial);
                escritor.WriteLine("Número de páginas: " + libros[i].NumeroPaginas);
                escritor.WriteLine("--------------------------------");
            }
        }

        Console.WriteLine("\n¡Archivo creado correctamente!");
        Console.WriteLine("Ubicación del archivo: " + ruta);

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}