using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Registers the services of the sign-in relay: the named HTTP client <see cref="Constants.Default.HttpClientName"/> used for every request to the user authentication service, with the short timeout <see cref="Constants.Default.HttpClientTimeoutSeconds"/>, and the options <see cref="Classes.UserWebAPIUIOptions"/> (the settings tabs this host offers) with their default of all three tabs.
        /// <para>Called explicitly by each UI host from its <c>Program.cs</c>. This library is never deployed as a DiGi.WebAPI.WindowsService extension, whose reflection would otherwise find this method too: its <see cref="Classes.UserController"/> answers <c>user/login</c>, a route DiGi.User.WebAPI already serves on api.digiproject.uk.</para>
        /// </summary>
        /// <param name="serviceCollection">The service collection of the host. This value can be null.</param>
        /// <returns>A task that completes when the services are registered.</returns>
        public static async Task InitializeAsync(this IServiceCollection? serviceCollection)
        {
            if (serviceCollection is null)
            {
                return;
            }

            serviceCollection.AddHttpClient(Constants.Default.HttpClientName, httpClient => httpClient.Timeout = TimeSpan.FromSeconds(Constants.Default.HttpClientTimeoutSeconds));

            // IOptions<UserWebAPIUIOptions>, so a host that configures its SettingsTabs and one that does not both
            // resolve; the unconfigured one gets the class's default - all three tabs.
            serviceCollection.AddOptions();

            await Task.CompletedTask;
        }
    }
}
