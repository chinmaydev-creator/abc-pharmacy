using ABCPharmacyWebapi.Mappings;
using ABCPharmacyWebapi.Data;
using LiteDB;
using Scalar.AspNetCore;

namespace ABCPharmacyWebapi;

public class Program
{

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddControllers();
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("OpenCorsPolicy", policy =>
            {
                policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
            });
        });
        builder.Services.AddOpenApi();
        builder.Services.AddAutoMapper(typeof(MappingProfile));
        builder.Services.AddScoped<IPharmacyService, PharmacyService>();
        builder.Services.AddSingleton<ILiteDatabase>(sp => new LiteDatabase("PharmacyData.db"));
        builder.Services.AddScoped<IPharmacyRepository, LiteDBPharmacyRepository>();
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(); 
        }
        app.UseCors("OpenCorsPolicy");
        app.UseHttpsRedirection();
        app.MapControllers();
                
        app.Run();
    }
}

