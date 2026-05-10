using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class GradeService : IGradeService
{
    private readonly IGradeReader _reader;

    public GradeService(IGradeReader reader)
    {
        _reader = reader;
    }

    public Task<Grade?> GetByIdAsync(int id) => _reader.GetByIdAsync(id);

    public Task<IEnumerable<Grade>> GetAllAsync() => _reader.GetAllAsync();

    public async Task<IEnumerable<Grade>> GetTopPassingGradesAsync(int n)
    {
        if (n <= 0)
        {
            return Enumerable.Empty<Grade>();
        }

        var allGrades = await _reader.GetAllAsync();

        var passingGrades = allGrades
            .Where(g => g.IsActive && g.Value >= 5)
            .Take(n)
            .ToList();

        return passingGrades;
    }
}