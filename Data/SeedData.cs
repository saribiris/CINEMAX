using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CINEMAX.Models;

namespace CINEMAX.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var context = new AppDbContext(services.GetRequiredService<DbContextOptions<AppDbContext>>());
            if (await context.Movies.AnyAsync()) return;

            var movies = new List<Movie>
{
    new Movie { Title = "Spider-Man: Across the Spider-Verse", Director = "Joaquim Dos Santos", Genre = "Animación", Synopsis = "Miles Morales viaja a través del multiverso junto a Gwen Stacy.", PosterUrl = "https://image.tmdb.org/t/p/w500/8Vt6mWEReuy4Of61Lnj5Xj704m8.jpg" },
    new Movie { Title = "Barbie", Director = "Greta Gerwig", Genre = "Comedia", Synopsis = "Barbie se embarca en una aventura fuera de Barbieland.", PosterUrl = "https://image.tmdb.org/t/p/w500/iuFNMS8U5cb6xfzi51Dbkovj7vM.jpg" },
    new Movie { Title = "Oppenheimer", Director = "Christopher Nolan", Genre = "Drama", Synopsis = "La historia de J. Robert Oppenheimer y la bomba atómica.", PosterUrl = "https://image.tmdb.org/t/p/w500/8GxvpcF3HKkqz5n2uM2uUewV6ok.jpg" },
    new Movie { Title = "Super Mario Bros", Director = "Aaron Horvath", Genre = "Animación", Synopsis = "Mario y Luigi deben salvar el Reino Champiñón.", PosterUrl = "https://image.tmdb.org/t/p/w500/qNBAXBIQlnOThrVvA6mA2B5ggV6.jpg" },
    new Movie { Title = "John Wick 4", Director = "Chad Stahelski", Genre = "Acción", Synopsis = "John Wick enfrenta a la Alta Mesa en una última pelea.", PosterUrl = "https://image.tmdb.org/t/p/w500/vZloFAK7NmvMGKE7VkF5UHaz0I.jpg" },
    new Movie { Title = "Elemental", Director = "Peter Sohn", Genre = "Animación", Synopsis = "Fuego y Agua aprenden a convivir en Ciudad Elemento.", PosterUrl = "https://image.tmdb.org/t/p/w500/8riWcADI1ekEiBguVB9vkilhiQm.jpg" },
    new Movie { Title = "The Flash", Director = "Andy Muschietti", Genre = "Acción", Synopsis = "Barry Allen altera la línea del tiempo y enfrenta un nuevo peligro.", PosterUrl = "https://image.tmdb.org/t/p/w500/rktDFPbfHfUbArZ6OOOKsXcv0Bm.jpg" },
    new Movie { Title = "Wonka", Director = "Paul King", Genre = "Fantasía", Synopsis = "La historia de cómo Willy Wonka conoció a los Oompa-Loompas.", PosterUrl = "https://image.tmdb.org/t/p/w500/qhb1qOilapbapxWQn9jtRCMwXJF.jpg" },
    new Movie { Title = "Dune: Part Two", Director = "Denis Villeneuve", Genre = "Ciencia Ficción", Synopsis = "Paul Atreides busca venganza contra los conspiradores de su familia.", PosterUrl = "https://image.tmdb.org/t/p/w500/8bcoRX3hQRHufLPSDREdvr3YMXx.jpg" },
    new Movie { Title = "Inside Out 2", Director = "Kelsey Mann", Genre = "Animación", Synopsis = "Riley enfrenta nuevas emociones en la adolescencia.", PosterUrl = "https://image.tmdb.org/t/p/w500/tUdqeH4x2aKBslZx2nFJxux1vC1.jpg" }
};


            context.Movies.AddRange(movies);
            await context.SaveChangesAsync();
        }
    }
}
