using AgoraESeu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgoraESeu.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<ListingPhoto> ListingPhotos => Set<ListingPhoto>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<PriceEntry> PriceEntries => Set<PriceEntry>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<DonationRequest> DonationRequests => Set<DonationRequest>();
    public DbSet<PriceAlert> PriceAlerts => Set<PriceAlert>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply snake_case naming convention for all columns (match Prisma schema)
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                // Only set column name if not already explicitly configured
                var columnName = property.GetColumnName();
                if (columnName == property.Name)
                {
                    property.SetColumnName(ToSnakeCase(property.Name));
                }
            }
        }

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnType("text");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(255);
            entity.Property(e => e.AvatarUrl).HasColumnName("avatar_url").HasMaxLength(500);
            entity.Property(e => e.Provider).HasMaxLength(20).HasDefaultValue("email");
            entity.Property(e => e.ProviderId).HasColumnName("provider_id").HasMaxLength(255);
            entity.Property(e => e.Reputation).HasPrecision(3, 2).HasDefaultValue(0m);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.State).HasMaxLength(2);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
        });

        // Category
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Slug).HasMaxLength(100);
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.Property(e => e.IsCritical).HasColumnName("is_critical").HasDefaultValue(false);
            entity.Property(e => e.MinPhotos).HasColumnName("min_photos").HasDefaultValue(1);
        });

        // Listing
        modelBuilder.Entity<Listing>(entity =>
        {
            entity.ToTable("listings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SellerId).HasColumnName("seller_id");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Price).HasPrecision(10, 2);
            entity.Property(e => e.Condition).HasMaxLength(10);
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("active");
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.State).HasMaxLength(2);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.Seller).WithMany(u => u.Listings).HasForeignKey(e => e.SellerId);
            entity.HasOne(e => e.Category).WithMany(c => c.Listings).HasForeignKey(e => e.CategoryId);
        });

        // ListingPhoto
        modelBuilder.Entity<ListingPhoto>(entity =>
        {
            entity.ToTable("listing_photos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.Url).HasMaxLength(500);
            entity.Property(e => e.Position).HasDefaultValue(0);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.Listing).WithMany(l => l.Photos).HasForeignKey(e => e.ListingId).OnDelete(DeleteBehavior.Cascade);
        });

        // Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(300);
            entity.Property(e => e.Slug).HasMaxLength(300);
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.ImageUrl).HasColumnName("image_url").HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.Category).WithMany(c => c.Products).HasForeignKey(e => e.CategoryId);
        });

        // PriceEntry
        modelBuilder.Entity<PriceEntry>(entity =>
        {
            entity.ToTable("price_entries");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Source).HasMaxLength(50);
            entity.Property(e => e.SourceUrl).HasColumnName("source_url").HasMaxLength(1000);
            entity.Property(e => e.Price).HasPrecision(10, 2);
            entity.Property(e => e.CollectedAt).HasColumnName("collected_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.Product).WithMany(p => p.PriceEntries).HasForeignKey(e => e.ProductId);
            entity.HasIndex(e => new { e.ProductId, e.CollectedAt }).HasDatabaseName("idx_price_entries_product").IsDescending(false, true);
        });

        // Message
        modelBuilder.Entity<Message>(entity =>
        {
            entity.ToTable("messages");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.SenderId).HasColumnName("sender_id");
            entity.Property(e => e.ReceiverId).HasColumnName("receiver_id");
            entity.Property(e => e.Content).HasColumnType("text");
            entity.Property(e => e.ReadAt).HasColumnName("read_at");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.Listing).WithMany(l => l.Messages).HasForeignKey(e => e.ListingId);
            entity.HasOne(e => e.Sender).WithMany(u => u.SentMessages).HasForeignKey(e => e.SenderId);
            entity.HasOne(e => e.Receiver).WithMany(u => u.ReceivedMessages).HasForeignKey(e => e.ReceiverId);
        });

        // Question
        modelBuilder.Entity<Question>(entity =>
        {
            entity.ToTable("questions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Content).HasColumnType("text");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.Listing).WithMany(l => l.Questions).HasForeignKey(e => e.ListingId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User).WithMany(u => u.Questions).HasForeignKey(e => e.UserId);
        });

        // Answer
        modelBuilder.Entity<Answer>(entity =>
        {
            entity.ToTable("answers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Content).HasColumnType("text");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.Question).WithMany(q => q.Answers).HasForeignKey(e => e.QuestionId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User).WithMany(u => u.Answers).HasForeignKey(e => e.UserId);
        });

        // Review
        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable("reviews");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.ReviewerId).HasColumnName("reviewer_id");
            entity.Property(e => e.ReviewedId).HasColumnName("reviewed_id");
            entity.Property(e => e.Comment).HasColumnType("text");
            entity.Property(e => e.Type).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasIndex(e => new { e.ListingId, e.ReviewerId, e.Type }).IsUnique();
            entity.HasOne(e => e.Listing).WithMany(l => l.Reviews).HasForeignKey(e => e.ListingId);
            entity.HasOne(e => e.Reviewer).WithMany(u => u.ReviewsGiven).HasForeignKey(e => e.ReviewerId);
            entity.HasOne(e => e.Reviewed).WithMany(u => u.ReviewsReceived).HasForeignKey(e => e.ReviewedId);
        });

        // Donation
        modelBuilder.Entity<Donation>(entity =>
        {
            entity.ToTable("donations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DonorId).HasColumnName("donor_id");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Author).HasMaxLength(200);
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.PhotoUrl).HasColumnName("photo_url").HasMaxLength(500);
            entity.Property(e => e.Condition).HasMaxLength(20);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.State).HasMaxLength(2);
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("available");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.Donor).WithMany(u => u.Donations).HasForeignKey(e => e.DonorId);
        });

        // DonationRequest
        modelBuilder.Entity<DonationRequest>(entity =>
        {
            entity.ToTable("donation_requests");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DonationId).HasColumnName("donation_id");
            entity.Property(e => e.RequesterId).HasColumnName("requester_id");
            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("pending");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.Donation).WithMany(d => d.Requests).HasForeignKey(e => e.DonationId);
            entity.HasOne(e => e.Requester).WithMany(u => u.DonationRequests).HasForeignKey(e => e.RequesterId);
        });

        // PriceAlert
        modelBuilder.Entity<PriceAlert>(entity =>
        {
            entity.ToTable("price_alerts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.TargetPrice).HasColumnName("target_price").HasPrecision(10, 2);
            entity.Property(e => e.Notified).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.User).WithMany(u => u.PriceAlerts).HasForeignKey(e => e.UserId);
            entity.HasOne(e => e.Product).WithMany(p => p.PriceAlerts).HasForeignKey(e => e.ProductId);
        });
    }

    private static string ToSnakeCase(string name)
    {
        if (string.IsNullOrEmpty(name)) return name;

        var result = new System.Text.StringBuilder();
        for (int i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c))
            {
                if (i > 0) result.Append('_');
                result.Append(char.ToLower(c));
            }
            else
            {
                result.Append(c);
            }
        }
        return result.ToString();
    }
}
