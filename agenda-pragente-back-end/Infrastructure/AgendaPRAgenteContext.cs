using agendaPRAgente.Domain.Entity;
using agendaPRAgente.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace agendaPRAgente.Infrastructure;
public class AgendaPRAgenteContext : DbContext
{
    public AgendaPRAgenteContext(DbContextOptions options)
        : base(options) { }

    public DbSet<Profile> Profiles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<VerificationCode> VerificationCodes { get; set; }
    public DbSet<PaymentPlan> PaymentPlans { get; set; }
    public DbSet<Feature> Features { get; set; }
    public DbSet<Billing> Billings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Profile>(e =>
        {
            e.HasKey(k => k.Id);
            e.ToTable("profile");
            e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");

            e.HasOne(e => e.Address).WithOne(e => e.Profile);
            e.HasOne(e => e.WabaDetails).WithOne(e => e.Profile);
            e.HasOne(e => e.ContactPhone);
            e.HasMany(e => e.Users);
            e.HasMany(e => e.BillingHistory);
        });

        modelBuilder.Entity<ContactPhone>(e =>
        {
            e.HasKey(e => e.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<Address>(e => e.HasKey(e => e.Id));
        modelBuilder.Entity<WabaDetails>(e => e.HasKey(e => e.Id));
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(e => e.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            e.HasOne(e => e.Profile).WithMany(e => e.Users).HasForeignKey(e => e.ProfileId);
        });

        modelBuilder.Entity<VerificationCode>(e =>
        {
            e.HasKey(e => e.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<PaymentPlan>(e =>
        {
            e.HasKey(e => e.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");

            e.HasMany(x => x.Features)
              .WithMany(x => x.PaymentPlans);
            
        });

        modelBuilder.Entity<Billing>(e =>
        {
            e.HasKey(e => e.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");

            e.HasOne(x => x.Plan);
        });
    }
}