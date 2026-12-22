namespace HotelReservation.Core.Enums;

public enum UserRole
{
    Admin = 1,
    Manager = 2,
    Receptionist = 3
}

public enum RoomStatus
{
    Available = 1,
    Occupied = 2,
    Maintenance = 3,
    Reserved = 4
}

public enum ReservationStatus
{
    Pending = 1,
    Confirmed = 2,
    CheckedIn = 3,
    CheckedOut = 4,
    Cancelled = 5
}

public enum PaymentMethod
{
    Cash = 1,
    CreditCard = 2,
    BankTransfer = 3,
    Online = 4
}

public enum PaymentStatus
{
    Pending = 1,
    Paid = 2,
    Partial = 3,
    Refunded = 4
}

public enum AlertType
{
    CheckInToday = 1,
    CheckOutToday = 2,
    PendingPayment = 3,
    MaintenanceRequired = 4,
    NewReservation = 5
}
