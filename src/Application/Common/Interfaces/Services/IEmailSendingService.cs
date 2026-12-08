namespace Application.Common.Interfaces.Services;

public interface IEmailSendingService
{
    Task SendRoomCreatedNotificationAsync(string roomNumber, CancellationToken cancellationToken);
}