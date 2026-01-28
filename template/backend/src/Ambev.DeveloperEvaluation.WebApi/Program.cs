using Ambev.DeveloperEvaluation.Application;
using Ambev.DeveloperEvaluation.Common.HealthChecks;
using Ambev.DeveloperEvaluation.Common.Logging;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.IoC;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.WebApi.Middleware;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using AutoMapper;
using System.Linq;
using AutoMapper.Internal; // Adicione este using para acessar funcionalidades internas, se necessário.

namespace Ambev.DeveloperEvaluation.WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        // Configure console to show all output
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        try
        {
            Console.WriteLine("=== Starting Application ===");
            Log.Information("Starting web application");

            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            
            Console.WriteLine("Adding logging...");
            Ambev.DeveloperEvaluation.Common.Logging.LoggingExtensions.AddDefaultLogging(builder);

            Console.WriteLine("Adding controllers...");
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            
            Console.WriteLine("Adding health checks...");
            Ambev.DeveloperEvaluation.Common.HealthChecks.HealthChecksExtension.AddBasicHealthChecks(builder);
            
            Console.WriteLine("Adding Swagger...");
            builder.Services.AddSwaggerGen();

            Console.WriteLine("Configuring database...");
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            Console.WriteLine($"Connection String: {connectionString}");
            
            builder.Services.AddDbContext<DefaultContext>(options =>
                options.UseNpgsql(
                    connectionString,
                    b => b.MigrationsAssembly("Ambev.DeveloperEvaluation.ORM")
                )
            );

            Console.WriteLine("Adding JWT authentication...");
            builder.Services.AddJwtAuthentication(builder.Configuration);

            Console.WriteLine("Registering dependencies...");
            builder.RegisterDependencies();

            Console.WriteLine("Adding AutoMapper...");
            builder.Services.AddAutoMapper(typeof(Program).Assembly, typeof(ApplicationLayer).Assembly);

            Console.WriteLine("Adding MediatR...");
            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(
                    typeof(ApplicationLayer).Assembly,
                    typeof(Program).Assembly
                );
            });

            Console.WriteLine("Adding validation behavior...");
            builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            Console.WriteLine("Building application...");
            var app = builder.Build();
            
            // DIAGNÓSTICO: Verificar configuração do AutoMapper
            Console.WriteLine("\n=== AutoMapper Configuration Check ===");
            using (var scope = app.Services.CreateScope())
            {
                try
                {
                    var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();

                    Console.WriteLine("AutoMapper Profiles loaded:");
                    var configuration = mapper.ConfigurationProvider;

                    // Listar os perfis registrados usando ProfileMap (não há método GetProfiles público no IConfigurationProvider)
                    var profiles = configuration.GetType()
                        .GetProperty("Profiles", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                        ?.GetValue(configuration) as IEnumerable<object>;

                    if (profiles != null)
                    {
                        foreach (var profile in profiles)
                        {
                            Console.WriteLine($"  - {profile.GetType().FullName}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("  (Não foi possível obter os perfis via reflexão)");
                    }

                    // Listar os mapeamentos que envolvem "UpdateProduct"
                    Console.WriteLine("\nAutoMapper Type Maps:");
                    var allTypeMaps = (configuration as AutoMapper.IConfigurationProvider)?.GetType()
                        .GetProperty("TypeMaps", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                        ?.GetValue(configuration) as IEnumerable<object>;

                    if (allTypeMaps != null)
                    {
                        foreach (var typeMap in allTypeMaps)
                        {
                            var sourceType = typeMap.GetType().GetProperty("SourceType")?.GetValue(typeMap) as Type;
                            var destType = typeMap.GetType().GetProperty("DestinationType")?.GetValue(typeMap) as Type;

                            if ((sourceType?.FullName?.Contains("UpdateProduct") == true) ||
                                (destType?.FullName?.Contains("UpdateProduct") == true))
                            {
                                Console.WriteLine($"  {sourceType?.Name} -> {destType?.Name}");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("  (Não foi possível obter os TypeMaps via reflexão)");
                    }

                    // Tentar validar a configuração
                    Console.WriteLine("\nValidating AutoMapper configuration...");
                    configuration.AssertConfigurationIsValid();
                    Console.WriteLine("✓ AutoMapper configuration is valid!");
                }
                catch (AutoMapperConfigurationException ex)
                {
                    Console.WriteLine($"✗ AutoMapper configuration error:");
                    Console.WriteLine($"  {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"  Inner: {ex.InnerException.Message}");
                    }
                }
            }
            Console.WriteLine("========================================\n");
            
            Console.WriteLine("Configuring middleware...");
            app.UseMiddleware<ValidationExceptionMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            Ambev.DeveloperEvaluation.Common.HealthChecks.HealthChecksExtension.UseBasicHealthChecks(app);
            app.MapControllers();

            Console.WriteLine("=== Application Started Successfully ===");
            Log.Information("Application started successfully");
            
            app.Run();
        }
        catch (AggregateException aggEx)
        {
            Console.WriteLine("=== AGGREGATE EXCEPTION ===");
            Console.WriteLine($"Message: {aggEx.Message}");
            Console.WriteLine($"Total Inner Exceptions: {aggEx.InnerExceptions.Count}");
            
            for (int i = 0; i < aggEx.InnerExceptions.Count; i++)
            {
                var innerEx = aggEx.InnerExceptions[i];
                Console.WriteLine($"\n--- Inner Exception #{i + 1} ---");
                Console.WriteLine($"Type: {innerEx.GetType().FullName}");
                Console.WriteLine($"Message: {innerEx.Message}");
                Console.WriteLine($"StackTrace:\n{innerEx.StackTrace}");
                
                if (innerEx.InnerException != null)
                {
                    Console.WriteLine($"\nNested Inner Exception:");
                    Console.WriteLine($"Type: {innerEx.InnerException.GetType().FullName}");
                    Console.WriteLine($"Message: {innerEx.InnerException.Message}");
                    Console.WriteLine($"StackTrace:\n{innerEx.InnerException.StackTrace}");
                }
                
                Log.Fatal(innerEx, "Inner exception #{Index}: {Message}", i + 1, innerEx.Message);
            }
            
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine("=== FATAL EXCEPTION ===");
            Console.WriteLine($"Type: {ex.GetType().FullName}");
            Console.WriteLine($"Message: {ex.Message}");
            Console.WriteLine($"StackTrace:\n{ex.StackTrace}");
            
            if (ex.InnerException != null)
            {
                Console.WriteLine($"\n=== Inner Exception ===");
                Console.WriteLine($"Type: {ex.InnerException.GetType().FullName}");
                Console.WriteLine($"Message: {ex.InnerException.Message}");
                Console.WriteLine($"StackTrace:\n{ex.InnerException.StackTrace}");
            }
            
            Log.Fatal(ex, "Application terminated unexpectedly: {Message}", ex.Message);
            throw;
        }
        finally
        {
            Console.WriteLine("=== Application Shutdown ===");
            Log.CloseAndFlush();
        }
    }
}
