//Por: Camila Quispe Llimpe
using System;
using System.Net.Sockets;

class EscanerPuertos
{
    static void Main()
    {
        Console.WriteLine("+----------------------------+");
        Console.WriteLine("|     Escaner de Puertos     |");
        Console.WriteLine("+----------------------------+\n");
        Console.Write("Ingresa la IP que quiere escanear: ");
        string ip = Console.ReadLine() ?? "";

        if (!System.Net.IPAddress.TryParse(ip, out _))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nDirección IP inválida.");
            Console.ResetColor();
            return;
        }

        Console.WriteLine("\nEligue el tipo de escaneo:");
        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine("| 1 - Escaneo rápido (Puertos comunes)             |");
        Console.WriteLine("| 2 - Escaneo profundo (Todos los puertos - 65535) |");
        Console.WriteLine("+--------------------------------------------------+");

        Console.Write("\nElección: ");
        string eleccion = Console.ReadLine() ?? "";

        int[] escanearpuertos;
        
        if (eleccion == "1")
        {
            escanearpuertos = new int[] { 20, 21, 22, 23, 25, 53, 80, 110, 135, 139, 443, 445, 3389, 8080 };
        }
        else if (eleccion == "2")
        {
            escanearpuertos = new int[65535];
            for (int i = 0; i < escanearpuertos.Length; i++)
                escanearpuertos[i] = i;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nEleccion inválida");
            Console.ResetColor();
            return;
        }

        Console.WriteLine("\nEscaneando puertos...\n");

        foreach (int puerto in escanearpuertos)
        {
            using (TcpClient cliente = new TcpClient())
            {
                try
                {
                    cliente.Connect(ip, puerto);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Puerto {puerto} esta ABIERTO");
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Puerto {puerto} esta CERRADO");
                }
                finally
                {
                    Console.ResetColor();
                }
            }
        }

        Console.WriteLine("\nEscaneo Completado.");
    }
}