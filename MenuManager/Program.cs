using MenuApplication;
using MenuCore.Menu_interfaces;
using MenuRepository;
using MenuRepository.interfaces;
using Microsoft.EntityFrameworkCore;

namespace MenuManager;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", builder =>
            {
                builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });
        builder.Services.AddDbContext<Menu_DbContext>(options =>
        {

            var connectionString = builder.Configuration.GetConnectionString("ConectionDb");

            options.UseNpgsql(connectionString);

        });
        builder.Services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.AddConsole(); // Добавляем консольный провайдер
            loggingBuilder.AddDebug();   // Добавляем провайдер отладки
            loggingBuilder.AddFilter("Microsoft", LogLevel.Warning); // Фильтр
        });
        
        builder.Services.AddScoped<Menu_Applicatoin>();
        builder.Services.AddScoped<RepositoryApplication>();
        
        
        var app = builder.Build();
        

        
        app.UseDefaultFiles();
        app.UseStaticFiles();
        
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Menu API V1");
                options.RoutePrefix = "swagger"; 
            });
        }
        
        app.UseCors("AllowAll");
        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        
        // Configure the HTTP request pipeline.
        // if (!app.Environment.IsDevelopment())
        // {
        //     app.UseExceptionHandler("/Home/Error");
        //     // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        //     app.UseHsts();
        //
        // }
        // app.UseRouting();



        // app.MapStaticAssets();
        // app.MapControllerRoute(
        //         name: "default",
        //         pattern: "{controller=Home}/{action=Index}/{id?}")
        //     .WithStaticAssets();

        app.Run();
    }
}