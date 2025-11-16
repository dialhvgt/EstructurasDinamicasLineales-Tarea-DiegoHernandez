using System;
using System.Collections.Generic;

class Program
{
    static CircularPlaylist playlist = new CircularPlaylist();

    static void Main(string[] args)
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            DisplayMenu();
            string option = Console.ReadLine();
            switch (option)
            {
                case "1":
                    AddSong();
                    break;
                case "2":
                    RemoveSong();
                    break;
                case "3":
                    PlayNext();
                    break;
                case "4":
                    PlayPrevious();
                    break;
                case "5":
                    ShufflePlaylist();
                    break;
                case "6":
                    ExportToJson();
                    break;
                case "7":
                    ShowPlaylist();
                    break;
                case "8":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Presiona cualquier tecla para continuar.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("=== Playlist Circular ===");
        Console.WriteLine("1. Agregar canción");
        Console.WriteLine("2. Eliminar canción por ID");
        Console.WriteLine("3. Siguiente canción");
        Console.WriteLine("4. Canción anterior");
        Console.WriteLine("5. Mezclar playlist");
        Console.WriteLine("6. Exportar a JSON");
        Console.WriteLine("7. Mostrar playlist");
        Console.WriteLine("8. Salir");
        Console.Write("Selecciona una opción: ");
    }

    static void AddSong()
    {
        Console.Write("Título: ");
        string title = Console.ReadLine();
        Console.Write("Artista: ");
        string artist = Console.ReadLine();
        Console.Write("Duración en segundos: ");
        if (int.TryParse(Console.ReadLine(), out int duration))
        {
            Song song = new Song(title, artist, duration);
            playlist.AddLast(song);
            Console.WriteLine("Canción agregada. Presiona cualquier tecla para continuar.");
        }
        else
        {
            Console.WriteLine("Duración no válida. Presiona cualquier tecla para continuar.");
        }
        Console.ReadKey();
    }

    static void RemoveSong()
    {
        Console.Write("Ingresa el ID de la canción a eliminar: ");
        if (Guid.TryParse(Console.ReadLine(), out Guid id))
        {
            if (playlist.RemoveById(id))
            {
                Console.WriteLine("Canción eliminada. Presiona cualquier tecla para continuar.");
            }
            else
            {
                Console.WriteLine("No se encontró una canción con ese ID. Presiona cualquier tecla para continuar.");
            }
        }
        else
        {
            Console.WriteLine("ID no válido. Presiona cualquier tecla para continuar.");
        }
        Console.ReadKey();
    }

    static void PlayNext()
    {
        Song next = playlist.Next();
        if (next != null)
        {
            Console.WriteLine($"Reproduciendo: {next}");
        }
        else
        {
            Console.WriteLine("No hay canciones en la playlist.");
        }
        Console.WriteLine("Presiona cualquier tecla para continuar.");
        Console.ReadKey();
    }

    static void PlayPrevious()
    {
        Song prev = playlist.Prev();
        if (prev != null)
        {
            Console.WriteLine($"Reproduciendo: {prev}");
        }
        else
        {
            Console.WriteLine("No hay canciones en la playlist.");
        }
        Console.WriteLine("Presiona cualquier tecla para continuar.");
        Console.ReadKey();
    }

    static void ShufflePlaylist()
    {
        Console.Write("Ingresa una semilla para el shuffle (entero): ");
        if (int.TryParse(Console.ReadLine(), out int seed))
        {
            playlist.Shuffle(seed);
            Console.WriteLine("Playlist mezclada. Presiona cualquier tecla para continuar.");
        }
        else
        {
            Console.WriteLine("Semilla no válida. Presiona cualquier tecla para continuar.");
        }
        Console.ReadKey();
    }

    static void ExportToJson()
    {
        string json = playlist.ExportToJson();
        Console.WriteLine("JSON exportado:");
        Console.WriteLine(json);
        Console.WriteLine("Presiona cualquier tecla para continuar.");
        Console.ReadKey();
    }

    static void ShowPlaylist()
    {
        Console.WriteLine("=== Playlist ===");
        playlist.PrintPlaylist();
        Console.WriteLine("Presiona cualquier tecla para continuar.");
        Console.ReadKey();
    }
}