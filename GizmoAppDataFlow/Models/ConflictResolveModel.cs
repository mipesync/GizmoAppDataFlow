using GizmoAppDataFlow.Models.Enums;

namespace GizmoAppDataFlow.Models;

public class ConflictResolveModel
{
    public ConflictAction ConflictAction { get; set; }
    public ConflictModel.ConflictItem Item { get; set; } = null!;
}