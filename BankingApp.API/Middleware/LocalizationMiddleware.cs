using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace BankingApp.API.Middleware
{
    public class LocalizationMiddleware
    {
        private readonly RequestDelegate _next;
        public LocalizationMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            var lang = context.Request.Headers["Accept-Language"].ToString();
            if (!string.IsNullOrWhiteSpace(lang))
            {
                try
                {
                    var culture = CultureInfo.GetCultureInfo(lang.Split(',')[0]);
                    CultureInfo.CurrentCulture = culture;
                    CultureInfo.CurrentUICulture = culture;
                }
                catch { }
            }
            await _next(context);
        }
    }
}
