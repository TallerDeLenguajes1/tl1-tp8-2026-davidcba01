namespace EspacioTarea;

public class Tarea
{
    public int TareaID { get; set; }

    public string Descripcion { get; set; }

    public int Duracion { get; set; } // Validar que esté entre 10 y 100


    // Puedes añadir un constructor y métodos auxiliares si lo consideras necesario

    // Constructor
    public Tarea(int id, string descripcion, int duracion)
    {
        TareaID = id;
        Descripcion = descripcion;
        Duracion = duracion;
    }

    // Metodos

    // 3. Desarrolle una interfaz para mover las tareas pendientes a realizadas.
    // La lista de tareas realizadas (por ejemplo, List<Tarea> tareasRealizadas) 
    // inicialmente estará vacía.
    public static void MoverTareas(List<Tarea> tareasPendientes, List<Tarea> tareasRealizadas)
    {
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
    }


    // 4. Desarrolle una función para buscar tareas pendientes por descripción y 
    // mostrarla por consola.
    public static void BuscarTarea(List<Tarea> tareasPendientes)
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
    public static void MostrarTareas(List<Tarea> tareasPendientes, List<Tarea> tareasRealizadas)
    {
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
    }
}