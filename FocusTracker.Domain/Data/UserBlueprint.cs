namespace FocusTracker.Domain.Data;
public class UserBlueprint
{
    public int Id { get; set; }

    public int BlueprintId { get; set; }
    public Blueprint Blueprints { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public DateTime UnlockedAt { get; set; } = DateTime.UtcNow;
}
