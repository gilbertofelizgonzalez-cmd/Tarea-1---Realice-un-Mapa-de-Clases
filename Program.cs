using System;
using ProyectoComunidad;

class Program
{
    static void Main()
    {
        Estudiante est = new Estudiante
        {
            Nombre = "Gilberto",
            Apellido = "Feliz",
            Matricula = "2024-0241",
            Carrera = "Desarrollo De Software",
            IndiceAcademico = 3.8,
            AnioIngreso = 2024
        };

        Maestro mae = new Maestro
        {
            Nombre = "Pancracio",
            Apellido = "Eterbido",
            MateriaPrincipal = "Programación C#",
            AulaAsignada = "Laboratorio 3"
        };

        ExAlumno ex = new ExAlumno
        {
            Nombre = "Gilberto",
            Apellido = "Feliz",
            Egreso = 2020
        };

        Console.WriteLine("=== REPORTE DE LA COMUNIDAD ===");
        est.MostrarDatos();
        mae.MostrarDatos();
        ex.MostrarDatos();

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}