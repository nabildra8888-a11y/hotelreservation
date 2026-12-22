using HotelReservation.Core.Entities;

namespace HotelReservation.Core.Interfaces;

public interface IAuthService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}

public interface IEmailService
{
    Task SendReservationConfirmationAsync(Reservation reservation);
    Task SendNotificationEmailAsync(string toEmail, string subject, string htmlBody);
}

public interface IQrCodeService
{
    byte[] GenerateQrCodePng(string payload, int pixelsPerModule = 10);
    string BuildReservationPayload(Reservation reservation);
}

public interface IPdfService
{
    byte[] GenerateReservationVoucherPdf(Reservation reservation);
}

public interface IExcelCsvService
{
    byte[] ExportClientsToExcel(IEnumerable<Client> clients);
    byte[] ExportReservationsToExcel(IEnumerable<Reservation> reservations);
    byte[] ExportToCsv<T>(IEnumerable<T> items);
    List<Client> ImportClientsFromCsv(Stream csvStream);
    List<Client> ImportClientsFromExcel(Stream excelStream);
}

public interface IAlertService
{
    Task GenerateDailyAlertsAsync();
    Task<int> GetUnreadCountAsync();
}
