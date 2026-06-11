using Newtonsoft.Json.Linq;
using SwarmUI.Core;
using System.IO;
using System.Threading.Tasks;
using SwarmUI.Accounts;

namespace SwarmUI.WebAPI;

[API.APIClass("Shared template configuration API.")]
public static class TemplateAPI
{
    public static void Register()
    {
        API.RegisterAPICall(GetSharedTemplates, false, Permissions.FundamentalGenerateTabAccess);
        API.RegisterAPICall(SaveSharedTemplates, true, Permissions.FundamentalGenerateTabAccess);
    }

    [API.APIDescription("Gets the shared quick templates.",
        """
            "templates": {
                "My Template": "masterpiece, best quality, etc"
            }
        """)]
    public static async Task<JObject> GetSharedTemplates(Session session)
    {
        string path = "Data/QuickTemplates.json";
        if (File.Exists(path))
        {
            try
            {
                string content = await File.ReadAllTextAsync(path);
                JObject templates = JObject.Parse(content);
                return new JObject() { ["templates"] = templates };
            }
            catch
            {
                return new JObject() { ["templates"] = new JObject() };
            }
        }
        return new JObject() { ["templates"] = new JObject() };
    }

    [API.APIDescription("Saves the shared quick templates.",
        """
            "success": true
        """)]
    public static async Task<JObject> SaveSharedTemplates(Session session,
        [API.APIParameter("The new templates dictionary.")] JObject templates)
    {
        string path = "Data/QuickTemplates.json";
        await File.WriteAllTextAsync(path, templates.ToString(Newtonsoft.Json.Formatting.Indented));
        return new JObject() { ["success"] = true };
    }
}
