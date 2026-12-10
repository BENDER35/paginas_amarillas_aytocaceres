using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AytoCaceresWindows;

class Program
{
    static async Task<int> Main(string[] args)
    {
        Console.WriteLine("=== Buscador de datos de contacto Ayto. Cáceres ===");
        Console.WriteLine("Buscando personas de referencia y datos de contacto...");
        
        // Datos de ejemplo - en un caso real se conectarían con APIs oficiales
        var contactos = new List<Contacto>
        {
            new Contacto("Juan Pérez", "Alcalde", "alcalde@aytocaceres.es", "927 24 10 00"),
            new Contacto("María García", "Concejala de Turismo", "turismo@aytocaceres.es", "927 24 10 01"),
            new Contacto("Pedro Martínez", "Concejal de Obras", "obras@aytocaceres.es", "927 24 10 02"),
            new Contacto("Laura Sánchez", "Jefa de Servicios Generales", "general@aytocaceres.es", "927 24 10 03")
        };

        foreach (var contacto in contactos)
        {
            Console.WriteLine("\n--- Persona de Referencia ---");
            Console.WriteLine($"Nombre: {contacto.Nombre}");
            Console.WriteLine($"Puesto: {contacto.Puesto}");
            Console.WriteLine($"Email: {contacto.Email}");
            Console.WriteLine($"Teléfono: {contacto.Telefono}");
        }

        Console.WriteLine("\n=== Fin de la búsqueda ===");
        Console.WriteLine("Datos simulados. Para uso real, integrar con APIs oficiales del ayuntamiento.");

        return 0;
    }
}

record Contacto(string Nombre, string Puesto, string Email, string Telefono);