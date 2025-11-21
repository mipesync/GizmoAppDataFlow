using GizmoAppDataFlow.Models;
using GizmoAppDataFlow.Models.Enums;

namespace GizmoAppDataFlow.Dtos;

public class ImportRequestDto
{
    public Dictionary<EntityType, List<ConflictResolveModel>>? Conflicts { get; set; }
    public Guid CachedDataId { get; set; }
}