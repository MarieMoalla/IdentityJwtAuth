using Microsoft.AspNetCore.Authentication;

namespace Identity.Models
{
    public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
    {
        public const string SchemeName = "ApiKey";
        public string HeaderName { get; set; } = "X-Api-Key";
    }
}
