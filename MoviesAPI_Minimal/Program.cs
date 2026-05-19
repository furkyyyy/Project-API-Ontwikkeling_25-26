
using Microsoft.EntityFrameworkCore;
using MoviesAPI_Project.Data;
using MoviesAPI_Project.Models;
using MoviesAPI_Project.Repositories.EF;
using MoviesAPI_Project.Repositories.Interfaces;
using System;
using System.IO;

namespace MoviesAPI_Minimal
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

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // GENRES
            app.MapGet("/api/genres", (IGenreRepo repo) =>
            {
                return Results.Ok(repo.GetAll());
            });

            app.MapGet("/api/genres/{id:int}", (int id, IGenreRepo repo) =>
            {
                var genre = repo.GetById(id);
                return genre is null ? Results.NotFound() : Results.Ok(genre);
            });

            app.MapPost("/api/genres", (Genre genre, IGenreRepo repo) =>
            {
                if (string.IsNullOrWhiteSpace(genre.Name))
                {
                    return Results.BadRequest("Name is required!");
                }

                var created = repo.Add(genre);
                return Results.Created($"/api/genres/{created.Id}", created);
            });

            app.MapPut("/api/genres/{id:int}", (int id, Genre genre, IGenreRepo repo) =>
            {
                if (id != genre.Id)
                {
                    return Results.BadRequest("Id's must match!'");
                }

                var existing = repo.GetById(id);
                if (existing is null) return Results.NotFound();

                repo.Update(genre);
                return Results.NoContent();
            });

            app.MapDelete("/api/genres/{id:int}", (int id, IGenreRepo repo) =>
            {
                var existing = repo.GetById(id);
                if (existing is null) return Results.NotFound();

                repo.Delete(id);
                return Results.NoContent();
            });

            // DIRECTORS
            app.MapGet("/api/directors", (IDirectorRepo repo) =>
            {
                return Results.Ok(repo.GetAll());
            });

            app.MapGet("/api/directors/{id:int}", (int id, IDirectorRepo repo) =>
            {
                var director = repo.GetById(id);
                return director is null ? Results.NotFound() : Results.Ok(director);
            });

            app.MapPost("/api/directors", (Director director, IDirectorRepo repo) =>
            {
                if (string.IsNullOrWhiteSpace(director.FirstName) || string.IsNullOrWhiteSpace(director.LastName))
                {
                    return Results.BadRequest("First name and last name are required!");
                }

                var created = repo.Add(director);
                return Results.Created($"/api/directors/{created.Id}", created);
            });

            app.MapPut("/api/directors/{id:int}", (int id, Director director, IDirectorRepo repo) =>
            {
                if (id != director.Id)
                {
                    return Results.BadRequest("Id's must match!");
                }

                var existing = repo.GetById(id);
                if (existing is null) return Results.NotFound();

                repo.Update(director);
                return Results.NoContent();
            });

            app.MapDelete("/api/directors/{id:int}", (int id, IDirectorRepo repo) =>
            {
                var existing = repo.GetById(id);
                if (existing is null) return Results.NotFound();

                repo.Delete(id);
                return Results.NoContent();
            });

            // FILMS
            app.MapGet("/api/films", (IFilmRepo repo) =>
            {
                return Results.Ok(repo.GetAll());
            });

            app.MapGet("/api/films/{id:int}", (int id, IFilmRepo repo) =>
            {
                var film = repo.GetById(id);
                return film is null ? Results.NotFound() : Results.Ok(film);
            });

            app.MapPost("/api/films", (Film film, IFilmRepo repo) =>
            {
                if (string.IsNullOrWhiteSpace(film.Title))
                {
                    return Results.BadRequest("Title is required!");
                }

                var created = repo.Add(film);
                return Results.Created($"/api/films/{created.Id}", created);
            });

            app.MapPut("/api/films/{id:int}", (int id, Film film, IFilmRepo repo) =>
            {
                if (id != film.Id)
                {
                    return Results.BadRequest("Id's must match!");
                }

                var existing = repo.GetById(id);
                if (existing is null) return Results.NotFound();

                repo.Update(film);
                return Results.NoContent();
            });

            app.MapDelete("/api/films/{id:int}", (int id, IFilmRepo repo) =>
            {
                var existing = repo.GetById(id);
                if (existing is null) return Results.NotFound();

                repo.Delete(id);
                return Results.NoContent();
            });

            app.Run();
        }
    }
}
