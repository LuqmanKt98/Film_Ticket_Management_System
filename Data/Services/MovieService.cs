using FilmTicketApp.Data;
using FilmTicketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmTicketApp.Data.Services
{
    public class MovieService : IMovieService
    {
        private readonly AppDBContext _context;

        public MovieService(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _context.Movies
                .Include(m => m.Sessions)
                .OrderBy(m => m.Title)
                .ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _context.Movies
                .Include(m => m.Sessions)
                .ThenInclude(s => s.Cinema)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Movie> CreateAsync(Movie movie)
        {
            if (movie == null)
                throw new ArgumentNullException(nameof(movie));

            movie.Id = 0; // Ensure new entity
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<Movie> UpdateAsync(Movie movie)
        {
            if (movie == null)
                throw new ArgumentNullException(nameof(movie));

            var existingMovie = await _context.Movies.FindAsync(movie.Id);
            if (existingMovie == null)
                throw new InvalidOperationException($"Movie with ID {movie.Id} not found.");

            // Update properties
            existingMovie.Title = movie.Title;
            existingMovie.Description = movie.Description;
            existingMovie.DurationMinutes = movie.DurationMinutes;
            existingMovie.Genre = movie.Genre;
            existingMovie.Rating = movie.Rating;
            existingMovie.ReleaseDate = movie.ReleaseDate;
            existingMovie.PosterImageUrl = movie.PosterImageUrl;
            existingMovie.IsActive = movie.IsActive;

            await _context.SaveChangesAsync();
            return existingMovie;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
                return false;

            // Check if movie has active sessions
            var hasActiveSessions = await _context.Sessions
                .AnyAsync(s => s.MovieId == id && s.IsActive);

            if (hasActiveSessions)
            {
                // Soft delete - mark as inactive
                movie.IsActive = false;
                await _context.SaveChangesAsync();
            }
            else
            {
                // Hard delete if no active sessions
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<IEnumerable<Movie>> GetActiveMoviesAsync()
        {
            return await _context.Movies
                .Where(m => m.IsActive)
                .Include(m => m.Sessions.Where(s => s.IsActive))
                .OrderBy(m => m.Title)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Movies.AnyAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Movie>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            searchTerm = searchTerm.ToLower();
            return await _context.Movies
                .Where(m => m.Title.ToLower().Contains(searchTerm) ||
                           m.Description.ToLower().Contains(searchTerm) ||
                           m.Genre.ToLower().Contains(searchTerm))
                .Include(m => m.Sessions)
                .OrderBy(m => m.Title)
                .ToListAsync();
        }
    }
}