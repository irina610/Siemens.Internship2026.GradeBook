using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Repositories;
using Siemens.Internship2026.GradeBook.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<IGradeReader, GradeRepository>();
builder.Services.AddScoped<IGradeService, GradeService>();

builder.Services.AddControllers();

var app = builder.Build();

// Swagger este activat pentru a facilita testarea proiectului. 
// Necesita pachetul NuGet 'Swashbuckle.AspNetCore'.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseRouting();
app.Run();