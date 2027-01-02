using Microsoft.EntityFrameworkCore;

namespace pos_api.Models
{
    public class PosDbContext : DbContext
    {
        public PosDbContext(DbContextOptions options)
            : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<AmountPricing> AmountPricings { get; set; }
        public DbSet<Bank> Banks { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerGroup> CustomerGroups { get; set; }
        public DbSet<CustomerGroupDiscountScheme> CustomerGroupDiscountSchemes { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<ItemType> ItemTypes { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<JournalLine> JournalLines { get; set; }
        public DbSet<LevelPricing> LevelPricings { get; set; }
        public DbSet<Pricing> Pricings { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<SalesRep> SalesReps { get; set; }
        public DbSet<SinglePricing> SinglePricings { get; set; }
        public DbSet<SubRegion> SubRegions { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<UnitPricing> UnitPricings { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserGroup> UserGroups { get; set; }
        public DbSet<UserAccess> UserAccesses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(32);
                entity.Property(a => a.AccountPosition).HasConversion<string>().HasMaxLength(32);
                entity.HasIndex(a => a.Code).IsUnique();
                entity.Property(a => a.Code).IsRequired().HasMaxLength(20);
                entity.Property(a => a.Name).IsRequired().HasMaxLength(32);
            });

            modelBuilder.Entity<Bank>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.HasIndex(b => b.Code).IsUnique();
                entity.Property(b => b.Code).IsRequired().HasMaxLength(20);
                entity.Property(b => b.Name).IsRequired().HasMaxLength(32);
            });

            modelBuilder.Entity<Brand>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Name).IsRequired().HasMaxLength(32);
                entity.Property(b => b.Description).HasMaxLength(128);
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.HasIndex(c => c.Code).IsUnique();
                entity.Property(c => c.Code).IsRequired().HasMaxLength(20);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(32);
                entity.Property(c => c.Address).HasMaxLength(128);
                entity.Property(c => c.City).HasMaxLength(32);
                entity.Property(c => c.Country).HasMaxLength(32);
                entity.Property(c => c.Phone).HasMaxLength(32);
                entity.Property(c => c.Email).HasMaxLength(32);
                entity.Property(c => c.Contact).HasMaxLength(32);
                entity.Property(c => c.AccountNumber).HasMaxLength(32);
                entity.Property(c => c.AccountNumberName).HasMaxLength(32);
                entity.Property(c => c.Bank).HasMaxLength(32);
                entity.Property(c => c.Province).HasMaxLength(32);
                entity.Property(c => c.PostalCode).HasMaxLength(32);
                entity.Property(c => c.Fax).HasMaxLength(32);
                entity.Property(c => c.Description).HasMaxLength(128);
                entity.Property(c => c.ARLimitAmount).HasPrecision(18, 2);
                entity.Property(c => c.MaxCreditAmount).HasPrecision(18, 2);

                entity
                    .HasOne(c => c.CustomerGroup)
                    .WithMany()
                    .HasForeignKey(c => c.CustomerGroupId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .Property(c => c.CustomerDiscountType)
                    .HasConversion<string>()
                    .HasMaxLength(32);

                entity
                    .HasOne(c => c.Region)
                    .WithMany()
                    .HasForeignKey(c => c.RegionId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(c => c.SubRegion)
                    .WithMany()
                    .HasForeignKey(c => c.SubRegionId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(c => c.SalesRep)
                    .WithMany()
                    .HasForeignKey(c => c.SalesRepId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(c => c.TaxDocumentOption).HasConversion<string>().HasMaxLength(32);

                entity.Property(c => c.TaxPayerIdentificationNumber).HasMaxLength(32);
                entity.Property(c => c.NationalIdentityNumber).HasMaxLength(32);
                entity.Property(c => c.BusinessPremisesIdentificationNumber).HasMaxLength(32);
                entity.Property(c => c.Passport).HasMaxLength(32);
                entity.Property(c => c.OtherDocumentId).HasMaxLength(32);
                entity.Property(c => c.TINName).HasMaxLength(32);
                entity.Property(c => c.TaxEmail).HasMaxLength(32);
                entity.Property(c => c.TINAddress).HasMaxLength(32);
                entity.Property(c => c.TaxCountry).HasMaxLength(32);

                entity.Property(c => c.TaxUsage).HasConversion<string>().HasMaxLength(32);
                entity.Property(c => c.TaxType).HasConversion<string>().HasMaxLength(32);

                entity
                    .Property(c => c.CustomerTaxValueSource)
                    .HasConversion<string>()
                    .HasMaxLength(32);
            });

            modelBuilder.Entity<CustomerGroupDiscountScheme>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity
                    .HasOne(c => c.Item)
                    .WithMany(i => i.CustomerGroupDiscountSchemes)
                    .HasForeignKey(c => c.ItemId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(c => c.CustomerGroup)
                    .WithMany()
                    .HasForeignKey(c => c.CustomerGroupId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.DepartmentFunction).HasConversion<string>().HasMaxLength(32);
                entity.Property(d => d.Address).HasMaxLength(128);
                entity.Property(d => d.Phone).HasMaxLength(32);
                entity.Property(d => d.Fax).HasMaxLength(32);
                entity.Property(d => d.Whatsapp).HasMaxLength(32);
                entity
                    .HasOne(d => d.Account)
                    .WithMany()
                    .HasForeignKey(d => d.AccountId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Item>(entity =>
            {
                entity.HasKey(i => i.Id);
                entity.Property(i => i.ItemClass).HasConversion<string>().HasMaxLength(32);
                entity.HasIndex(i => i.Code).IsUnique();
                entity.Property(i => i.Code).HasMaxLength(20);
                entity.Property(i => i.Name).IsRequired().HasMaxLength(32);

                entity
                    .HasOne(i => i.ItemType)
                    .WithMany()
                    .HasForeignKey(i => i.ItemTypeId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(i => i.Brand)
                    .WithMany()
                    .HasForeignKey(i => i.BrandId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(i => i.Rack).HasMaxLength(20);
                entity.Property(i => i.ItemStatus).HasConversion<string>().HasMaxLength(32);

                entity
                    .HasOne(i => i.Supplier)
                    .WithMany()
                    .HasForeignKey(i => i.SupplierId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(i => i.Description).HasMaxLength(128);
                entity.Property(i => i.TaxType).HasConversion<string>().HasMaxLength(32);
                entity.Property(i => i.RefCode).HasMaxLength(32);
                entity.Property(i => i.GoodsOrServices).HasConversion<string>().HasMaxLength(32);

                entity
                    .HasOne(i => i.CostOfGoodsSoldAccount)
                    .WithMany()
                    .HasForeignKey(i => i.CostOfGoodsSoldAccountId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(i => i.SalesRevenueAccount)
                    .WithMany()
                    .HasForeignKey(i => i.SalesRevenueAccountId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(i => i.ServicesRevenueAccount)
                    .WithMany()
                    .HasForeignKey(i => i.ServicesRevenueAccountId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(i => i.SupplyAccount)
                    .WithMany()
                    .HasForeignKey(i => i.SupplyAccountId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(i => i.NonInventoryCostAccount)
                    .WithMany()
                    .HasForeignKey(i => i.NonInventoryCostAccountId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(i => i.OtherSupplyAccount)
                    .WithMany()
                    .HasForeignKey(i => i.OtherSupplyAccountId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(i => i.LaborCostAccount)
                    .WithMany()
                    .HasForeignKey(i => i.LaborCostAccountId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(i => i.OverheadCostAccount)
                    .WithMany()
                    .HasForeignKey(i => i.OverheadCostAccountId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ItemType>(entity =>
            {
                entity.HasKey(i => i.Id);
                entity.Property(i => i.Name).HasMaxLength(32);
                entity.Property(i => i.Description).HasMaxLength(128);
            });

            modelBuilder.Entity<JournalEntry>(entity =>
            {
                entity.HasKey(j => j.Id);
                entity.Property(j => j.Description).HasMaxLength(128);
            });

            modelBuilder.Entity<JournalLine>(entity =>
            {
                entity.HasKey(j => j.Id);
                entity
                    .HasOne(j => j.JournalEntry)
                    .WithMany(je => je.JournalLines)
                    .HasForeignKey(j => j.JournalEntryId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Region>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name).HasMaxLength(32);
                entity.HasIndex(r => r.Code).IsUnique();
                entity.Property(r => r.Code).HasMaxLength(32);
            });

            modelBuilder.Entity<SalesRep>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.HasIndex(s => s.Code).IsUnique();
                entity.Property(s => s.Code).IsRequired().HasMaxLength(20);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(32);
                entity.Property(s => s.Address).HasMaxLength(128);
                entity.Property(s => s.City).HasMaxLength(32);
                entity.Property(s => s.Phone).HasMaxLength(32);
                entity.Property(s => s.Email).HasMaxLength(32);
                entity.Property(s => s.Contact).HasMaxLength(32);
                entity.Property(s => s.AccountNumber).HasMaxLength(32);
                entity.Property(s => s.AccountNumberName).HasMaxLength(32);
                entity.Property(s => s.Bank).HasMaxLength(32);
                entity.Property(s => s.Province).HasMaxLength(32);
                entity.Property(s => s.PostalCode).HasMaxLength(32);
                entity.Property(s => s.Fax).HasMaxLength(32);
                entity.Property(s => s.Description).HasMaxLength(128);
                entity.Property(s => s.CommissionSystem).HasConversion<string>().HasMaxLength(32);
                entity.Property(s => s.CommissionAmount).HasPrecision(18, 2);
            });

            modelBuilder.Entity<SubRegion>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.HasIndex(s => s.Code).IsUnique();
                entity.Property(s => s.Code).HasMaxLength(20);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(32);
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.HasIndex(s => s.Code).IsUnique();
                entity.Property(s => s.Code).IsRequired().HasMaxLength(20);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(32);
                entity.Property(s => s.Address).HasMaxLength(128);
                entity.Property(s => s.City).HasMaxLength(32);
                entity.Property(s => s.Phone).HasMaxLength(32);
                entity.Property(s => s.Email).HasMaxLength(32);
                entity.Property(s => s.Contact).HasMaxLength(32);
                entity.Property(s => s.AccountNumber).HasMaxLength(32);
                entity.Property(s => s.AccountNumberName).HasMaxLength(32);
                entity.Property(s => s.Bank).HasMaxLength(32);
                entity.Property(s => s.Province).HasMaxLength(32);
                entity.Property(s => s.PostalCode).HasMaxLength(32);
                entity.Property(s => s.Fax).HasMaxLength(32);
                entity.Property(s => s.Description).HasMaxLength(128);
                entity.Property(s => s.TaxPayerIdNumber).HasMaxLength(32);

                entity
                    .Property(s => s.SupplierTaxValueSource)
                    .HasConversion<string>()
                    .HasMaxLength(32);

                entity.Property(s => s.TaxType).HasConversion<string>().HasMaxLength(32);
            });

            modelBuilder.Entity<Unit>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Name).HasMaxLength(32);
                entity.Property(u => u.Description).HasMaxLength(128);
            });

            modelBuilder.Entity<Pricing>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity
                    .HasOne(p => p.Item)
                    .WithMany(i => i.Pricings)
                    .HasForeignKey(p => p.ItemId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(p => p.Unit)
                    .WithMany()
                    .HasForeignKey(p => p.UnitId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
                entity.Property(p => p.BasePrice).HasPrecision(18, 2);
                entity.Property(p => p.Comission).HasPrecision(18, 2);
            });

            modelBuilder.Entity<AmountPricing>(entity =>
            {
                entity.Property(a => a.PricingType).HasConversion<string>().HasMaxLength(32);
                entity.Property(a => a.Amount1).HasPrecision(18, 2);
                entity.Property(a => a.Amount2).HasPrecision(18, 2);
                entity.Property(a => a.Amount3).HasPrecision(18, 2);
                entity.Property(a => a.Amount4).HasPrecision(18, 2);
            });

            modelBuilder.Entity<LevelPricing>(entity =>
                entity.Property(l => l.PricingType).HasConversion<string>().HasMaxLength(32)
            );

            modelBuilder.Entity<UnitPricing>(entity => entity.Property(u => u.PricingType));

            modelBuilder.Entity<SinglePricing>();

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Name).IsUnique();
                entity.Property(u => u.PasswordHash).HasMaxLength(255);
                entity
                    .HasOne(u => u.UserGroup)
                    .WithMany()
                    .HasForeignKey(u => u.UserGroupId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(u => u.Department)
                    .WithMany()
                    .HasForeignKey(u => u.DepartmentId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<UserGroup>(entity =>
            {
                entity.HasKey(g => g.Id);
                entity.Property(g => g.Name).HasMaxLength(32);
            });

            modelBuilder.Entity<UserAccess>(entity =>
            {
                entity.HasKey(a => new { a.UserGroupId, a.AccessModule });
                entity.Property(a => a.AccessModule).HasConversion<string>().HasMaxLength(32);
            });
        }
    }
}
