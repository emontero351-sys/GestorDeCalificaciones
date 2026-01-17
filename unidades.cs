using System;
// ========================================
// CLASE UTILIDADES
// ========================================
public static class Utilidades
{
    // Método público estático: Lee una nota y valida que sea numérica y válida
    public static double LeerNota(string mensaje)
    {
        double nota = 0;
        bool valido = false;

        do
        {
            Console.Write(mensaje);
            string input = Console.ReadLine();

            if (EsNumero(input))
            {
                nota = double.Parse(input);
                valido = true;
            }
            else
            {
                Console.WriteLine("❌ Error: Debe ingresar un número válido.");
            }
        } while (!valido);

        return nota;
    }

    // Método público estático: Lee un texto y no permite valores vacíos
    public static string LeerTexto(string mensaje)
    {
        string texto = "";
        bool valido = false;

        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                valido = true;
            }
            else
            {
                Console.WriteLine("❌ Error: No puede estar vacío.");
            }
        } while (!valido);

        return texto;
    }

    // Método privado estático: Valida si un texto es un número
    private static bool EsNumero(string texto)
    {
        double resultado;
        return double.TryParse(texto, out resultado);
    }

    // Método público estático: Muestra un mensaje (sobrecarga 1)
    public static void MostrarMensaje(string texto)
    {
        Console.WriteLine($"\n>>> {texto}");
    }

    // Método público estático: Muestra un mensaje varias veces (sobrecarga 2)
    public static void MostrarMensaje(string texto, int veces)
    {
        for (int i = 0; i < veces; i++)
        {
            Console.WriteLine($">>> {texto}");
        }
    }

    // Método público estático: Pausa el programa
    public static void Pausar()
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}