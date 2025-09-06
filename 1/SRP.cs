// ❌ Esta clase viola SRP porque hace demasiadas cosas:
// 1. Maneja los datos del reporte
// 2. Genera el formato de texto
// 3. Lo guarda en un archivo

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
//----------------------------------------------------------------
// ✅ Ahora cada clase tiene UNA sola responsabilidad.

public class Report
{
    public string Title { get; set; }
    public string Content { get; set; }
}

// Encargada de generar el formato del reporte
public class ReportFormatter
{
    public string Format(Report report)
    {
        return $"*** {report.Title} ***\n{report.Content}";
    }
}

// Encargada de guardar el archivo
public class ReportSaver
{
    public void SaveToFile(string path, string text)
    {
        System.IO.File.WriteAllText(path, text);
    }
}
