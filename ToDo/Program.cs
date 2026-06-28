// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

// 2. Cree aleatoriamente N tareas y guardelas en una lista dedicada a tareas 
// pendientes (por ejemplo, List<Tarea> tareasPendientes).

List<Tarea> tareasPendientes = new List<Tarea>();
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


// 3. Desarrolle una interfaz para mover las tareas pendientes a realizadas.
// La lista de tareas realizadas (por ejemplo, List<Tarea> tareasRealizadas) 
// inicialmente estará vacía.

List<Tarea> tareasRealizadas = new List<Tarea>();

int idBuscado;
bool esNumero1;

do
{
    do
    {
        Console.Write("\nIngrese el ID de la tarea realizada (0 para terminar): ");

        string entrada = Console.ReadLine();
        esNumero1 = int.TryParse(entrada, out idBuscado);
    } while (!esNumero1);


    Tarea tareaEncontrada = null;

    foreach (Tarea tarea in tareasPendientes)
    {
        if (tarea.TareaID == idBuscado)
        {
            tareaEncontrada = tarea;
        }
    }

    if (tareaEncontrada != null)
    {
        tareasRealizadas.Add(tareaEncontrada);
        tareasPendientes.Remove(tareaEncontrada);
    }
} while (idBuscado != 0);


// 4. Desarrolle una función para buscar tareas pendientes por descripción y 
// mostrarla por consola.

BuscarTarea(tareasPendientes);

static void BuscarTarea(List<Tarea> tareasPendientes)
{
    Console.Write("\nIngrese una descripción de tarea pendiente a buscar: ");
    string texto = Console.ReadLine();

    bool encontrada = false;

    foreach (Tarea tarea in tareasPendientes)
    {
        if (tarea.Descripcion.IndexOf(texto) != -1)
        {
            Console.WriteLine("\n===== TAREAS PENDIENTES =====");
            Console.WriteLine($"\nID: {tarea.TareaID}");
            Console.WriteLine($"Descripción: {tarea.Descripcion}");
            Console.WriteLine($"Duración: {tarea.Duracion}");

            encontrada = true;
        }
    }

    if (!encontrada)
    {
        Console.WriteLine("No se encontraron tareas.");
    }
}


// 5. Mostrar un listado de todas las tareas (pendientes y realizadas)

Console.WriteLine("\n===== LISTADO COMPLETO DE TAREAS =====");
Console.WriteLine("\n===== TAREAS PENDIENTES =====");

foreach (Tarea tarea in tareasPendientes)
{
    Console.WriteLine($"\nID: {tarea.TareaID}");
    Console.WriteLine($"Descripción: {tarea.Descripcion}");
    Console.WriteLine($"Duración: {tarea.Duracion}");
}

Console.WriteLine("\n===== TAREAS REALIZADAS =====");

foreach (Tarea tarea in tareasRealizadas)
{
    Console.WriteLine($"\nID: {tarea.TareaID}");
    Console.WriteLine($"Descripción: {tarea.Descripcion}");
    Console.WriteLine($"Duración: {tarea.Duracion}");
}