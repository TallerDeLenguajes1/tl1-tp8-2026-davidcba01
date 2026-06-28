// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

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