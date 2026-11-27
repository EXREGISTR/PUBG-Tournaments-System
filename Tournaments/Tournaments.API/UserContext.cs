using Application.Common;
using JwtAuth;

namespace API;

internal sealed class UserContext(IHttpContextAccessor accessor) : IUserContext {
    public Guid GetUserId() {
        if (accessor.HttpContext == null) {
            throw new InvalidOperationException("No http context");
        }

        return accessor.HttpContext.GetUserId();
    }
    
    public bool IsAdmin() {
        if (accessor.HttpContext == null) {
            throw new InvalidOperationException("No http context");
        }
        
        return accessor.HttpContext.IsAdmin();
    }
}