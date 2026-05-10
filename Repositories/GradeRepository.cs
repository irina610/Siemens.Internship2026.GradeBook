using System.Text.Json;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;

public class GradeRepository : IGradeReader
{
    private readonly HttpClient _httpClient;
    private readonly string _gradesUrl;

    public GradeRepository(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _gradesUrl = configuration["ExternalData:GradesUrl"]
                     ?? throw new ArgumentNullException("GradesUrl is missing in appsettings.json");
    }

    public async Task<IEnumerable<Grade>> GetAllAsync()
    {
        var jsonString = await _httpClient.GetStringAsync(_gradesUrl);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        try
        {
            using var document = JsonDocument.Parse(jsonString);
            var root = document.RootElement;

            IEnumerable<Grade>? grades = null;

            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in root.EnumerateObject())
                {
                    if (property.Value.ValueKind == JsonValueKind.Array)
                    {
                        grades = property.Value.Deserialize<IEnumerable<Grade>>(options);
                        break; 
                    }
                }
            }
            else if (root.ValueKind == JsonValueKind.Array)
            {
                grades = root.Deserialize<IEnumerable<Grade>>(options);
            }

            return grades?.Where(g => g.IsActive) ?? Enumerable.Empty<Grade>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Eroare la parsare JSON]: {ex.Message}");
            return Enumerable.Empty<Grade>();
        }
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        var grades = await GetAllAsync();
        return grades.FirstOrDefault(g => g.Id == id);
    }
}