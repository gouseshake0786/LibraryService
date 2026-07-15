using LibraryService.WebAPI.Data;
using LibraryService.WebAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Register internal services in Program.cs
        builder.Services.AddDbContext<LibraryContext>(options => options.UseInMemoryDatabase("librarydb"));
        builder.Services.AddControllers().AddNewtonsoftJson();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Register LibrariesService and BooksService

        WebApplication app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Library Service v1"));
        }

        app.MapControllers();
        app.Run();
    }
}
