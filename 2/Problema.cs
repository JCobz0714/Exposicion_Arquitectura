// ❌ Rompe Creator: CourseManager crea Enrollment (violación porque Course contiene los enrollments y debería crearlos para mantener encapsulación).
// ❌ Rompe SRP: Report hace de todo (maneja datos, formato y guardado, violando que cada clase tenga una sola responsabilidad).

// Clase que representa una inscripción de estudiante.
// No viola principios directamente, pero su creación externa rompe Creator.
public class Enrollment
{
    // Propiedad que almacena el nombre del estudiante inscrito.
    // Esto es simple almacenamiento; el problema surge en quién la crea.
    public string StudentName { get; }

    // Constructor que inicializa el nombre del estudiante.
    // No viola nada aquí, pero su uso externo viola Creator.
    public Enrollment(string studentName)
    {
        StudentName = studentName;
    }
}

// Clase que representa un curso con una lista de inscripciones.
// Debería crear sus propias Enrollment para cumplir Creator, pero actualmente las recibe externas.
public class Course
{
    // Lista privada de inscripciones, accesible solo dentro de la clase.
    // Esto es correcto para encapsulación, pero el método AddEnrollment permite agregar externas, facilitando la violación.
    private List<Enrollment> _enrollments = new List<Enrollment>();

    // Método para agregar una inscripción existente al curso.
    // No crea la Enrollment internamente, lo que rompe Creator: Course contiene las enrollments, así que debería crearlas para controlar su ciclo de vida y evitar dependencias externas.
    public void AddEnrollment(Enrollment enrollment)
    {
        _enrollments.Add(enrollment);
    }
}

// Clase que gestiona cursos, pero crea inscripciones externamente.
// Rompe Creator porque asume la responsabilidad de crear Enrollment, que debería ser de Course (quien las contiene).
public class CourseManager
{
    // Método para registrar estudiantes en un curso.
    // Crea Enrollment fuera de Course, violando Creator: esto rompe encapsulación, ya que CourseManager no debería conocer detalles de construcción de Enrollment; Course debería hacerlo para mantener cohesión.
    public void RegisterStudent()
    {
        // Crea una nueva instancia de Course.
        var course = new Course();

        // ❌ CourseManager crea los Enrollment: esto viola Creator porque Course (que contiene las enrollments) debería crearlas internamente para evitar acoplamiento y mejorar mantenibilidad.
        var e1 = new Enrollment("Ana");
        var e2 = new Enrollment("Luis");

        // Agrega las inscripciones creadas externamente al curso.
        course.AddEnrollment(e1);
        course.AddEnrollment(e2);
    }
}

// ❌ Rompe SRP: datos + formato + guardar en archivo (maneja múltiples responsabilidades: almacenamiento de datos, generación de formato y persistencia, lo que viola SRP al hacer la clase difícil de mantener y reutilizar).
public class Report
{
    // Propiedad para el título del reporte (responsabilidad de datos).
    public string Title { get; set; }
    // Propiedad para el contenido del reporte (responsabilidad de datos).
    public string Content { get; set; }

    // Método que genera el texto formateado del reporte.
    // Rompe SRP porque combina formato con datos: debería separarse en una clase dedicada a formato para cumplir SRP y permitir cambios independientes.
    public string GenerateText()
    {
        return $"*** {Title} ***\n{Content}";
    }

    // Método que guarda el reporte en un archivo.
    // Rompe SRP al agregar persistencia a la clase de datos: debería delegarse a una clase separada (e.g., FileSaver) para que Report solo maneje datos, facilitando pruebas y modificaciones.
    public void SaveToFile(string path)
    {
        System.IO.File.WriteAllText(path, GenerateText());
    }
}
//-------------------------------------------------------------
// ❌ Rompe Creator: CourseManager crea Enrollment
// ❌ Rompe SRP: Report hace de todo

public class Enrollment
{
    public string StudentName { get; }

    public Enrollment(string studentName)
    {
        StudentName = studentName;
    }
}

public class Course
{
    private List<Enrollment> _enrollments = new List<Enrollment>();

    public void AddEnrollment(Enrollment enrollment)
    {
        _enrollments.Add(enrollment);
    }
}

public class CourseManager
{
    public void RegisterStudent()
    {
        var course = new Course();

        // ❌ CourseManager crea los Enrollment
        var e1 = new Enrollment("Ana");
        var e2 = new Enrollment("Luis");

        course.AddEnrollment(e1);
        course.AddEnrollment(e2);
    }
}

// ❌ Rompe SRP: datos + formato + guardar en archivo
public class Report
{
    public string Title { get; set; }
    public string Content { get; set; }

    public string GenerateText()
    {
        return $"*** {Title} ***\n{Content}";
    }

    public void SaveToFile(string path)
    {
        System.IO.File.WriteAllText(path, GenerateText());
    }
}

