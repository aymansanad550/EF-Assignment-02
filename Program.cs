using EventHub;
using EventHub.Entities;
using Microsoft.EntityFrameworkCore;

using var db = new EventHubContext();

db.Database.EnsureDeleted();
db.Database.EnsureCreated();
Console.WriteLine("Database created.");

var organizer = new Organizer
{
    Name = "Sara Hassan",
    CompanyName = "Nile Events",
    IsVerified = true,
    Profile = new OrganizerProfile
    {
        Biography = "We organize tech meetups and conferences.",
        WebsiteUrl = "https://nileevents.example.com",
        LogoUrl = "https://nileevents.example.com/logo.png"
    },
    Events =
    {
        new Event
        {
            Title = "Dotnet Day",
            Description = "A full day of talks about .NET and EF Core.",
            StartDate = new DateTime(2027, 3, 10, 9, 0, 0),
            EndDate = new DateTime(2027, 3, 10, 17, 0, 0),
            MaxAttendees = 200
        },
        new Event
        {
            Title = "Open Mic Night",
            Description = "Short talks from the community.",
            StartDate = new DateTime(2027, 4, 2, 19, 0, 0),
            MaxAttendees = 50
        }
    }
};

var attendee = new Attendee
{
    FullName = "Omar Khaled",
    Email = "omar.khaled@example.com",
    Street = "12 Tahrir St",
    City = "Cairo",
    Country = "Egypt",
    PostalCode = "11511",
    Badge = new Badge
    {
        BadgeNumber = 1001,
        IssuedDate = DateTime.Today,
        Tier = BadgeTier.VIP
    }
};

db.Organizers.Add(organizer);
db.Attendees.Add(attendee);
db.SaveChanges();

Console.WriteLine("\nOrganizers:");
foreach (var o in db.Organizers.Include(o => o.Profile).Include(o => o.Events))
{
    Console.WriteLine($"{o.Name} ({o.CompanyName}) verified: {o.IsVerified}");
    Console.WriteLine($"  Profile: {o.Profile.Biography} | {o.Profile.WebsiteUrl}");
    foreach (var e in o.Events)
        Console.WriteLine($"  Event: {e.Title} | {e.StartDate:g} | max {e.MaxAttendees}");
}

Console.WriteLine("\nAttendees:");
foreach (var a in db.Attendees.Include(a => a.Badge))
{
    Console.WriteLine($"{a.FullName} | {a.Email} | {a.FullAddress}");
    Console.WriteLine($"  Badge #{a.Badge.BadgeNumber} | {a.Badge.Tier} | issued {a.Badge.IssuedDate:d}");
}

Console.WriteLine("\nTables and columns:");
foreach (var entity in db.Model.GetEntityTypes())
{
    Console.WriteLine($"Table {entity.GetTableName()}");
    foreach (var p in entity.GetProperties())
        Console.WriteLine($"  {p.GetColumnName()} | {p.GetColumnType()} | MaxLength: {p.GetMaxLength()?.ToString() ?? "-"} | Nullable: {p.IsNullable}");
}
