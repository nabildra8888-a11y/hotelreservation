using System.ComponentModel.DataAnnotations;
using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Entities;

public class Room
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string RoomNumber { get; set; } = string.Empty;

    public int Floor { get; set; } = 1;

    public int RoomTypeId { get; set; }
    public RoomType? RoomType { get; set; }

    public RoomStatus Status { get; set; } = RoomStatus.Available;

    public bool IsActive { get; set; } = true;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
