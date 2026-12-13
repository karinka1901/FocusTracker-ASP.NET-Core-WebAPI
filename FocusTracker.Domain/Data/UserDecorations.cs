namespace FocusTracker.Domain.Data;
public class UserDecoration
{
    public int Id { get; set; }

    public int DecorationId { get; set; }
    public Decoration Decoration { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public DateTime UnlockedAt { get; set; } = DateTime.UtcNow;
    public bool IsPlaced { get; set; }
}
