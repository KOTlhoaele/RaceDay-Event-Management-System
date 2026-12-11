using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace RaceDay.Web.Services
{
    public class CookieDelegatingHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CookieDelegatingHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context != null && context.Request.Cookies.Count > 0)
            {
                //This is to build a combined cookie header from all incoming browser cookies
                var cookieHeader = string.Join("; ", context.Request.Cookies.Select(c => $"{c.Key}={c.Value}"));

                //This is to make sure that there is no duplicate headers if one already exists
                if (request.Headers.Contains("Cookie"))
                {
                    request.Headers.Remove("Cookie");
                }
                request.Headers.Add("Cookie", cookieHeader);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}