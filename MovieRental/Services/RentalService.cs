using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;

namespace MovieRental.Services;

public class RentalService
{
    private readonly ApplicationDbContext _catalogDb;
    private readonly RentalDbContext _rentalDb;

    public RentalService(
        ApplicationDbContext catalogDb,
        RentalDbContext rentalDb)
    {
        _catalogDb = catalogDb;
        _rentalDb = rentalDb;
    }

    public async Task<(bool Success, string Message)> RentAsync(
        int movieId,
        int customerId)
    {
        var customerExists = await _rentalDb.Customers
            .AnyAsync(c => c.Id == customerId);

        if (!customerExists)
        {
            return (false, "Client introuvable.");
        }

        var movie = await _catalogDb.Movies
            .FirstOrDefaultAsync(m => m.Id == movieId);

        if (movie == null)
        {
            return (false, "Film introuvable.");
        }

        if (!movie.IsAvailable)
        {
            return (false, "Ce film n'est plus disponible.");
        }

        // Réserver le film dans la base Catalogue.
        movie.IsAvailable = false;

        try
        {
            await _catalogDb.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false,
                "Ce film vient d'être loué par un autre utilisateur.");
        }

        try
        {
            // Ajouter la location dans la base Rental.
            var rental = new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            };

            _rentalDb.Rentals.Add(rental);
            await _rentalDb.SaveChangesAsync();

            return (true, "Location effectuée avec succès.");
        }
        catch
        {
            // Compensation : remettre le film disponible.
            try
            {
                movie.IsAvailable = true;
                await _catalogDb.SaveChangesAsync();
            }
            catch
            {
                return (false,
                    "La location a échoué et la remise en disponibilité doit être vérifiée.");
            }

            return (false,
                "Impossible d'enregistrer la location. Le film a été remis disponible.");
        }
    }
}