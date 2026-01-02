namespace MultiTenantDemo
{
    public class TenantSecurityMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantSecurityMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
        {
            // Automatically set the SQL session context for every request
            await dbContext.OpenConnectionAndSetContextAsync();

            // Continue to the Controller
            await _next(context);
        }
    }
}
