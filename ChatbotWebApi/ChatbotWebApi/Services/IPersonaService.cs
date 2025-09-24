using ChatbotWebApi.Model;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ChatbotWebApi.Services
{
    public interface IPersonaService
    {
        Task<Persona> CreatePersonaAsync(PersonaCreateDto dto, CancellationToken ct = default);
        Task<List<Persona>> GetAllAsync();
        Task<Persona?> GetByIdAsync(int id);
    }
    public class PersonaCreateDto
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public string Style { get; set; } = "";
        public string Personality { get; set; } = "";
        public string HairColor { get; set; } = "";
        public string EyeColor { get; set; } = "";
        public string BodyType { get; set; } = "";
        public string Clothing { get; set; } = "";
        public int? CreatedBy { get; set; }
    }
}
