
using ExternalIpBlocker.Api.BackgroundServices;
using ExternalIpBlocker.Api.Infrastructure;
using ExternalIpBlocker.Api.Repositories.Abstractions;
using ExternalIpBlocker.Api.Repositories.Implementations;
using ExternalIpBlocker.Api.Services.Abstractions;
using ExternalIpBlocker.Api.Services.Implementations;

namespace ExternalIpBlocker.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers();
            builder.Services.AddAuthorization();
            //builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            builder.Services.Configure<ExternalApiSettings>(builder.Configuration.GetSection("IpApiSettings"));

            builder.Services.AddSingleton<ICountryRepository, CountryRepository>();
            builder.Services.AddSingleton<ILogRepository, LogRepository>();

            builder.Services.AddScoped<ICountryService, CountryService>();
            builder.Services.AddScoped<ILoggingService, LoggingService>();

            builder.Services.AddHttpClient<IIpApiService, IpApiService>(client =>
            {
                var baseUrl = builder.Configuration.GetValue<string>("IpApiSettings:BaseUrl");
                client.BaseAddress = new Uri(baseUrl ?? "https://ipapi.co/");
                client.DefaultRequestHeaders.Add("User-Agent", "ExternalIpBlocker-Api");
            });
            builder.Services.AddHostedService<TemporalBlockCleanupService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                    options.RoutePrefix = string.Empty; 
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
