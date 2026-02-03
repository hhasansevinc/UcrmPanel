using Domain.Abstract;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;

namespace Persistance.Context;

public class EfContext : IdentityDbContext<AppUser, AppRole, int>, IUnitOfWork
{
    public EfContext(DbContextOptions options) : base(options)
    {

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var statusProperty = Expression.Property(parameter, nameof(BaseEntity.Status));
                var filter = Expression.Lambda(Expression.Equal(statusProperty, Expression.Constant(true)), parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
            }

            var decimalProperties = entityType.GetProperties()
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));

            foreach (var property in decimalProperties)
            {
                property.SetPrecision(18);
                property.SetScale(6);
            }
        }
        base.OnModelCreating(modelBuilder);
    }
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        HttpContextAccessor httpContextAccessor = new();
        string userIdString = httpContextAccessor
            .HttpContext?
            .User?
            .Claims?
            .FirstOrDefault(p => p.Type == ClaimTypes.NameIdentifier)?
            .Value ?? "1";

        int UserId = int.Parse(userIdString);
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(x => x.CreateAt).CurrentValue = DateTime.Now;
                entry.Property(x => x.Status).CurrentValue = true;
                entry.Property(x => x.CreatedUserId)
                   .CurrentValue = UserId;
            }

            if (entry.State == EntityState.Modified)
            {
                if (entry.Property(p => p.Status).CurrentValue == false)
                {
                    entry.Property(x => x.DeleteAt).CurrentValue = DateTime.Now;
                    entry.Property(x => x.DeleteUserId).CurrentValue = UserId;
                }
                else
                {
                    entry.Property(x => x.UpdateAt).CurrentValue = DateTime.Now;
                    entry.Property(x => x.UpdatedUserId)
                      .CurrentValue = UserId;
                }
                    
            }
            if (entry.State == EntityState.Deleted)
            {
                throw new ArgumentException("Db'den direkt silme işlemi yapamazsınız");
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
    public DbSet<Member> Members { get; set; }
    public DbSet<Licence> Licences { get; set; }
    public DbSet<LicenceGroup> LicenceGroups { get; set; }
    public DbSet<LicenceKey> LicenceKeys { get; set; }
    public DbSet<LicenceSale> LicenceSales { get; set; }
    public DbSet<Distributor> Distributors { get; set; }
    public DbSet<Basket> Baskets { get; set; }
    public DbSet<BasketItem> BasketItems { get; set; }
    public DbSet<ExceptionScheme> ExceptionSchemes { get; set; }
    public DbSet<WebSiteForm> WebSiteForms { get; set; }
    public DbSet<Announcement> Announcements { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Agent> Agents { get; set; }
    public DbSet<AgentException> AgentExceptions { get; set; }
    public DbSet<Motto> Mottos { get; set; }
    public DbSet<CrmPolicyText> CrmPolicyTexts { get; set; }
    public DbSet<InvoiceInfo> InvoiceInfos { get; set; }
    public DbSet<LicencePrice> LicencePrices { get; set; }
    public DbSet<SmsLog> SmsLogs { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<MailBox> MailBoxes { get; set; }
    public DbSet<MailBoxAttachment> MailBoxAttachments { get; set; }
    public DbSet<MailParameter> MailParameters { get; set; }
}
