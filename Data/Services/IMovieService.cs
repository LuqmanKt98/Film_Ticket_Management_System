using FilmTicketApp.Models;

namespace FilmTicketApp.Data.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);
        Task<Movie> CreateAsync(Movie movie);
        Task<Movie> UpdateAsync(Movie movie);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Movie>> GetActiveMoviesAsync();
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Movie>> SearchAsync(string searchTerm);
    }
}