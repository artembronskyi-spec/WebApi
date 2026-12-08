using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class EmailSendingService(ILogger<EmailSendingService> logger) : IEmailSendingService
{
    public Task SendRoomCreatedNotificationAsync(string roomNumber, CancellationToken cancellationToken)
    {
        logger.LogInformation("Notification sent: Room {RoomNumber} has been created.", roomNumber);
        return Task.CompletedTask;
    }
}