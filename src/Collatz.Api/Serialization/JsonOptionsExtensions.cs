using System.Text.Json.Serialization;

namespace Collatz.Api.Serialization;

internal static class JsonOptionsExtensions
{
    public static IMvcBuilder AddSnakeCaseJson(this IMvcBuilder builder)
    {
        builder.AddJsonOptions(opts =>
        {
            opts.JsonSerializerOptions.PropertyNamingPolicy = SnakeCaseNamingPolicy.Instance;
            opts.JsonSerializerOptions.DictionaryKeyPolicy = SnakeCaseNamingPolicy.Instance;
            opts.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });
        return builder;
    }
}