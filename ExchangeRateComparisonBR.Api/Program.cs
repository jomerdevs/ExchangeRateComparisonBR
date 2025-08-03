
using ExchangeRateComparisonBR.Api.Middlewares;
using ExchangeRateComparisonBR.Api.Shared.Env;
using ExchangeRateComparisonBR.Api.Shared.Utils;
using ExchangeRateComparisonBR.Application.DTOs;
using ExchangeRateComparisonBR.Application.Services.Contracts;
using ExchangeRateComparisonBR.Application.Services.Implementations;
using ExchangeRateComparisonBR.Domain.Interfaces;
using ExchangeRateComparisonBR.Infrastructure.Providers;
using FluentValidation;
using System.Reflection;

namespace ExchangeRateComparisonBR.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Agregar servicios
            builder.Services.AddLogging();

            builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            // Registrar los providers
            builder.Services.AddScoped<IExchangeRateProvider, Api1ExchangeRateProvider>();
            builder.Services.AddScoped<IExchangeRateProvider, Api2ExchangeRateProvider>();
            builder.Services.AddScoped<IExchangeRateProvider, Api3ExchangeRateProvider>();
            builder.Services.AddScoped<IExchangeComparisonService, ExchangeComparisonService>();

            // Leyendo la URL sampleada de los proveedores de tasas desde las variables de entorno
            var apiURL = ReadConfigValue.GetConfigValue(builder.Configuration, keyConfig: EnvironmentVariables.SAMPLE_API_SERVER);

            // Registrar los clientes HTTP de los proveedores de tasas
            builder.Services.AddHttpClient("api_service", client =>
            {
                client.BaseAddress = new Uri(apiURL);

                // Agregando los headers de la request que pueden ser por default
                client.DefaultRequestHeaders.Add("Accept", "*/*");

            });

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            //Middleware que se encarga de manejar las excepciones generadas.
            app.UseMiddleware<GlobalExceptionHandler>();

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
