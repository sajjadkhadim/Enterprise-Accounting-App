
namespace Accounting.FixedAssets.Application.Exceptions;

public sealed class FixedAssetIntercompanySettingsConcurrencyException
    : Exception
{
    public FixedAssetIntercompanySettingsConcurrencyException(
        string message)
        : base(message)
    {
    }

    public FixedAssetIntercompanySettingsConcurrencyException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}
