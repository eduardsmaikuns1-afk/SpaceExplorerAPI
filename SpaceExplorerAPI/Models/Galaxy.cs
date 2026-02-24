using System.Numerics;
using System.Text.Json.Serialization;

namespace SpaceExplorerAPI.Models
{
    public class Galaxy
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        [JsonIgnore] 
        public List<Planet> Planets { get; set; } = new();
    }
}