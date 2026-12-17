using Microsoft.AspNetCore.Identity;
using MovieTicketBooking.Core.Entities;

namespace MovieTicketBooking.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(
            AppDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Roles
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("Customer"))
                await roleManager.CreateAsync(new IdentityRole("Customer"));

            // Admin user
            if (await userManager.FindByEmailAsync("admin@moviebooking.com") is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@moviebooking.com",
                    Email = "admin@moviebooking.com",
                    FullName = "System Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Sample movies/theatres/shows — only seed once
            if (context.Movies.Any()) return;

            var movie1 = new Movie
            {
                Title = "Interstellar",
                Description = "A team travels through a wormhole in space in an attempt to save humanity.",
                Genre = "Sci-Fi",
                Language = "English",
                DurationMinutes = 169,
                PosterUrl = "https://example.com/interstellar.jpg",
                ReleaseDate = new DateTime(2014, 11, 7),
                Rating = 8.6
            };

            var movie2 = new Movie
            {
                Title = "The Dark Knight",
                Description = "Batman faces the Joker, a criminal mastermind who seeks chaos in Gotham.",
                Genre = "Action",
                Language = "English",
                DurationMinutes = 152,
                PosterUrl = "https://example.com/darkknight.jpg",
                ReleaseDate = new DateTime(2008, 7, 18),
                Rating = 9.0
            };

            var theatre = new Theatre
            {
                Name = "PVR Cinemas",
                City = "Bangalore",
                Address = "MG Road, Bangalore"
            };

            var screen1 = new Screen { Name = "Screen 1", TotalSeats = 20, Theatre = theatre };
            var screen2 = new Screen { Name = "Screen 2 (IMAX)", TotalSeats = 20, Theatre = theatre };

            var seatsScreen1 = new List<Seat>();
            var seatsScreen2 = new List<Seat>();

            foreach (var row in new[] { "A", "B" })
            {
                for (int i = 1; i <= 10; i++)
                {
                    seatsScreen1.Add(new Seat { SeatNumber = $"{row}{i}", Row = row, Screen = screen1, Type = SeatType.Normal });
                    seatsScreen2.Add(new Seat { SeatNumber = $"{row}{i}", Row = row, Screen = screen2, Type = row == "A" ? SeatType.Premium : SeatType.Normal });
                }
            }

            screen1.Seats = seatsScreen1;
            screen2.Seats = seatsScreen2;
            theatre.Screens = new List<Screen> { screen1, screen2 };

            var show1 = new Show
            {
                Movie = movie1,
                Screen = screen1,
                ShowDateTime = DateTime.UtcNow.Date.AddDays(1).AddHours(18),
                TicketPrice = 250.00m
            };

            var show2 = new Show
            {
                Movie = movie2,
                Screen = screen2,
                ShowDateTime = DateTime.UtcNow.Date.AddDays(1).AddHours(21),
                TicketPrice = 350.00m
            };

            context.Movies.AddRange(movie1, movie2);
            context.Theatres.Add(theatre);
            context.Shows.AddRange(show1, show2);

            await context.SaveChangesAsync();
        }
    }
}