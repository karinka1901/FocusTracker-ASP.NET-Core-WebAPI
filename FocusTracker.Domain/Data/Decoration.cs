namespace FocusTracker.Domain.Data;

public class Decoration
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RequiredMinutes { get; set; }
    public string ImageUrl { get; set; } = string.Empty;


}
