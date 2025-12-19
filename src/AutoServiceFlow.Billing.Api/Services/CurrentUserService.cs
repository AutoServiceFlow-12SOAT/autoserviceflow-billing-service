using System.Security.Claims;

namespace AutoServiceFlow.Billing.Api.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public string? Cpf => User?.FindFirst("cpf")?.Value;
    
    public string? Username => User?.FindFirst(ClaimTypes.Name)?.Value;
    
    public string? Role => User?.FindFirst(ClaimTypes.Role)?.Value;
    
    public bool IsClient => Role == "Client";
    
    public bool IsAdmin => Role == "Admin";
    
    public bool IsTechnician => Role == "Technician";
}

