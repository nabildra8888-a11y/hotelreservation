using HotelReservation.Core.Entities;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(HotelDbContext context, IAuthService authService)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await context.Employees.AnyAsync())
        {
            context.Employees.AddRange(
                new Employee
                {
                    FullName = "Admin Principal",
                    Username = "admin",
                    Email = "admin@grandhotel.ma",
                    Phone = "+212 600-000001",
                    Role = UserRole.Admin,
                    PasswordHash = authService.HashPassword("Admin@123"),
                    IsActive = true
                },
                new Employee
                {
                    FullName = "Sara Bennani",
                    Username = "sara.b",
                    Email = "sara@grandhotel.ma",
                    Phone = "+212 600-000002",
                    Role = UserRole.Manager,
                    PasswordHash = authService.HashPassword("Manager@123"),
                    IsActive = true
                },
                new Employee
                {
                    FullName = "Youssef El Amrani",
                    Username = "youssef.r",
                    Email = "youssef@grandhotel.ma",
                    Phone = "+212 600-000003",
                    Role = UserRole.Receptionist,
                    PasswordHash = authService.HashPassword("Reception@123"),
                    IsActive = true
                }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.RoomTypes.AnyAsync())
        {
            var standard = new RoomType
            {
                Name = "Chambre Standard",
                Description = "Chambre confortable avec lit double, bureau et vue sur le jardin.",
                BasePricePerNight = 650m,
                Capacity = 2,
                Amenities = "Wi-Fi, Climatisation, TV HD, Coffre-fort",
                ImagePath = "https://images.unsplash.com/photo-1611892440504-42a792e24d32?w=800"
            };
            var deluxe = new RoomType
            {
                Name = "Chambre Deluxe",
                Description = "Chambre spacieuse avec balcon privé, coin salon et vue piscine.",
                BasePricePerNight = 1100m,
                Capacity = 3,
                Amenities = "Wi-Fi, Climatisation, Smart TV, Minibar, Balcon",
                ImagePath = "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800"
            };
            var suite = new RoomType
            {
                Name = "Suite Royale",
                Description = "Suite luxueuse avec salon séparé, jacuzzi et service VIP 24h/24.",
                BasePricePerNight = 2400m,
                Capacity = 4,
                Amenities = "Wi-Fi Fibre, Jacuzzi, Salon, Minibar, Room Service VIP, Vue Panoramique",
                ImagePath = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800"
            };

            context.RoomTypes.AddRange(standard, deluxe, suite);
            await context.SaveChangesAsync();

            context.Rooms.AddRange(
                new Room { RoomNumber = "101", Floor = 1, RoomTypeId = standard.Id, Status = RoomStatus.Available },
                new Room { RoomNumber = "102", Floor = 1, RoomTypeId = standard.Id, Status = RoomStatus.Available },
                new Room { RoomNumber = "103", Floor = 1, RoomTypeId = standard.Id, Status = RoomStatus.Maintenance },
                new Room { RoomNumber = "201", Floor = 2, RoomTypeId = deluxe.Id, Status = RoomStatus.Available },
                new Room { RoomNumber = "202", Floor = 2, RoomTypeId = deluxe.Id, Status = RoomStatus.Reserved },
                new Room { RoomNumber = "301", Floor = 3, RoomTypeId = suite.Id, Status = RoomStatus.Available },
                new Room { RoomNumber = "302", Floor = 3, RoomTypeId = suite.Id, Status = RoomStatus.Available }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Clients.AnyAsync())
        {
            var c1 = new Client
            {
                FullName = "Karim Tazi",
                Email = "karim.tazi@email.com",
                Phone = "+212 661-123456",
                IdentityNumber = "AB123456",
                Address = "14 Rue Mohammed V, Casablanca",
                PasswordHash = authService.HashPassword("Client@123")
            };
            var c2 = new Client
            {
                FullName = "Amina Idrissi",
                Email = "amina.idrissi@email.com",
                Phone = "+212 662-654321",
                IdentityNumber = "CD789012",
                Address = "28 Avenue Hassan II, Rabat",
                PasswordHash = authService.HashPassword("Client@123")
            };
            context.Clients.AddRange(c1, c2);
            await context.SaveChangesAsync();

            var room202 = await context.Rooms.FirstAsync(r => r.RoomNumber == "202");
            var res = new Reservation
            {
                ReservationCode = "RES-" + DateTime.UtcNow.ToString("yyyyMMdd") + "-0001",
                ClientId = c1.Id,
                RoomId = room202.Id,
                CheckInDate = DateTime.Today,
                CheckOutDate = DateTime.Today.AddDays(3),
                NumberOfGuests = 2,
                TotalPrice = 3300m,
                Status = ReservationStatus.Confirmed,
                Notes = "Arrivée prévue vers 15h00"
            };
            res.QrCodePayload = $"HOTEL-RES|{res.ReservationCode}|{c1.FullName}|Room:{room202.RoomNumber}|{res.CheckInDate:yyyy-MM-dd}->{res.CheckOutDate:yyyy-MM-dd}";
            context.Reservations.Add(res);
            await context.SaveChangesAsync();

            context.Payments.Add(new Payment
            {
                ReservationId = res.Id,
                Amount = 3300m,
                Method = PaymentMethod.CreditCard,
                Status = PaymentStatus.Paid,
                Reference = "TXN-894512"
            });

            context.Alerts.Add(new Alert
            {
                Title = "Arrivée prévue aujourd'hui",
                Message = $"Le client {c1.FullName} (Réservation {res.ReservationCode}) arrive aujourd'hui en chambre {room202.RoomNumber}.",
                Type = AlertType.CheckInToday,
                IsRead = false
            });
            await context.SaveChangesAsync();
        }
    }
}
