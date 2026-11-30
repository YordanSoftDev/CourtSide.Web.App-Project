namespace CourtSide.Infrastructure.Extensions
{
    using CourtSide.Infrastructure.Middlewares;
    using Microsoft.AspNetCore.Builder;

    public static class AdminRedirectionMiddlewareExtensions
    {
        public static IApplicationBuilder UseAdminHomePageRedirection(this IApplicationBuilder app, string adminHomePagePath)
        {
            app.UseMiddleware<AdminRedirectionMiddleware>(adminHomePagePath);

            return app;
        }
    }
}
