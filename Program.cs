using System;

namespace ComunidadEducativa
{
    // Clase base
    public class MiembroDeLaComunidad
    {
        public string Nombre { get; set; } = string.Empty;
        public int Id { get; set; }

        public virtual void MostrarInfo()
        {
            Console.WriteLine($"Miembro de la comunidad: {Nombre}");
        }
    }

    // Subclase de MiembroDeLaComunidad
    public class Empleado : MiembroDeLaComunidad
    {
        public string Cargo { get; set; } = string.Empty;

        public override void MostrarInfo()
        {
            Console.WriteLine($"Empleado: {Nombre} - Cargo: {Cargo}");
        }
    }

    public class Estudiante : MiembroDeLaComunidad
    {
        public string Carrera { get; set; } = string.Empty;

        public override void MostrarInfo()
        {
            Console.WriteLine($"Estudiante: {Nombre} - Carrera: {Carrera}");
        }
    }

    public class ExAlumno : MiembroDeLaComunidad
    {
        public int AñoEgreso { get; set; }

        public override void MostrarInfo()
        {
            Console.WriteLine($"Exalumno: {Nombre} - Año de egreso: {AñoEgreso}");
        }
    }

    // Subclases de Empleado
    public class Docente : Empleado
    {
        public string Materia { get; set; } = string.Empty;

        public override void MostrarInfo()
        {
            Console.WriteLine($"Docente: {Nombre} - Materia: {Materia}");
        }
    }

    public class Administrativo : Empleado
    {
        public string Departamento { get; set; } = string.Empty;

        public override void MostrarInfo()
        {
            Console.WriteLine($"Administrativo: {Nombre} - Departamento: {Departamento}");
        }
    }

    // Subclases de Docente
    public class Administrador : Docente
    {
        public string AreaResponsable { get; set; } = string.Empty;

        public override void MostrarInfo()
        {
            Console.WriteLine($"Administrador: {Nombre} - Área Responsable: {AreaResponsable}");
        }
    }

    public class Maestro : Docente
    {
        public int AñosExperiencia { get; set; }

        public override void MostrarInfo()
        {
            Console.WriteLine($"Maestro: {Nombre} - Materia: {Materia} - Experiencia: {AñosExperiencia} años");
        }
    }

    // Programa principal
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Comunidad Educativa ===\n");

            Maestro maestro = new Maestro()
            {
                Nombre = "Carlos Pérez",
                Id = 1,
                Cargo = "Profesor de Matemáticas",
                Materia = "Álgebra",
                AñosExperiencia = 8
            };

            Administrativo administrativo = new Administrativo()
            {
                Nombre = "Laura Gómez",
                Id = 2,
                Cargo = "Secretaria",
                Departamento = "Recursos Humanos"
            };

            Estudiante estudiante = new Estudiante()
            {
                Nombre = "Ana Torres",
                Id = 3,
                Carrera = "Desarrollo de Software"
            };

            ExAlumno exAlumno = new ExAlumno()
            {
                Nombre = "José Ramírez",
                Id = 4,
                AñoEgreso = 2020
            };

            // Mostrar información
            maestro.MostrarInfo();
            administrativo.MostrarInfo();
            estudiante.MostrarInfo();
            exAlumno.MostrarInfo();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}

