using FocusTracker.Common.Enums;

namespace FocusTracker.Domain.Data
{
    public class BuiltItem
    {
        public int Id { get; set; }
        public UserBlueprint? UserBlueprint { get; set; }
        public int UserBlueprintId { get; set; }
        public ItemStatus ItemStatus { get; set; } = ItemStatus.NotStarted;
        public DateTime? CompletedAt { get; set; }
        public bool IsPlaced { get; set; }

    }
}