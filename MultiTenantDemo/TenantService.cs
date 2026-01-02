namespace MultiTenantDemo
{
    public class TenantService : ITenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid GetTenantId() => Guid.Parse(_httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"] ?? Guid.Empty.ToString());
    }
}
