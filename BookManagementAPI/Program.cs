using BookManagementAPI.Interfaces;
using BookManagementAPI.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register the repository
builder.Services.AddScoped<IBookRepository, BookRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Serve static files (like index.html) - ADD THIS
app.UseDefaultFiles();
app.UseStaticFiles();

// Only ONE default route - CHOOSE ONE OPTION:

// OPTION 1: Redirect to Swagger (remove index.html)
app.MapGet("/", () => Results.Redirect("/swagger"));



app.Run();


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
