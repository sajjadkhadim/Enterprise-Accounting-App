
namespace Accounting.Notifications.Application.Exceptions;

public sealed class DuplicateNotificationException : Exception
{
    public DuplicateNotificationException(string message)
        : base(message)
    {
    }
}
