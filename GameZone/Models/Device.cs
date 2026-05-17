namespace GameZone.Models
{
    public class Device :BaseEntity
    {
        [MaxLength(50)]
        public string Icon { get; set; } = string.Empty;
        ICollection<GameDevice> Game {  get; set; }=new List<GameDevice>();
    }
}
