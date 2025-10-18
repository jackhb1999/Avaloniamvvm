namespace AvaloniamvvmLibrary.Models;

public class Poetry
{
    public int Id { get; set; } = 0;
    public string Name { get; set; }=string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Dynasty { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    private string? _snippet;
    public string Snippet => _snippet ??= Content.Split('。')[0].Replace("\r\n", "");
}