namespace ClickerServer.Models
{
    public class TechProgress
    {
        public int Id { get; set; }
        public int PlayerProgressId { get; set; }
        public PlayerProgress PlayerProgress { get; set; } = null!;

        public string TechId { get; set; } = null!;
        public int Level { get; set; }
    }
}