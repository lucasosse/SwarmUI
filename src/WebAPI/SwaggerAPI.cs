using Newtonsoft.Json.Linq;
using SwarmUI.Core;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using SwarmUI.Accounts;

namespace SwarmUI.WebAPI;

[API.APIClass("Swagger JSON endpoints.")]
public static class SwaggerAPI
{
    public static void Register()
    {
        API.RegisterAPICall(GetSwaggerJson, false);
    }

    [API.APIDescription("Gets the OpenAPI 3 JSON spec for the SwarmUI API.", "Returns the full Swagger JSON schema.")]
    public static async Task<JObject> GetSwaggerJson(Session session)
    {
        JObject paths = new JObject();
        foreach (var handler in API.APIHandlers.Values.OrderBy(h => h.Name))
        {
            if (handler.IsWebSocket) continue; // Skip websockets for basic HTTP Swagger testing
            
            JObject schemaProps = new JObject();
            
            ParameterInfo[] paramInf = handler.Original.GetParameters()
                .Where(m => m.ParameterType != typeof(Session) && m.ParameterType != typeof(System.Net.WebSockets.WebSocket) && m.ParameterType != typeof(Microsoft.AspNetCore.Http.HttpContext))
                .ToArray();

            foreach (var param in paramInf)
            {
                var desc = param.GetCustomAttribute<API.APIParameterAttribute>()?.Description ?? "";
                string typeStr = param.ParameterType == typeof(int) || param.ParameterType == typeof(long) ? "integer" :
                                 param.ParameterType == typeof(bool) ? "boolean" :
                                 param.ParameterType == typeof(float) || param.ParameterType == typeof(double) ? "number" : "string";
                                 
                schemaProps[param.Name] = new JObject()
                {
                    ["type"] = typeStr,
                    ["description"] = desc
                };
            }
            
            schemaProps["session_id"] = new JObject()
            {
                ["type"] = "string",
                ["description"] = "Your active Session ID. Required unless route is sessionless."
            };

            JObject methodDesc = new JObject()
            {
                ["summary"] = handler.Original.GetCustomAttribute<API.APIDescriptionAttribute>()?.Description ?? "(No description)",
                ["requestBody"] = new JObject()
                {
                    ["content"] = new JObject()
                    {
                        ["application/json"] = new JObject()
                        {
                            ["schema"] = new JObject()
                            {
                                ["type"] = "object",
                                ["properties"] = schemaProps
                            }
                        }
                    }
                },
                ["responses"] = new JObject()
                {
                    ["200"] = new JObject()
                    {
                        ["description"] = "Successful response"
                    }
                }
            };

            paths[$"/API/{handler.Name}"] = new JObject()
            {
                ["post"] = methodDesc
            };
        }

        JObject root = new JObject()
        {
            ["openapi"] = "3.0.1",
            ["info"] = new JObject()
            {
                ["title"] = "SwarmUI API",
                ["version"] = "1.0"
            },
            ["paths"] = paths
        };

        return root;
    }
}
