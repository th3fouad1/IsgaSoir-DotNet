using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace isgasoir
{
    public class Module
    {
        long id;
        string name = string.Empty;
        double coiff;

        [JsonIgnore]
        Semestre? sem;

        List<Studant>? studants;
        List<Chapitre>? chapitres;

        public long Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public double Coiff { get => coiff; set => coiff = value; }
        [JsonIgnore]
        [ValidateNever]
        public Semestre? Sem { get => sem; set => sem = value; }
        public List<Studant>? Studants { get => studants; set => studants = value; }
        [JsonIgnore]
        public List<Chapitre>? Chapitres { get => chapitres; set => chapitres = value; }
    }
}
