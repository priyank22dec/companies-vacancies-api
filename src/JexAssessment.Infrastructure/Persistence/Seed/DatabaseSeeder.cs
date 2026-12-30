using JexAssessment.Domain.Companies;
using Microsoft.EntityFrameworkCore;

namespace JexAssessment.Infrastructure.Persistence.Seed;

/// <summary>Development-only sample data: one company per case of user story 2 (active, only inactive, none).</summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Companies.AnyAsync(cancellationToken))
        {
            return;
        }

        var harbour = new Company("Harbour Logistics", new Address("Wilhelminakade 10", "3072 AP", "Rotterdam"));
        harbour.AddVacancy("Senior .NET Developer", "Build our planning platform in C# and Azure.");
        harbour.AddVacancy("Warehouse Coordinator", null);

        var polder = new Company("Polder Software", new Address("Stationsplein 1", "3511 ED", "Utrecht"));
        var closed = polder.AddVacancy("Frontend Developer", "Vue.js and TypeScript.");
        closed.Deactivate();

        var dune = new Company("Dune Consultancy", new Address("Grote Markt 5", "2511 BG", "Den Haag"));

        db.Companies.AddRange(harbour, polder, dune);
        await db.SaveChangesAsync(cancellationToken);
    }
}
