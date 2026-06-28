using EspacioTarea;

// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

// 2. Cree aleatoriamente N tareas y guardelas en una lista dedicada a tareas 
// pendientes (por ejemplo, List<Tarea> tareasPendientes).

List<Tarea> tareasPendientes = new List<Tarea>();
List<Tarea> tareasRealizadas = new List<Tarea>();

Random random = new Random();

int cantidadTareas;
bool esNumero;

do
{
    Console.Write("Ingrese la cantidad de tareas: ");

    string entrada = Console.ReadLine();
    esNumero = int.TryParse(entrada, out cantidadTareas);
} while (!esNumero);

string[] descripciones =
{
    "Estudiar",
    "Comprar",
    "Limpiar",
    "Programar",
    "Leer",
    "Hacer ejercicio",
    "Enviar informe",
    "Preparar examen"
};

for (int i = 0; i < cantidadTareas; i++)
{
    int id = i + 1;

    int indice = random.Next(descripciones.Length); // Elegimos una tarea segun el tamaño del arreglo
    string descripcion = descripciones[indice];

    int duracion = random.Next(10, 101);

    Tarea nuevaTarea = new Tarea(id, descripcion, duracion);

    tareasPendientes.Add(nuevaTarea);
}

foreach (Tarea tarea in tareasPendientes)
{
    Console.WriteLine($"\nID: {tarea.TareaID}");
    Console.WriteLine($"Descripción: {tarea.Descripcion}");
    Console.WriteLine($"Duración: {tarea.Duracion}");
}


// 6. Diseña un menú principal que permita al usuario acceder a cada una de las 
// funcionalidades descritas.
// La interacción debe ser intuitiva (ej. "Presione 1 para...", "Ingrese el ID de la 
// tarea:", etc.).

int opcion;
bool opcionValida;

do
{
    Console.WriteLine("\n========== MENU ==========");
    Console.WriteLine("1 - Mover tarea a realizadas");
    Console.WriteLine("2 - Buscar tarea pendiente");
    Console.WriteLine("3 - Mostrar todas las tareas");
    Console.WriteLine("0 - Salir");

    do
    {
        Console.Write("Ingrese una opción Válida: ");

        string entrada = Console.ReadLine();
        opcionValida = int.TryParse(entrada, out opcion);
    } while (!opcionValida);


    switch (opcion)
    {
        case 1:
            Tarea.MoverTareas(tareasPendientes, tareasRealizadas);
            break;

        case 2:
            Tarea.BuscarTarea(tareasPendientes);
            break;

        case 3:
            Tarea.MostrarTareas(tareasPendientes, tareasRealizadas);
            break;

        case 0:
            Console.WriteLine("Saliendo...");
            break;

        default:
            Console.WriteLine("Opción incorrecta.");
            break;
    }

} while (opcion != 0);