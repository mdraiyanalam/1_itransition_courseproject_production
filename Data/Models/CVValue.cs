namespace talentacquisition_jobplacement.Models
{
    public class CVValue
    {
        public int Id { get; set; }
        public int CVId { get; set; }
        public CV CV { get; set; } = null!;
        public int AttributeDefinitionId { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}