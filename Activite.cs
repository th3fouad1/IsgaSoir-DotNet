using System.Text.Json.Serialization;

namespace isgasoir
{
    public class Activite
    {
        public long Id { get; set; }
        public string Type { get; set; } = "TD"; // or TP
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Consignes { get; set; } = string.Empty;

        // FK to Chapitre (required)
        public long ChapitreId { get; set; }
        [JsonIgnore]
        public Chapitre? Chapitre { get; set; }
    }
}