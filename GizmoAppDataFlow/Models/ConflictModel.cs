using GizmoAppDataFlow.Models.Enums;

namespace GizmoAppDataFlow.Models;

public class ConflictModel
{
    public ConflictReason ConflictReason { get; set; } = ConflictReason.None;
    public ConflictItem Item { get; set; } = null!;

    public class ConflictItem
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public Guid? Guid { get; set; }
    }
}