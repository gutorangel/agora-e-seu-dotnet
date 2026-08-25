namespace AgoraESeu.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool IsCritical { get; set; } = false;
    public int MinPhotos { get; set; } = 1;

    // Navigation properties
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

