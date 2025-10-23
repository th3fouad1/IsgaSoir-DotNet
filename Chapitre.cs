using System.Text.Json.Serialization;

namespace isgasoir
{
    public class Chapitre
    {
        long id;
        string title;
        string content;
        // New fields for richer AI-generated content
        string? description;
        string? objectifs;

        [JsonIgnore]
        Module? module;
        double duree;

        // FK now required
        public long ModuleId { get; set; }

        // Navigation: one chapter has many activities
        public List<Activite>? Activities { get; set; }

        public double Duree { get => duree; set => duree = value; }
        public long Id { get => id; set => id = value; }
        public string Title { get => title; set => title = value; }
        public string Content { get => content; set => content = value; }
        public string? Description { get => description; set => description = value; }
        public string? Objectifs { get => objectifs; set => objectifs = value; }
        [JsonIgnore]
        public Module? Module { get => module; set => module = value; }
    }
}
