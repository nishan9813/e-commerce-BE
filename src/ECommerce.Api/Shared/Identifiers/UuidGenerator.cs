namespace ECommerce.Api.Shared.Identifiers;

internal static class UuidGenerator
{
    public static string Generate() => Guid.CreateVersion7().ToString("N");
}
