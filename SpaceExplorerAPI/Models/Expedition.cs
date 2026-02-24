namespace SpaceExplorerAPI.Models
{
    public class Expedition
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = "Planned"; 

        public int PlanetId { get; set; }
        public Planet? Planet { get; set; }
    }
}