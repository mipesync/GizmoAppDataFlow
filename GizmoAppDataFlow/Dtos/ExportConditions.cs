namespace GizmoAppDataFlow.Dtos;

public class ExportConditions
{
    public List<ExportConditionsItem> Items { get; set; } = [];

    public class ExportConditionsItem
    {
        public int AppId { get; set; }
        public List<ExportConditionsItemExe> Exes { get; set; } = [];

        public class ExportConditionsItemExe
        {
            public int AppExeId { get; set; }
            public int[] PersonalFileIds { get; set; } = [];
            public int[] DeploymentIds { get; set; } = [];
            public int[] LicenceIds { get; set; } = [];
            public int[] CdImageIds { get; set; } = [];
            public int[] TaskIds { get; set; } = [];
        } 
    }
}