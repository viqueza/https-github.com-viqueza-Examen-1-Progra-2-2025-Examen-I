using System;
using System.Text;
public struct Libro
{
    public int Id;          // Identificador único del libro
    public string Titulo;
    public string Autor;
    public bool Prestado;   // Estado: true si está prestado, false si está disponible
}

// Registro de préstamo
public struct RegistroPrestamo
{
    public int IdRegistro;  // Identificador del registro de préstamo
    public int IdLibro;     // Referencia al ID del libro
    public string NombreUsuario; // Nombre de la persona que presta el libro
    public bool Devuelto;   // Estado: true si fue devuelto, false si está activo
}
public class ProgramaBiblioteca
{
    // Catálogo de Libros (Vector Libro)
    private static Libro[] catalogoLibros = new Libro[100]; // Tamaño máximo: 100 libros
    private static int contadorLibros = 0; // Contador de libros almacenados

    // Matriz de Operaciones/Registros 
    private static RegistroPrestamo[] registrosPrestamos = new RegistroPrestamo[200]; // Tamaño máximo: 200 registros
    private static int contadorRegistros = 0; // Contador de registros de préstamos

    public static void Main(string[] args)
    {
        bool salir = false;
        while (!salir)
        {
            MostrarMenuPrincipal();
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    AgregarLibro();
                    break;
                case "2":
                    BuscarLibroPorTitulo();
                    break;
                case "3":
                    MostrarCatalogo();
                    break;
                case "4":
                    RealizarPrestamo();
                    break;
                case "5":
                    RealizarDevolucion();
                    break;
                case "6":
                    MostrarRegistrosPrestamos();
                    break;
                case "0":
                    salir = true;
                    
                    break;
                default:
                    Console.WriteLine("\nOpción no válida. Inténtelo de nuevo.");
                    break;
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

    private static void MostrarMenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("---------------------------------------------");
        Console.WriteLine("        SISTEMA DE GESTIÓN DE BIBLIOTECA");
        Console.WriteLine("---------------------------------------------");
        Console.WriteLine("1. Agregar Nuevo Libro al Catálogo");
        Console.WriteLine("2. Buscar Libro por Título");
        Console.WriteLine("3. Mostrar Catálogo de Libros");
        Console.WriteLine("4. Realizar Préstamo de Libro");
        Console.WriteLine("5. Registrar Devolución de Libro");
        Console.WriteLine("6. Mostrar Registros de Préstamos");
        Console.WriteLine("0. Salir");
        Console.WriteLine("---------------------------------------------");
        Console.Write("Seleccione una opción: ");
    }

    // AGREGAR LIBRO
    private static void AgregarLibro()
    {
        if (contadorLibros >= catalogoLibros.Length)
        {
            Console.WriteLine("\n[ERROR] El catálogo de libros está lleno (límite: " + catalogoLibros.Length + ").");
            return;
        }

        Console.WriteLine("\n--- Agregar Nuevo Libro ---");
        Libro nuevoLibro = new Libro(); // Inicializa 

        // Asignar el nuevo ID de manera incremental
        nuevoLibro.Id = contadorLibros + 1;

        Console.Write("Título: ");
        nuevoLibro.Titulo = Console.ReadLine();
        Console.Write("Autor: ");
        nuevoLibro.Autor = Console.ReadLine();
        nuevoLibro.Prestado = false; //  el libro está disponible

        // Almacenar la estructura en el vector y actualizar el contador
        catalogoLibros[contadorLibros] = nuevoLibro;
        contadorLibros++;

        Console.WriteLine("\n[ÉXITO] Libro agregado correctamente. ID: " + nuevoLibro.Id);
    }

    // BUSCAR LIBRO POR TÍTULO
    private static void BuscarLibroPorTitulo()
    {
        Console.Write("\nIngrese el título (o parte del título) a buscar: ");
        string busqueda = Console.ReadLine().ToLower();
        bool encontrado = false;

        Console.WriteLine("\n--- Resultados de la Búsqueda ---");
        for (int i = 0; i < contadorLibros; i++)
        {
            if (catalogoLibros[i].Titulo.ToLower().Contains(busqueda))
            {
                MostrarDetalleLibro(catalogoLibros[i]);
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontraron libros con ese título.");
        }
    }

    // Muestra detalles del libro
    private static void MostrarDetalleLibro(Libro libro)
    {
        string estado = libro.Prestado ? "PRESTADO" : "DISPONIBLE";
        Console.WriteLine($"ID: {libro.Id}, Título: {libro.Titulo}, Autor: {libro.Autor}, Estado: {estado}");
    }

    // MOSTRAR TODO EL CATÁLOGO
    private static void MostrarCatalogo()
    {
        Console.WriteLine("\n--- Catálogo Completo de Libros ({0} libros) ---", contadorLibros);
        if (contadorLibros == 0)
        {
            Console.WriteLine("El catálogo está vacío.");
            return;
        }

        for (int i = 0; i < contadorLibros; i++)
        {
            MostrarDetalleLibro(catalogoLibros[i]);
        }
    }

    // REALIZAR PRÉSTAMO
    private static void RealizarPrestamo()
    {
        Console.Write("\nIngrese el ID del libro a prestar: ");
        if (!int.TryParse(Console.ReadLine(), out int idLibro))
        {
            Console.WriteLine("[ERROR] ID no válido.");
            return;
        }

        // Buscar el libro en el catálogo
        int indiceLibro = BuscarLibroPorId(idLibro);

        if (indiceLibro == -1)
        {
            Console.WriteLine("[ERROR] Libro no encontrado.");
            return;
        }

        // Verificar si ya está prestado 
        Libro libroActualizado = catalogoLibros[indiceLibro]; 

        if (libroActualizado.Prestado)
        {
            Console.WriteLine($"[ERROR] El libro '{libroActualizado.Titulo}' ya está prestado.");
            return;
        }

        // Si el registro de préstamos está lleno
        if (contadorRegistros >= registrosPrestamos.Length)
        {
            Console.WriteLine("\n[ERROR] El registro de préstamos está lleno (límite: " + registrosPrestamos.Length + ").");
            return;
        }

        Console.Write("Ingrese el nombre del usuario que presta el libro: ");
        string nombreUsuario = Console.ReadLine();

        // Actualiza el estado del libro
        libroActualizado.Prestado = true;
        catalogoLibros[indiceLibro] = libroActualizado; 

        // Creaa el registro de préstamo
        RegistroPrestamo nuevoRegistro = new RegistroPrestamo();
        nuevoRegistro.IdRegistro = contadorRegistros + 1;
        nuevoRegistro.IdLibro = idLibro;
        nuevoRegistro.NombreUsuario = nombreUsuario;
        nuevoRegistro.Devuelto = false;

        // Almacena el registro en el vector y actualizar el contador
        registrosPrestamos[contadorRegistros] = nuevoRegistro;
        contadorRegistros++;

        Console.WriteLine($"\n[ÉXITO] Préstamo realizado: '{libroActualizado.Titulo}' a '{nombreUsuario}'.");
        Console.WriteLine($"Registro ID: {nuevoRegistro.IdRegistro}");
    }

    // REGISTRA DEVOLUCIÓN
    private static void RealizarDevolucion()
    {
        Console.Write("\nIngrese el ID del libro que se devuelve: ");
        if (!int.TryParse(Console.ReadLine(), out int idLibro))
        {
            Console.WriteLine("[ERROR] ID no válido.");
            return;
        }

        // Buscar el libro en el catálogo
        int indiceLibro = BuscarLibroPorId(idLibro);
        if (indiceLibro == -1)
        {
            Console.WriteLine("[ERROR] Libro no encontrado.");
            return;
        }

        Libro libroActualizado = catalogoLibros[indiceLibro]; // Copia de la struct
        if (!libroActualizado.Prestado)
        {
            Console.WriteLine($"[ERROR] El libro '{libroActualizado.Titulo}' no estaba prestado.");
            return;
        }

        // 2. Actualizar el estado del libro
        libroActualizado.Prestado = false;
        catalogoLibros[indiceLibro] = libroActualizado; // Asignar la struct modificada de vuelta

        // 3. Buscar el registro de préstamo activo y marcarlo como devuelto
        bool registroActualizado = false;
        for (int i = contadorRegistros - 1; i >= 0; i--) // Buscar desde el registro más reciente
        {
            RegistroPrestamo registro = registrosPrestamos[i]; // Copia de la struct

            // Si coincide el libro Y el préstamo está activo
            if (registro.IdLibro == idLibro && registro.Devuelto == false)
            {
                registro.Devuelto = true; // Modificar la copia
                registrosPrestamos[i] = registro; // Asignar la struct modificada de vuelta
                registroActualizado = true;
                Console.WriteLine($"\n[ÉXITO] Devolución registrada para el libro '{libroActualizado.Titulo}'.");
                Console.WriteLine($"Registro de Préstamo ID: {registro.IdRegistro} marcado como devuelto.");
                break; // Se asume que solo hay un préstamo activo por libro
            }
        }

        if (!registroActualizado)
        {
            // Esto no debería pasar si el estado del libro es 'Prestado'
            Console.WriteLine("\n[ADVERTENCIA] El libro se marcó como DISPONIBLE, pero no se encontró un registro de préstamo activo.");
        }
    }

    // MOSTRAR REGISTROS DE PRÉSTAMOS
    private static void MostrarRegistrosPrestamos()
    {
        Console.WriteLine("\n--- Matriz de Registros de Préstamos ({0} registros) ---", contadorRegistros);
        if (contadorRegistros == 0)
        {
            Console.WriteLine("No hay registros de préstamos.");
            return;
        }

        Console.WriteLine("ID Reg. | ID Libro | Título del Libro | Usuario | Estado");
        Console.WriteLine("-----------------------------------------------------------------");

        for (int i = 0; i < contadorRegistros; i++)
        {
            RegistroPrestamo registro = registrosPrestamos[i];

            // Buscar el título del libro (función auxiliar)
            string tituloLibro = ObtenerTituloLibro(registro.IdLibro);
            string estado = registro.Devuelto ? "DEVUELTO" : "ACTIVO";

            Console.WriteLine($"{registro.IdRegistro,-7} | {registro.IdLibro,-8} | {tituloLibro,-16} | {registro.NombreUsuario,-7} | {estado}");
        }
    }

    
    // Busca el índice de un libro en el vector por su ID.
    // Retorna el índice (0 a contadorLibros-1) o -1 si no lo encuentra.
    private static int BuscarLibroPorId(int id)
    {
        for (int i = 0; i < contadorLibros; i++)
        {
            if (catalogoLibros[i].Id == id)
            {
                return i;
            }
        }
        return -1;
    }

    // Obtiene el título de un libro por su ID.
    // Retorna el título o "[Desconocido]" si no lo encuentra.
    private static string ObtenerTituloLibro(int id)
    {
        int indice = BuscarLibroPorId(id);
        if (indice != -1)
        {
            return catalogoLibros[indice].Titulo;
        }
        return "[Desconocido]";
    }
}