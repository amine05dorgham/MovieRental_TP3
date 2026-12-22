using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MovieRental.Models;

namespace MovieRental.Services;

public class ReviewsService
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewsService(IOptions<ReviewSettings> settings)
    {
        var mongoSettings = settings.Value;

        var client = new MongoClient(mongoSettings.ConnectionString);

        var database = client.GetDatabase(mongoSettings.DatabaseName);

        _reviews = database.GetCollection<Review>(
            mongoSettings.ReviewsCollectionName);
    }

    // GET ALL
    public async Task<List<Review>> GetAllAsync()
    {
        return await _reviews
            .Find(_ => true)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    // GET BY ID
    public async Task<Review?> GetByIdAsync(string id)
    {
        if (!MongoDB.Bson.ObjectId.TryParse(id, out _))
            return null;

        return await _reviews
            .Find(r => r.Id == id)
            .FirstOrDefaultAsync();
    }

    // GET BY MOVIE ID
    public async Task<List<Review>> GetByMovieIdAsync(int movieId)
    {
        return await _reviews
            .Find(r => r.MovieId == movieId)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    // CREATE
    public async Task CreateAsync(Review review)
    {
        review.Id = null;
        review.CreatedAt = DateTime.UtcNow;

        await _reviews.InsertOneAsync(review);
    }

    // UPDATE
    public async Task UpdateAsync(string id, Review review)
    {
        if (!MongoDB.Bson.ObjectId.TryParse(id, out _))
            return;

        review.Id = id;

        await _reviews.ReplaceOneAsync(
            r => r.Id == id,
            review
        );
    }

    // DELETE
    public async Task DeleteAsync(string id)
    {
        if (!MongoDB.Bson.ObjectId.TryParse(id, out _))
            return;

        await _reviews.DeleteOneAsync(r => r.Id == id);
    }
    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var reviews = await _reviews
            .Find(r => r.MovieId == movieId)
            .ToListAsync();

        if (reviews.Count == 0)
            return 0;

        return reviews.Average(r => r.Rating);
    }
}