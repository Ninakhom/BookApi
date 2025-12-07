using BookApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Data.DatabaseContext
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        // ===== DbSets =====
        public DbSet<Author> Authors { get; set; } = null!;
        public DbSet<Publisher> Publishers { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<BookAuthor> BookAuthors { get; set; } = null!;
        public DbSet<BookCategory> BookCategories { get; set; } = null!;
        public DbSet<Stock> Stocks { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<RoleAuthority> RoleAuthorities { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Authority> Authorities { get; set; } = null!;
        public DbSet<UserToken> UserTokens { get; set; } = null!; 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Authors =====
            modelBuilder.Entity<Author>(e =>
            {
                e.ToTable("Authors", "dbo");
                e.HasKey(x => x.AuthorId);
                e.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
                e.Property(x => x.LastName).HasMaxLength(100).IsRequired();
                e.Property(x => x.Bio);
                e.Property(x => x.CreatedAtUtc)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSUTCDATETIME()");
            });

            // ===== Publishers =====
            modelBuilder.Entity<Publisher>(e =>
            {
                e.ToTable("Publishers", "dbo");
                e.HasKey(x => x.PublisherId);
                e.Property(x => x.Name).HasMaxLength(200).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
                e.Property(x => x.Website).HasMaxLength(300);
                e.Property(x => x.CreatedAtUtc)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSUTCDATETIME()");
            });

            // ===== Categories =====
            modelBuilder.Entity<Category>(e =>
            {
                e.ToTable("Categories", "dbo");
                e.HasKey(x => x.CategoryId);
                e.Property(x => x.Name).HasMaxLength(150).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
                e.Property(x => x.Description).HasMaxLength(500);
                e.Property(x => x.CreatedAtUtc)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSUTCDATETIME()");
            });
            
            // ===== Books =====
            modelBuilder.Entity<Book>(e =>
            {
                e.ToTable("Books", "dbo");
                e.HasKey(x => x.BookId);
                e.Property(x => x.Title).HasMaxLength(300).IsRequired();
                e.HasIndex(x => x.Title);
                e.Property(x => x.ISBN).HasColumnType("varchar(20)").HasMaxLength(20).IsRequired();
                e.HasIndex(x => x.ISBN).IsUnique();
                e.HasIndex(x => x.PublisherId);
                e.Property(x => x.PublishedDate).HasColumnType("date");
                e.Property(x => x.Price).HasPrecision(12, 2).HasDefaultValue(0m);
                e.Property(x => x.Pages);
                e.Property(x => x.Summary);
                e.Property(x => x.CreatedAtUtc)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                // FK: Publisher (ON DELETE SET NULL)
                e.HasOne(x => x.Publisher)
                    .WithMany(p => p.Books)
                    .HasForeignKey(x => x.PublisherId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ===== BookAuthors (junction) =====
            modelBuilder.Entity<BookAuthor>(e =>
            {
                e.ToTable("BookAuthors", "dbo");
                e.HasKey(x => new { x.BookId, x.AuthorId });
                e.HasIndex(x => x.AuthorId);
                e.Property(x => x.AuthorOrder);
                e.HasOne(x => x.Book)
                    .WithMany(b => b.BookAuthors)
                    .HasForeignKey(x => x.BookId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Author)
                    .WithMany(a => a.BookAuthors)
                    .HasForeignKey(x => x.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== BookCategories (junction) =====
            modelBuilder.Entity<BookCategory>(e =>
            {
                e.ToTable("BookCategories", "dbo");
                e.HasKey(x => new { x.BookId, x.CategoryId });
                e.HasIndex(x => x.CategoryId);
                e.HasOne(x => x.Book)
                    .WithMany(b => b.BookCategories)
                    .HasForeignKey(x => x.BookId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Category)
                    .WithMany(c => c.BookCategories)
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Stocks (1:1 with Book) =====
            modelBuilder.Entity<Stock>(e =>
            {
                e.ToTable("Stocks", "dbo");
                e.HasKey(x => x.BookId);
                e.Property(x => x.Quantity).HasDefaultValue(0);
                e.Property(x => x.ReorderLevel).HasDefaultValue(0);
                e.Property(x => x.UpdatedAtUtc)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSUTCDATETIME()");
                e.HasOne(x => x.Book)
                    .WithOne(b => b.Stock)
                    .HasForeignKey<Stock>(x => x.BookId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Customers =====
            modelBuilder.Entity<Customer>(e =>
            {
                e.ToTable("Customers", "dbo");
                e.HasKey(x => x.CustomerId);
                e.Property(x => x.FullName).HasMaxLength(200).IsRequired();
                e.Property(x => x.Email).HasMaxLength(256).IsRequired();
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.Phone).HasMaxLength(50);
                e.Property(x => x.CreatedAtUtc)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSUTCDATETIME()");
            });

            // ===== Orders =====
            modelBuilder.Entity<Order>(e =>
            {
                e.ToTable("Orders", "dbo");
                e.HasKey(x => x.OrderId);
                e.HasIndex(x => x.CustomerId);

                e.Property(x => x.OrderDateUtc)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSUTCDATETIME()");
                e.Property(x => x.Status)
                    .HasMaxLength(30)
                    .HasDefaultValue("Pending")
                    .IsRequired();

                e.Property(x => x.Subtotal).HasPrecision(12, 2).HasDefaultValue(0m);
                e.Property(x => x.Discount).HasPrecision(12, 2).HasDefaultValue(0m);
                e.Property(x => x.ShippingFee).HasPrecision(12, 2).HasDefaultValue(0m);

                // Computed column (DB-side)
                e.Property(x => x.GrandTotal)
                    .HasColumnType("decimal(38,2)")
                    .ValueGeneratedOnAddOrUpdate()
                    .HasComputedColumnSql("ROUND([Subtotal]-[Discount]+[ShippingFee], (2))", stored: true);

                e.Property(x => x.ShipToName).HasMaxLength(200);
                e.Property(x => x.ShipToAddress).HasMaxLength(400);
                e.Property(x => x.ShipToCity).HasMaxLength(120);
                e.Property(x => x.ShipToZip).HasMaxLength(20);

                e.HasOne(x => x.Customer)
                    .WithMany(c => c.Orders)
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== OrderItems =====
            modelBuilder.Entity<OrderItem>(e =>
            {
                e.ToTable("OrderItems", "dbo");
                e.HasKey(x => x.OrderItemId);
                e.HasIndex(x => x.OrderId);
                e.HasIndex(x => new { x.OrderId, x.BookId }).IsUnique().HasDatabaseName("UQ_OrderItems_Order_Book");

                e.Property(x => x.Quantity).IsRequired();
                e.Property(x => x.UnitPrice).HasPrecision(12, 2);
                e.Property(x => x.LineTotal)
                    .HasColumnType("decimal(38,2)")
                    .ValueGeneratedOnAddOrUpdate()
                    .HasComputedColumnSql("ROUND([Quantity]*[UnitPrice], (2))", stored: true);

                e.HasOne(x => x.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Book)
                    .WithMany(b => b.OrderItems)
                    .HasForeignKey(x => x.BookId)
                    .OnDelete(DeleteBehavior.NoAction); // ตามสคีมา: NO ACTION
            });

            // ===== Reviews =====
            modelBuilder.Entity<Review>(e =>
            {
                e.ToTable("Reviews", "dbo");
                e.HasKey(x => x.ReviewId);
                e.HasIndex(x => x.BookId);
                e.HasIndex(x => new { x.BookId, x.CustomerId }).IsUnique().HasDatabaseName("UQ_Reviews_Book_Customer");

                e.Property(x => x.Rating).IsRequired();
                e.Property(x => x.Comment).HasMaxLength(1000);
                e.Property(x => x.CreatedAtUtc)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                e.HasOne(x => x.Book)
                    .WithMany(b => b.Reviews)
                    .HasForeignKey(x => x.BookId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Customer)
                    .WithMany(c => c.Reviews)
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<Role>(e =>
            {
                e.ToTable("Roles", "dbo");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(100).IsRequired();
               
                // Optional: index
                e.HasIndex(x => x.Name).IsUnique(false);
            });

            // ===== Authorities =====
            modelBuilder.Entity<Authority>(e =>
            {
                e.ToTable("Authorities", "dbo");
                e.HasKey(x => x.Id);
                e.Property(x => x.Key).HasMaxLength(200).IsRequired();
                e.Property(x => x.Description).HasMaxLength(200);
            });

            // ===== RoleAuthority (junction many-to-many Role <-> Authority) =====
            modelBuilder.Entity<RoleAuthority>(e =>
            {
                e.ToTable("RoleAuthorities", "dbo");

                // กำหนด composite primary key (สำคัญ — แก้ปัญหาที่คุณเจอ)
                e.HasKey(x => new { x.RoleId, x.AuthorityId });

                // index ถ้าต้องการ
                e.HasIndex(x => x.AuthorityId);

                // FK -> Role
                e.HasOne(x => x.Role)
                    .WithMany(r => r.RoleAuthorities)
                    .HasForeignKey(x => x.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);

                // FK -> Authority
                e.HasOne(x => x.Authority)
                    .WithMany(a => a.RoleAuthorities)
                    .HasForeignKey(x => x.AuthorityId)
                    .OnDelete(DeleteBehavior.Cascade);
            });


            // ===== User Token =====
            modelBuilder.Entity<UserToken>(e =>
            {
                e.ToTable("UserTokens", "dbo");
                e.HasKey(x => x.ID);
                e.HasIndex(x => x.User_ID);
                e.Property(x => x.Refresh_Token).HasMaxLength(100).IsRequired();
                e.Property(x => x.IP_Address).HasMaxLength(45);
                e.Property(x => x.Device).HasMaxLength(200);
                e.Property(x => x.Active).HasDefaultValue(true);
                e.Property(x => x.Login_Date)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSUTCDATETIME()");
                e.Property(x => x.Expire_Date)
                    .HasColumnType("datetime2(0)");
                e.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(x => x.User_ID)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}