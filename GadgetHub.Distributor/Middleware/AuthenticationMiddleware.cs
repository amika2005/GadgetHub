using Microsoft.AspNetCore.Http;

namespace GadgetHub.Distributor.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var distributorId = context.Session.GetString("DistributorId");
            var isLoginPage = context.Request.Path.StartsWithSegments("/Account/Login");

            // If not logged in and not on login page, redirect to login
            if (string.IsNullOrEmpty(distributorId) && !isLoginPage)
            {
                context.Response.Redirect("/Account/Login");
                return;
            }

            // If logged in and on login page, redirect to home
            if (!string.IsNullOrEmpty(distributorId) && isLoginPage)
            {
                context.Response.Redirect("/Home/Index");
                return;
            }

            await _next(context);
        }
    }
} 