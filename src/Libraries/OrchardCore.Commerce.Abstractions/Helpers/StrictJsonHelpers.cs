using System.Text.Json;
using System.Text.Json.Nodes;

namespace OrchardCore.Commerce.Abstractions.Helpers;

public static class StrictJsonHelpers
{
    public static JsonObject ToJsonObject(object obj) =>
        JObject.FromObject(obj) ?? throw new JsonException($"Couldn't serialize \"{obj}\" into {nameof(JsonObject)}.");
}
