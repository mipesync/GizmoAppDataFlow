using GizmoAppDataFlow.Models;
using GizmoAppDataFlow.Models.Enums;

namespace GizmoAppDataFlow.Dtos;

public class ImportConflictsResponseDto
{
    public Dictionary<EntityType, List<ConflictModel>?> Conflicts { get; } = new();

    public int ConflictsNumber { get; private set; }
    public bool HasConflicts { get; private set; }
    public Guid CachedDataId { get; set; }

    public void UpdateConflictsStatus()
    {
        ConflictsNumber = Conflicts.Values.Sum(list => list?.Count ?? 0);
        HasConflicts = ConflictsNumber > 0;
    }
}