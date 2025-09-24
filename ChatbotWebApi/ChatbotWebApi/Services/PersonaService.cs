using ChatbotWebApi.DataManager;
using ChatbotWebApi.Model;
using ChatbotWebApi.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ChatbotWebApi.Services
{
    public class PersonaService : IPersonaService
    {
        private readonly AppDbContext _db;
        private readonly IChatService _chat;
        public PersonaService(AppDbContext db, IChatService chat)
        {
            _db = db;
            _chat = chat;
        }

        public Task<List<Persona>> GetAllAsync() => _db.Personas.OrderByDescending(p => p.CreatedAt).ToListAsync();
        public Task<Persona?> GetByIdAsync(int id) => _db.Personas.FindAsync(id).AsTask();

        public async Task<Persona> CreatePersonaAsync(PersonaCreateDto dto, CancellationToken ct = default)
        {
            var promptTemplate = $"Portrait of a {dto.Age}-year-old {dto.Gender}, {dto.Style} style, {dto.Personality}. " +
                                 $"Hair: {dto.HairColor}, Eyes: {dto.EyeColor}, Body: {dto.BodyType}, Clothing: {dto.Clothing}. Highly detailed, best quality, cinematic lighting.";

            var persona = new Persona
            {
                Name = dto.Name,
                Age = dto.Age,
                Gender = dto.Gender,
                Style = dto.Style,
                Personality = dto.Personality,
                HairColor = dto.HairColor,
                EyeColor = dto.EyeColor,
                BodyType = dto.BodyType,
                Clothing = dto.Clothing,
                PromptTemplate = promptTemplate,
                CreatedAt = DateTime.UtcNow
            };

            _db.Personas.Add(persona);
            await _db.SaveChangesAsync(ct);

            var fileName = $"persona_{persona.PersonaId}_{Guid.NewGuid().ToString().Substring(0, 8)}.png";
            var avatarUrl = await _chat.GenerateImageAsync(promptTemplate, fileName, ct);

            persona.AvatarUrl = avatarUrl;
            await _db.SaveChangesAsync(ct);

            return persona;
        }
    }

}


