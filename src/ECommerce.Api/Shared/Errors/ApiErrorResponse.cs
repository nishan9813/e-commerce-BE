using System.Globalization;
using Microsoft.AspNetCore.WebUtilities;

namespace ECommerce.Api.Shared.Errors;

public sealed record ApiErrorResponse<T>(string Code, string Message, T? Data, DateTimeOffset Time)
    where T : class
{
    internal static ApiErrorResponse<T> Create(int statusCode, string? message = null, T? data = null) =>
        new(statusCode.ToString(CultureInfo.InvariantCulture), message ?? ReasonPhrases.GetReasonPhrase(statusCode),
            data, DateTimeOffset.UtcNow);
}
