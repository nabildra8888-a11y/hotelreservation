using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelReservation.Core.Entities;

public class RoomType
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal BasePricePerNight { get; set; }

    public int Capacity { get; set; } = 2;

    [MaxLength(300)]
    public string? ImagePath { get; set; }

    [MaxLength(300)]
    public string Amenities { get; set; } = "Wi-Fi, Climatisation, TV, Coffre-fort";

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
