using System.Text.Json.Serialization;

namespace SpaceExplorerAPI.Models
{
    public class Planet
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsHabitable { get; set; }

        public int GalaxyId { get; set; }
        [JsonIgnore]
        public Galaxy? Galaxy { get; set; }
    }
}