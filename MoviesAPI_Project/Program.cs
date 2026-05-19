
using MoviesAPI_Project.Data;
using Microsoft.EntityFrameworkCore;
using MoviesAPI_Project.Repositories.Interfaces;
using MoviesAPI_Project.Repositories.EF;
using MoviesAPI_Project.Repositories.InMemory;

namespace MoviesAPI_Project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );

            builder.Services.AddScoped<IGenreRepo, GenreRepo>();
            builder.Services.AddScoped<IDirectorRepo, DirectorRepo>();
            builder.Services.AddScoped<IFilmRepo, FilmRepo>();

            //builder.Services.AddScoped<IGenreRepo, InMemoryGenreRepo>();
            //builder.Services.AddScoped<IDirectorRepo, InMemoryDirectorRepo>();
            //builder.Services.AddScoped<IFilmRepo, InMemoryFilmRepo>();


            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
