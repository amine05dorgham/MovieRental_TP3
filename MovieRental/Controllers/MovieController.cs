
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Services;
namespace MovieRental.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RentalDbContext _rentalDb;
    private readonly RentalService _rentalService;
    private readonly ReviewsService _reviewsService;

    public MovieController(
        ApplicationDbContext db,
        RentalDbContext rentalDb,
        RentalService rentalService,
        ReviewsService reviewsService)
    {
        _db = db;
        _rentalDb = rentalDb;
        _rentalService = rentalService;
        _reviewsService = reviewsService;
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int id, int customerId)
    {
        var result = await _rentalService.RentAsync(id, customerId);

        if (!result.Success)
        {
            TempData["RentalError"] = result.Message;
        }
        else
        {
            TempData["RentalSuccess"] = result.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }
    // GET: Movie
    // Liste + tri + pagination
    public async Task<IActionResult> Index(
        string? sortOrder,
        int page = 1,
        int pageSize = 5)
    {
        ViewBag.NameSortParm =
            sortOrder == "name" ? "name_desc" : "name";

        ViewBag.GenreSortParm =
            sortOrder == "genre" ? "genre_desc" : "genre";

        ViewBag.CurrentSort = sortOrder;

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var movies = _db.Movies
            .Include(m => m.Genre)
            .AsNoTracking();

        // Tri dynamique
        movies = sortOrder switch
        {
            "name" => movies.OrderBy(m => m.Name),
            "name_desc" => movies.OrderByDescending(m => m.Name),
            "genre" => movies.OrderBy(m => m.Genre!.Name),
            "genre_desc" => movies.OrderByDescending(m => m.Genre!.Name),
            _ => movies.OrderBy(m => m.Id)
        };

        // Nombre total de films
        int totalMovies = await movies.CountAsync();

        int totalPages = (int)Math.Ceiling(
            totalMovies / (double)pageSize);

        // Pagination
        var result = await movies
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.Page = page;
        ViewBag.TotalPages = Math.Max(1, totalPages);
        ViewBag.PageSize = pageSize;

        return View(result);
    }

    // GET: Movie/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var movie = await _db.Movies
            .Include(m => m.Genre)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
        {
            return NotFound();
        }

        var reviews = await _reviewsService.GetByMovieIdAsync(id);

        var average = await _reviewsService.GetAverageRatingAsync(id);

        var customers = await _rentalDb.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        var vm = new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = reviews,
            AverageRating = average,
            Customers = customers,
            NewReview = new Review
            {
                MovieId = id
            }
        };

        return View(vm);
    }

    // GET: Movie/Create
    private void LoadGenres()
    {
        ViewBag.Genres = _db.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new SelectListItem
            {
                Text = g.Name,
                Value = g.Id.ToString()
            })
            .ToList();
    }
    public IActionResult Create()
    {
        LoadGenres();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (!ModelState.IsValid)
        {
            LoadGenres();
            return View(movie);
        }

        movie.IsAvailable = true;

        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Movie/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var movie = await _db.Movies.FindAsync(id);

        if (movie == null)
            return NotFound();

        ViewBag.GenreId = new SelectList(
            _db.Genres,
            "Id",
            "Name",
            movie.GenreId);

        return View(movie);
    }

    // POST: Movie/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,GenreId")] Movie movie)
    {
        if (id != movie.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _db.Update(movie);

                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Movies.AnyAsync(
                        m => m.Id == movie.Id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        ViewBag.GenreId = new SelectList(
            _db.Genres,
            "Id",
            "Name",
            movie.GenreId);

        return View(movie);
    }

    // GET: Movie/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var movie = await _db.Movies
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
            return NotFound();

        return View(movie);
    }

    // POST: Movie/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _db.Movies.FindAsync(id);

        if (movie != null)
        {
            _db.Movies.Remove(movie);

            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(
        int movieId,
        Review review)
    {
        var movieExists = await _db.Movies
            .AnyAsync(m => m.Id == movieId);

        if (!movieExists)
        {
            return NotFound();
        }

        review.MovieId = movieId;

        // Convertir les tags séparés par des virgules en liste.
        review.Tags = (review.TagsInput ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        ModelState.Remove(nameof(review.Tags));
        ModelState.Remove(nameof(review.TagsInput));

        if (!ModelState.IsValid)
        {
            TempData["ReviewError"] =
                "Veuillez vérifier les informations de votre avis.";

            return RedirectToAction(nameof(Details), new { id = movieId });
        }

        await _reviewsService.CreateAsync(review);

        return RedirectToAction(nameof(Details), new { id = movieId });
    }
}
