namespace talentacquisition_jobplacement.Models
{
    public class CV
    {
        public int Id { get; set; }
        public int PositionId { get; set; }
        public Position Position { get; set; } = null!;
        public string UserId { get; set; } = string.Empty;

        public List<CVValue> Values { get; set; } = new();
    }
}