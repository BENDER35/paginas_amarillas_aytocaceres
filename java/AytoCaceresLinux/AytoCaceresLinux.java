import java.util.*;
import java.net.http.*;
import java.net.URI;

public class AytoCaceresLinux {
    public record Contacto(String nombre, String puesto, String email, String telefono) {}

    public static void main(String[] args) {
        System.out.println("=== Buscador de datos de contacto Ayto. Cáceres ===");
        System.out.println("Buscando personas de referencia y datos de contacto...\n");

        List<Contacto> contactos = new ArrayList<>(List.of(
                new Contacto("Juan Pérez", "Alcalde", "alcalde@aytocaceres.es", "927 24 10 00"),
                new Contacto("María García", "Concejala de Turismo", "turismo@aytocaceres.es", "927 24 10 01"),
                new Contacto("Pedro Martínez", "Concejal de Obras", "obras@aytocaceres.es", "927 24 10 02"),
                new Contacto("Laura Sánchez", "Jefa de Servicios Generales", "general@aytocaceres.es", "927 24 10 03")
        ));

        for (Contacto contacto : contactos) {
            System.out.println("--- Persona de Referencia ---");
            System.out.println("Nombre: " + contacto.nombre());
            System.out.println("Puesto: " + contacto.puesto());
            System.out.println("Email: " + contacto.email());
            System.out.println("Teléfono: " + contacto.telefono());
            System.out.println();
        }

        System.out.println("=== Fin de la búsqueda ===");
        System.out.println("Datos simulados. Para uso real, integrar con APIs oficiales del ayuntamiento.");
    }
}