using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Unimar.Tcc.ApplicationService.AppService;
using Unimar.Tcc.ApplicationService.Interfaces.Services;
using Unimar.Tcc.ApplicationService.Interfaces.UoW;
using Unimar.Tcc.Domain.Interfaces.Repositories;
using Unimar.Tcc.Infra.Data.Context;
using Unimar.Tcc.Infra.Data.Firebase;
using Unimar.Tcc.Infra.Data.Repositories;
using Unimar.Tcc.Infra.Data.UoW;

namespace Unimar.Tcc.Infra.CrossCutting.IoC
{
    public static class RegisterIoC
    {
        public static IServiceCollection AddIoC(this IServiceCollection services, IConfiguration configuration)
        {
            #region Repositories

            services.AddScoped<IRepositoryProfessor, RepositoryProfessor>();

            #endregion

            #region Application Services

            services.AddScoped<IAppServiceProfessor, AppServiceProfessor>();

            #endregion

            #region Unit of Work

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            #endregion

            #region Context

            services.AddDbContext<TccContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("UnimarTccConnection"));
            });

            #endregion

            #region Firebase

            //var firebaseOptions = new FirebaseOptions
            //{
            //    ApiKey = configuration["Firebase:ApiKey"] ?? string.Empty,
            //    ProjectId = configuration["Firebase:ProjectId"] ?? string.Empty,
            //    ServiceAccountPath = configuration["Firebase:ServiceAccountPath"] ?? string.Empty
            //};

            var firebaseOptions = new FirebaseOptions
            {
                ProjectId = "tcc-pos-f19c8",
                ServiceAccountPath = "C:\\Users\\ander\\Documents\\pos_graduacao_unimar\\net\\tcc\\unimar-tcc-dotnet\\src\\Unimar.Tcc.Api\\tcc-pos-f19c8-ccd46e83063e.json"
            };


            services.AddSingleton(provider =>
            {
                var googleCredential =
                    CredentialFactory
                        .FromFile<ServiceAccountCredential>(firebaseOptions.ServiceAccountPath)
                        .ToGoogleCredential();

                var db = new FirestoreDbBuilder
                {
                    ProjectId = firebaseOptions.ProjectId,
                    Credential = googleCredential
                }.Build();

                return db;
            });

            #endregion

            return services;
        }
    }
}
