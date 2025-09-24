using System;

namespace ChatbotWebApi.Model
{
    public class Persona
    {
        public int PersonaId { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public string Style { get; set; } = "";
        public string Personality { get; set; } = "";
        public string HairColor { get; set; } = "";
        public string EyeColor { get; set; } = "";
        public string BodyType { get; set; } = "";
        public string Clothing { get; set; } = "";
        public string AvatarUrl { get; set; } = "";
        public string PromptTemplate { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
