using System;

// ========================================
// CLASE PROGRAM (PRINCIPAL)
// ========================================
class Program
{
    static void Main(string[] args)
    {
        Estudiante estudiante = new Estudiante();
        int opcion = 0;
        bool salir = false;

        Console.WriteLine("╔═══════════════════════════════════════════╗");
        Console.WriteLine("║   SISTEMA GESTOR DE ESTUDIANTES           ║");
        Console.WriteLine("╚═══════════════════════════════════════════╝");

        do
        {
            MostrarMenu();

            try
            {
                Console.Write("Seleccione una opción: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out opcion))
                {
                    Console.Clear();

                    switch (opcion)
                    {
                        case 1:
                            estudiante.RegistrarDatos();
                            Utilidades.Pausar();
                            break;

                        case 2:
                            estudiante.MostrarResumen();

                            // Demostración del método internal
                            if (estudiante.TieneDatosRegistrados())
                            {
                                string mat = estudiante.ObtenerMatricula();
                                Console.WriteLine($"\n[INFO] Matrícula obtenida: {mat}");
                            }

                            Utilidades.Pausar();
                            break;

                        case 3:
                            if (estudiante.TieneDatosRegistrados())
                            {
                                double promedio = estudiante.CalcularPromedio();
                                Console.WriteLine($"\n📊 El promedio del estudiante es: {promedio:F2}");

                                // Demostración de sobrecarga de métodos
                                Utilidades.MostrarMensaje("Cálculo completado");
                            }
                            else
                            {
                                Utilidades.MostrarMensaje("No hay estudiante registrado", 2);
                            }

                            Utilidades.Pausar();
                            break;

                        case 4:
                            Console.WriteLine("\n👋 Gracias por usar el sistema. ¡Hasta pronto!");
                            salir = true;
                            break;

                        default:
                            Console.WriteLine("\n❌ Opción inválida. Intente nuevamente.");
                            Utilidades.Pausar();
                            break;
                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("\n❌ Error: Debe ingresar un número.");
                    Utilidades.Pausar();
                }
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"\n❌ Error inesperado: {ex.Message}");
                Utilidades.Pausar();
            }

            Console.Clear();

        } while (!salir);
    }

    // Método estático privado: Muestra el menú principal
    private static void MostrarMenu()
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════╗");
        Console.WriteLine("║              MENÚ PRINCIPAL               ║");
        Console.WriteLine("╠═══════════════════════════════════════════╣");
        Console.WriteLine("║  1. Registrar estudiante                  ║");
        Console.WriteLine("║  2. Mostrar resumen del estudiante        ║");
        Console.WriteLine("║  3. Calcular promedio                     ║");
        Console.WriteLine("║  4. Salir                                 ║");
        Console.WriteLine("╚═══════════════════════════════════════════╝");
    }
}
