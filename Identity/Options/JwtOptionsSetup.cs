using Microsoft.Extensions.Options;

namespace Identity.Options
{
    public class JwtOptionsSetup(IConfiguration configuration) : IConfigureOptions<JwtOptions>
    {
        public void Configure(JwtOptions options)
        {
            configuration.GetSection(JwtOptions.SectionName).Bind(options);
        }
    }
}
