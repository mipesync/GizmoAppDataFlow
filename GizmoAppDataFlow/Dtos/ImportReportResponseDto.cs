using GizmoAppDataFlow.Models.Enums;

namespace GizmoAppDataFlow.Dtos;

public class ImportReportResponseDto
{
    public Dictionary<EntityType, Dictionary<ConflictAction, List<ImportReportItem>>> ImportReport { get; } = new();
    public int ImportedCount { get; private set; }

    public void AddEntry(EntityType entityType, ConflictAction action, int id, string name, Guid guid)
    {
        if (!ImportReport.TryGetValue(entityType, out var actionReport))
        {
            actionReport = new Dictionary<ConflictAction, List<ImportReportItem>>();
            ImportReport[entityType] = actionReport;
        }

        if (!actionReport.TryGetValue(action, out var importReportItems))
        {
            importReportItems = new List<ImportReportItem>();
            actionReport[action] = importReportItems;
        }

        importReportItems.Add(new ImportReportItem { Id = id, Name = name, Guid = guid });
        ImportedCount++;
    }
    
    public class ImportReportItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public Guid Guid { get; set; }
    }
}
