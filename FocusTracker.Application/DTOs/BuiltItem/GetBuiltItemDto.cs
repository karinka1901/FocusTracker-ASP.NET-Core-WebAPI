using FocusTracker.Common.Enums;
using FocusTracker.Domain.Data;

namespace FocusTracker.Application.DTOs.BuiltItem;

public class GetBuiltItemDto
{
    public int Id { get; set; }
    public int UserBlueprintId { get; set; }
    public string BlueprintName { get; set; } = string.Empty;
    public ItemStatus ItemStatus { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsPlaced { get; set; }
}
