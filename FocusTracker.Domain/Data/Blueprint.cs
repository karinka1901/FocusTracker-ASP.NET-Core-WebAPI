namespace FocusTracker.Domain.Data;

public class Blueprint
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PriceInMinutes { get; set; } //how much it cost to buy a blueprint
// public int RequiredMinutes { get; set; } //how many minutes session should last for to complete the item
}
