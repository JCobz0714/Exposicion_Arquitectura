// Clase simple para representar un estudiante.
// SRP: Solo se encarga de almacenar los datos de un estudiante.
public class Student
{
    public string Name { get; }
    public string Email { get; }

    public Student(string name, string email)
    {
        Name = name;
        Email = email;
    }
}

// Principio SRP (Single Responsibility Principle):
// La clase Enrollment solo se encarga de almacenar datos de una inscripción.
// Contiene una referencia al objeto Student.
public class Enrollment
{
    public Student Student { get; }

    public Enrollment(Student student)
    {
        Student = student;
    }
}

// Principio Creator:
// La clase Course es la responsable de crear sus propias inscripciones
// porque las contiene. Esto mejora la cohesión y el encapsulamiento.
public class Course
{
    private List<Enrollment> _enrollments = new List<Enrollment>();
    public IReadOnlyList<Enrollment> Enrollments => _enrollments.AsReadOnly(); // Acceso de solo lectura

    // ✅ La creación de la inscripción se realiza internamente en Course.
    // Course es ahora el creador de Enrollment, cumpliendo con el principio.
    public void AddEnrollment(Student student)
    {
        var enrollment = new Enrollment(student);
        _enrollments.Add(enrollment);
    }
}

// Principio Creator:
// La clase CourseManager ahora usa a Course sin necesidad de saber cómo se crean los Enrollment.
// Se reduce el acoplamiento.
public class CourseManager
{
    public void RegisterStudent()
    {
        var course = new Course();

        // Creamos objetos Student.
        var student1 = new Student("Ana", "ana@example.com");
        var student2 = new Student("Luis", "luis@example.com");

        // ✅ CourseManager ya no crea los Enrollment directamente.
        // Solo delega la tarea a Course, que es el creador correcto.
        course.AddEnrollment(student1);
        course.AddEnrollment(student2);

        // Ejemplo de uso para generar un reporte del curso
        var reportGenerator = new CourseReportGenerator();
        var report = reportGenerator.BuildReport(course);

        var formatter = new ReportFormatter();
        string formattedReport = formatter.Format(report);

        var saver = new ReportSaver();
        saver.SaveToFile("course_report.txt", formattedReport);
    }
}

// Principio SRP (Single Responsibility Principle):
// La clase Report ahora solo tiene la responsabilidad de almacenar datos.
// Se le han removido las tareas de formato y guardado.
public class Report
{
    public string Title { get; set; }
    public string Content { get; set; }
}

// NUEVA CLASE: CourseReportGenerator
// Principio SRP: Su única responsabilidad es construir un Report a partir de un Course.
// Principio Creator: Crea el objeto Report que luego usa para llenar sus datos.
public class CourseReportGenerator
{
    public Report BuildReport(Course course)
    {
        var report = new Report // ✅ CourseReportGenerator crea el Report.
        {
            Title = "Reporte de Inscripciones del Curso",
            Content = $"Total de inscripciones: {course.Enrollments.Count}\n"
        };

        foreach (var enrollment in course.Enrollments)
        {
            report.Content += $" - Estudiante: {enrollment.Student.Name} ({enrollment.Student.Email})\n";
        }

        return report;
    }
}


// Principio SRP (Single Responsibility Principle):
// La clase ReportFormatter se encarga solo de dar formato al reporte.
// Su única razón para cambiar es si el formato del reporte cambia.
public class ReportFormatter
{
    public string Format(Report report)
    {
        return $"*** {report.Title} ***\n{report.Content}";
    }
}

// Principio SRP (Single Responsibility Principle):
// La clase ReportSaver se encarga solo de la persistencia (guardar en archivo).
// Su única razón para cambiar es si la lógica de guardado cambia.
public class ReportSaver
{
    public void SaveToFile(string path, string text)
    {
        System.IO.File.WriteAllText(path, text);
    }
}