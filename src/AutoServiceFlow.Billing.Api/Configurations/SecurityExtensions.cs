namespace AutoServiceFlow.Billing.Api.Configurations;

public static class SecurityExtensions
{
    public static IServiceCollection AddSecurityServices(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("DefaultPolicy", policy =>
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader());

            options.AddPolicy("ProductionPolicy", policy =>
                policy.WithOrigins(
                        "https://autoserviceflow.com",
                        "https://app.autoserviceflow.com")
                      .AllowAnyMethod()
                      .AllowAnyHeader()
                      .AllowCredentials());
        });

        return services;
    }

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
    {
        app.Use(async (context, next) =>
        {
            context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
            context.Response.Headers.Append("X-Frame-Options", "DENY");
            context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
            context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
            context.Response.Headers.Append("Permissions-Policy", "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()");
            
            await next();
        });

        return app;
    }

    public static IApplicationBuilder UseSecurityMiddlewares(this IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseSecurityHeaders();

        if (!env.IsDevelopment())
        {
            app.UseHttpsRedirection();
            app.UseHsts();
        }

        app.UseCors(env.IsDevelopment() ? "DefaultPolicy" : "ProductionPolicy");

        return app;
    }
}

