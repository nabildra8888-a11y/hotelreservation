using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Entities;

public class Payment
{
    public int Id { get; set; }

    public int ReservationId { get; set; }
    public Reservation? Reservation { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    public PaymentMethod Method { get; set; } = PaymentMethod.CreditCard;

    public PaymentStatus Status { get; set; } = PaymentStatus.Paid;

    [MaxLength(80)]
    public string? Reference { get; set; }
}
