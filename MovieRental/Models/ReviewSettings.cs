namespace MovieRental.Models;

public class ReviewSettings
{
    public string ConnectionString { get; set; } = "";

    public string DatabaseName { get; set; } = "";

    public string ReviewsCollectionName { get; set; } = "";
}