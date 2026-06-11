using Newtonsoft.Json.Linq;
using SwarmUI.Core;
using System.Threading.Tasks;
using SwarmUI.Utils;
using System.Net.Http;
using System;
using SwarmUI.Accounts;

namespace SwarmUI.WebAPI;

[API.APIClass("Booru API proxy for tag autocompletion.")]
public static class BooruAPI
{
    public static void Register()
    {
        API.RegisterAPICall(GetBooruTags, false, Permissions.FundamentalGenerateTabAccess);
    }

    private static HttpClient Client = new();

    [API.APIDescription("Proxies a query to the configured *booru API for tag suggestions.",
        """
            "tags": [
                {
                    "name": "1girl",
                    "post_count": 5000000
                }
            ]
        """)]
    public static async Task<JObject> GetBooruTags(Session session, string query)
    {
        string endpoint = session.User.Settings.AutoComplete.BooruAPIEndpoint;
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            return new JObject() { ["tags"] = new JArray() };
        }

        try
        {
            string url = endpoint.Replace("{query}", Uri.EscapeDataString(query));
            
            // Add a User-Agent, Danbooru requires it
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "SwarmUI/1.0");

            string auth = session.User.Settings.AutoComplete.BooruAPIAuth;
            if (!string.IsNullOrWhiteSpace(auth))
            {
                string b64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(auth));
                request.Headers.Add("Authorization", $"Basic {b64}");
            }

            HttpResponseMessage response = await Client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                
                // Danbooru returns a JArray directly: [ { "id": 123, "name": "tag", "post_count": 5 } ]
                // Gelbooru returns { "tag": [ { "id": 123, "name": "tag", "count": 5 } ] }
                JToken parsed = JToken.Parse(content);
                JArray tags = new JArray();

                if (parsed is JArray arr)
                {
                    foreach (JObject item in arr)
                    {
                        tags.Add(new JObject()
                        {
                            ["name"] = item["name"]?.ToString() ?? "",
                            ["post_count"] = item["post_count"]?.ToObject<long>() ?? item["count"]?.ToObject<long>() ?? 0
                        });
                    }
                }
                else if (parsed is JObject obj && obj["tag"] is JArray gelTags)
                {
                    foreach (JObject item in gelTags)
                    {
                        tags.Add(new JObject()
                        {
                            ["name"] = item["name"]?.ToString() ?? "",
                            ["post_count"] = item["count"]?.ToObject<long>() ?? 0
                        });
                    }
                }

                return new JObject() { ["tags"] = tags };
            }
        }
        catch (Exception ex)
        {
            Logs.Warning($"Failed to fetch from Booru API: {ex.Message}");
        }

        return new JObject() { ["tags"] = new JArray() };
    }
}
