namespace CDM.Web.Client.Helpers;

public static class DocumentHelper
{
    public static string GetFileIcon(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return "bi-file-earmark"; // Icono por defecto

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".pdf" => "bi-file-pdf",
            ".doc" => "bi-file-word",
            ".docx" => "bi-file-word",
            ".xls" => "bi-file-excel",
            ".xlsx" => "bi-file-excel",
            ".ppt" => "bi-file-ppt",
            ".pptx" => "bi-file-ppt",
            ".jpg" or ".jpeg" or ".png" or ".gif" => "bi-file-image",
            ".txt" => "bi-file-text",
            ".zip" or ".rar" => "bi-file-zip",
            _ => "bi-file-earmark"
        };
    }

    public static string GetFileIconColor(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return "text-secondary";

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".pdf" => "text-danger",
            ".doc" or ".docx" => "text-primary",
            ".xls" or ".xlsx" => "text-success",
            ".ppt" or ".pptx" => "text-warning",
            ".jpg" or ".jpeg" or ".png" or ".gif" => "text-info",
            _ => "text-secondary"
        };
    }

    public static string GetFileTypeText(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return "Documento";

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".pdf" => "PDF",
            ".doc" => "Word",
            ".docx" => "Word",
            ".xls" => "Excel",
            ".xlsx" => "Excel",
            ".ppt" => "PowerPoint",
            ".pptx" => "PowerPoint",
            ".jpg" or ".jpeg" => "Imagen JPEG",
            ".png" => "Imagen PNG",
            ".gif" => "Imagen GIF",
            ".txt" => "Texto",
            ".zip" => "Archivo ZIP",
            ".rar" => "Archivo RAR",
            _ => "Documento"
        };
    }
}