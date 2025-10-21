using DioFirstDotnetApi.Application.Interfaces;
using DioFirstDotnetApi.Application.Services;
using DioFirstDotnetApi.Domain.Interfaces;
using DioFirstDotnetApi.Domain.Services;

namespace DioFirstDotnetApi.Api;

public class Startup(IConfiguration configuration)
{
    public IConfiguration Configuration { get; } = configuration;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "DIO First .NET API",
                Version = "v1",
                Description = "A simple .NET API demonstrating DDD approach"
            });
        });

        services.AddScoped<IMessageDomainService, MessageDomainService>();

        services.AddScoped<IMessageApplicationService, MessageApplicationService>();

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
            });
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(config =>
            {
                config.SwaggerEndpoint("/swagger/v1/swagger.json", "DIO First .NET API v1");
                config.RoutePrefix = string.Empty;
            });
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}
