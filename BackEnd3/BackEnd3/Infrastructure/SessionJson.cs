using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace Backend3.Infrastructure;

public static class SessionJson
{
    public static void SetJson<T>(this ISession session, string key, T value)
        => session.SetString(key, JsonSerializer.Serialize(value));

    public static T? GetJson<T>(this ISession session, string key)
    {
        var s = session.GetString(key);
        return s == null ? default : JsonSerializer.Deserialize<T>(s);
    }
}
