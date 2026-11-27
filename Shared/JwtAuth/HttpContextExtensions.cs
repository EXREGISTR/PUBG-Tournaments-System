using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;

namespace JwtAuth;

public static class HttpContextExtensions {
    extension(HttpContext httpContext) {
        public Guid GetUserId() {
            if (httpContext.User.Identity?.IsAuthenticated == false) {
                throw new InvalidOperationException("No identity or is not authenticated");
            }
            
            var rawUserId = 
                httpContext.User.FindFirst(x => x.Type == JwtRegisteredClaimNames.Sub)?.Value 
                ?? throw new InvalidOperationException("No user id");
            
            return Guid.Parse(rawUserId);
        }

        public bool IsAdmin() =>
            httpContext.User.Identity?.IsAuthenticated == true && 
            httpContext.User.IsInRole(nameof(UserRole.Admin));
    }
}