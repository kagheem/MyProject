using Microsoft.OpenApi;
using Milestone05_WebAPI.Application;
using Milestone05_WebAPI.Infrastructure;

namespace Milestone05_WebAPI;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();

        // Describe the API in OpenAPI 3.0, which the Swagger page handles correctly.
        builder.Services.AddOpenApi(options =>
        {
            options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;
        });

        // Dependency injection: ASP.NET creates these for us
        // and hands each class the helpers its constructor asks for.
        builder.Services.AddDbContext<AppDbContext>();
        builder.Services.AddScoped<ExpenseRepository>();
        builder.Services.AddScoped<ExpenseService>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(options =>
                options.SwaggerEndpoint("/openapi/v1.json", "Expense Tracker API"));
        }

        app.UseHttpsRedirection();
        app.MapControllers();
        app.Run();
    }
}