namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryDefectItemDto
    {
        public int DefectId { get; set; }
        public string DefectCode { get; set; } = "";
        public string DefectName { get; set; } = "";
        public string DefectDescription { get; set; } = "";
        public string Category { get; set; } = "";
        public int DisplayOrder { get; set; }
        public bool IsChecked { get; set; } = false;

        // For backward compatibility with existing view that uses Key and Label
        public string Key => DefectCode;
        public string Label => DefectName;
    }
}
