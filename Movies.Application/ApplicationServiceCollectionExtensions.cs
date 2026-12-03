using Microsoft.Extensions.DependencyInjection;
using Movies.Application.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movies.Application
{
    public static class ApplicationServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddSingleton<IMovieRepository, MovieRepository>();
            return services;
        }
    }
}
