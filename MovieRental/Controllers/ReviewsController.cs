using Microsoft.AspNetCore.Mvc;
using MovieRental.Services;
using MovieRental.Models;
using MovieRental.Data;
using Microsoft.EntityFrameworkCore;

namespace MovieRental.Controllers;

public class ReviewsController : Controller
{
    private readonly ReviewsService _reviewsService;
    private readonly ApplicationDbContext _db;

    public ReviewsController(
        ReviewsService reviewsService,
        ApplicationDbContext db)
    {
        _reviewsService = reviewsService;
        _db = db;
    }

    // GET: Reviews
    public async Task<IActionResult> Index()
    {
        var reviews = await _reviewsService.GetAllAsync();

        return View(reviews);
    }

    // GET: Reviews/ByMovie/1
    public async Task<IActionResult> ByMovie(int id)
    {
        var movie = await _db.Movies
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
            return NotFound();

        var reviews = await _reviewsService.GetByMovieIdAsync(id);

        ViewBag.MovieName = movie.Name;

        return View("Index", reviews);
    }

    // GET: Reviews/Create
    public async Task<IActionResult> Create(int? movieId)
    {
        ViewBag.Movies = await _db.Movies
            .OrderBy(m => m.Name)
            .ToListAsync();

        var review = new Review();

        if (movieId.HasValue)
            review.MovieId = movieId.Value;

        return View(review);
    }

    // POST: Reviews/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Review review)
    {
        if (review.Rating < 1 || review.Rating > 5)
        {
            ModelState.AddModelError(
                nameof(review.Rating),
                "La note doit être entre 1 et 5.");
        }

        if (!await _db.Movies.AnyAsync(m => m.Id == review.MovieId))
        {
            ModelState.AddModelError(
                nameof(review.MovieId),
                "Le film sélectionné n'existe pas.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Movies = await _db.Movies.ToListAsync();
            return View(review);
        }

        review.CreatedAt = DateTime.UtcNow;
        review.Tags = review.TagsInput
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .ToList();
        await _reviewsService.CreateAsync(review);

        return RedirectToAction(
            nameof(ByMovie),
            new { id = review.MovieId });
    }

    // GET: Reviews/Edit/id
    public async Task<IActionResult> Edit(string id)
    {
        var review = await _reviewsService.GetByIdAsync(id);

        if (review == null)
            return NotFound();

        ViewBag.Movies = await _db.Movies.ToListAsync();

        return View(review);
    }

    // POST: Reviews/Edit/id
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Review review)
    {
        if (review.Rating < 1 || review.Rating > 5)
        {
            ModelState.AddModelError(
                nameof(review.Rating),
                "La note doit être entre 1 et 5.");
        }

        if (!await _db.Movies.AnyAsync(m => m.Id == review.MovieId))
        {
            ModelState.AddModelError(
                nameof(review.MovieId),
                "Le film sélectionné n'existe pas.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Movies = await _db.Movies.ToListAsync();
            return View(review);
        }

        var existingReview = await _reviewsService.GetByIdAsync(id);

        if (existingReview == null)
            return NotFound();

        review.CreatedAt = existingReview.CreatedAt;

        await _reviewsService.UpdateAsync(id, review);

        return RedirectToAction(
            nameof(ByMovie),
            new { id = review.MovieId });
    }

    // GET: Reviews/Delete/id
    public async Task<IActionResult> Delete(string id)
    {
        var review = await _reviewsService.GetByIdAsync(id);

        if (review == null)
            return NotFound();

        return View(review);
    }

    // POST: Reviews/Delete/id
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var review = await _reviewsService.GetByIdAsync(id);

        if (review == null)
            return NotFound();

        int movieId = review.MovieId;

        await _reviewsService.DeleteAsync(id);

        return RedirectToAction(
            nameof(ByMovie),
            new { id = movieId });
    }
}