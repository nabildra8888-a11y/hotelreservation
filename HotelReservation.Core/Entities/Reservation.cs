using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Entities;

public class Reservation
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string ReservationCode { get; set; } = string.Empty;

    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public int RoomId { get; set; }
    public Room? Room { get; set; }

    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }

    public int NumberOfGuests { get; set; } = 1;

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalPrice { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    [MaxLength(500)]
    public string? Notes { get; set; }

    public string? QrCodePayload { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [NotMapped]
    public int Nights => Math.Max(1, (CheckOutDate.Date - CheckInDate.Date).Days);
}
