using FilmTicketApp.Data.Services;
using FilmTicketApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FilmTicketApp.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        // GET: Movies
        public async Task<IActionResult> Index(string searchTerm)
        {
            IEnumerable<Movie> movies;
            
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                movies = await _movieService.SearchAsync(searchTerm);
                ViewBag.SearchTerm = searchTerm;
            }
            else
            {
                movies = await _movieService.GetAllAsync();
            }
            
            return View(movies);
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _movieService.CreateAsync(movie);
                    TempData["SuccessMessage"] = "Movie created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating movie: {ex.Message}");
                }
            }
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _movieService.UpdateAsync(movie);
                    TempData["SuccessMessage"] = "Movie updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating movie: {ex.Message}");
                }
            }
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var success = await _movieService.DeleteAsync(id);
                if (success)
                {
                    TempData["SuccessMessage"] = "Movie deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Movie not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting movie: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/ToggleStatus/5
        public async Task<IActionResult> ToggleStatus(int id)
        {
            try
            {
                var movie = await _movieService.GetByIdAsync(id);
                if (movie == null)
                {
                    TempData["ErrorMessage"] = "Movie not found.";
                    return RedirectToAction(nameof(Index));
                }

                movie.IsActive = !movie.IsActive;
                await _movieService.UpdateAsync(movie);
                
                TempData["SuccessMessage"] = $"Movie {(movie.IsActive ? "activated" : "deactivated")} successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating movie status: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index));
        }

        // API endpoint for getting active movies (for AJAX calls)
        [HttpGet]
        public async Task<IActionResult> GetActiveMovies()
        {
            try
            {
                var movies = await _movieService.GetActiveMoviesAsync();
                return Json(movies.Select(m => new { 
                    id = m.Id, 
                    title = m.Title, 
                    duration = m.DurationMinutes,
                    genre = m.Genre,
                    rating = m.Rating
                }));
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }
    }
}