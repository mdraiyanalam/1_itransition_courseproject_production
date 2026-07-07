namespace talentacquisition_jobplacement.Models
{
    public class AttributeDefinition
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Options { get; set; }
        public bool IsRequired { get; set; }
    }
}