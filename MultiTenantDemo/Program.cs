using Microsoft.EntityFrameworkCore;
using MultiTenantDemo;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddMultiTenantSwagger();

// 2. Register HttpContextAccessor (Required for TenantService)
builder.Services.AddHttpContextAccessor();

// 3. Register our Tenant Service
builder.Services.AddScoped<ITenantService, TenantService>();

// 4. Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.UseMiddleware<TenantSecurityMiddleware>();

app.Run();

