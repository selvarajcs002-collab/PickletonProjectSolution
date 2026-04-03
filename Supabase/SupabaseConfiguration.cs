using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Supabase;

namespace PickleonProjectSolution.Supabase
{
    /// <summary>
    /// Registers and initializes a Supabase Client using configuration keys:
    /// "Supabase:Url" and "Supabase:Key".
    /// </summary>
    public static class SupabaseConfiguration
    {
        public static async Task AddSupabaseClient(IServiceCollection services, IConfiguration configuration)
        {
            var url = configuration["Supabase:Url"];
            var key = configuration["Supabase:Key"];

            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key))
            {
                throw new InvalidOperationException("Supabase URL or Key is missing from configuration.");
            }

            var client = new Client(url, key);
            await client.InitializeAsync();

            services.AddSingleton(client);
        }
    }
}