namespace FocusTracker.Domain.Data;

public class UserProgress
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public int XP { get; set; } = 0;
    public int Level { get; set; } = 1;
    public int Coins { get; set; } = 0;
}