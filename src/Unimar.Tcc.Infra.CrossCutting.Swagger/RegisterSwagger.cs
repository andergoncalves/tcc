using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Unimar.Tcc.Infra.CrossCutting.Swagger;

public static class RegisterSwagger
{
    public static void AddSwagger(this IServiceCollection services)
    {

        services.AddSwaggerGen(config =>
        {
            config.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Unimar - TCC",
                Version = "File Version: v1.0.0"
            });
        });
    }
}