namespace talentacquisition_jobplacement.Models
{
    public class PositionAttribute
    {
        public int Id { get; set; }
        public int PositionId { get; set; }
        public Position Position { get; set; } = null!;
        public int AttributeDefinitionId { get; set; }
        public AttributeDefinition Attribute { get; set; } = null!;
    }
}