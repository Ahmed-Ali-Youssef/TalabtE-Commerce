using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using Talabat.APIs.Errors;
using Talabat.APIs.Helpers;
using Talabat.Core.Repositories.Contract;
using Talabat.Repository;

namespace Talabat.APIs.Extensions
{
    public static class AppServicesExtensions
    {
        public static IServiceCollection AddAppServices(this IServiceCollection services)
        {
            #region swagger Services
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(); 
            #endregion


            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddAutoMapper(typeof(MappingProfiles));

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (context) =>
                {
                    var errors = context.ModelState.Where(e=>e.Value.Errors.Count()>0)
                                                            .SelectMany(e=>e.Value.Errors)
                                                            .Select(e=>e.ErrorMessage)
                                                            .ToArray();

                    var validationErrorResponse = new APIValidationResponse { Errors = errors };

                    return new BadRequestObjectResult(validationErrorResponse);

                };
            });

            return services;
        }
    }
}
