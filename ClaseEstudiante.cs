using System;

// ========================================
// CLASE ESTUDIANTE
// ========================================
public class Estudiante
{
    // Atributos privados (campos)
    private string nombre;
    private string matricula;
    private double nota1;
    private double nota2;
    private double nota3;

    // Constructor
    public Estudiante()
    {
        nombre = "";
        matricula = "";
        nota1 = 0;
        nota2 = 0;
        nota3 = 0;
    }

    // Método público: Registra los datos del estudiante
    public void RegistrarDatos()
    {
        Console.WriteLine("\n=== REGISTRO DE ESTUDIANTE ===");

        nombre = Utilidades.LeerTexto("Ingrese el nombre del estudiante: ");
        matricula = Utilidades.LeerTexto("Ingrese la matrícula: ");

        // Registrar las tres notas con validación
        bool notaValida = false;
        do
        {
            nota1 = Utilidades.LeerNota("Ingrese la nota 1 (0-100): ");
            if (ValidarNota(nota1))
            {
                notaValida = true;
            }
            else
            {
                Console.WriteLine("❌ Nota inválida. Debe estar entre 0 y 100.");
            }
        } while (!notaValida);

        notaValida = false;
        do
        {
            nota2 = Utilidades.LeerNota("Ingrese la nota 2 (0-100): ");
            if (ValidarNota(nota2))
            {
                notaValida = true;
            }
            else
            {
                Console.WriteLine("❌ Nota inválida. Debe estar entre 0 y 100.");
            }
        } while (!notaValida);

        notaValida = false;
        do
        {
            nota3 = Utilidades.LeerNota("Ingrese la nota 3 (0-100): ");
            if (ValidarNota(nota3))
            {
                notaValida = true;
            }
            else
            {
                Console.WriteLine("❌ Nota inválida. Debe estar entre 0 y 100.");
            }
        } while (!notaValida);

        Console.WriteLine("\n✅ Estudiante registrado exitosamente.");
    }

    // Método público: Calcula y retorna el promedio de las notas
    public double CalcularPromedio()
    {
        return (nota1 + nota2 + nota3) / 3.0;
    }

    // Método público: Muestra el resumen completo del estudiante
    public void MostrarResumen()
    {
        if (string.IsNullOrEmpty(nombre))
        {
            Console.WriteLine("\n❌ No hay estudiante registrado.");
            return;
        }

        double promedio = CalcularPromedio();
        string estatus = DeterminarEstatus(promedio);

        Console.WriteLine("\n╔════════════════════════════════════════╗");
        Console.WriteLine("║     RESUMEN DEL ESTUDIANTE             ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.WriteLine($"  Nombre:     {nombre}");
        Console.WriteLine($"  Matrícula:  {matricula}");
        Console.WriteLine($"  Nota 1:     {nota1:F2}");
        Console.WriteLine($"  Nota 2:     {nota2:F2}");
        Console.WriteLine($"  Nota 3:     {nota3:F2}");
        Console.WriteLine($"  ─────────────────────────────────────");
        Console.WriteLine($"  Promedio:   {promedio:F2}");
        Console.WriteLine($"  Estatus:    {estatus}");
        Console.WriteLine("╚════════════════════════════════════════╝");
    }

    // Método privado: Valida que una nota esté en el rango correcto
    private bool ValidarNota(double nota)
    {
        return nota >= 0 && nota <= 100;
    }

    // Método privado: Determina si el estudiante aprobó o reprobó
    private string DeterminarEstatus(double promedio)
    {
        if (promedio >= 70)
        {
            return "✅ APROBADO";
        }
        else
        {
            return "❌ REPROBADO";
        }
    }

    // Método internal: Retorna la matrícula (accesible dentro del ensamblado)
    internal string ObtenerMatricula()
    {
        return matricula;
    }

    // Método público adicional para verificar si hay datos registrados
    public bool TieneDatosRegistrados()
    {
        return !string.IsNullOrEmpty(nombre);
    }
}
