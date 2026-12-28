using auth_blaze.Authentication;
using auth_blaze.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace auth_blaze.Configuration
{
    public static class AuthBlazeExtensions
    {
        public static IServiceCollection AddAuthBlaze(this IServiceCollection services, Action<AuthBlazeOptions> configure)
        {
            var options = new AuthBlazeOptions();
            configure(options);
            services.AddSingleton<IAuthBlaze, AuthBlazeImplementation>(sp =>
            {
                // Resolve IHttpContextAccessor if needed, but for now just pass options.
                return new AuthBlazeImplementation(options);
            });
            return services;
        }

        public static IApplicationBuilder UseAuthBlaze(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthBlazeMiddleware>();
        }
    }
}
