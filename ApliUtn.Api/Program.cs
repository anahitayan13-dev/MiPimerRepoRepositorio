using Microsoft.EntityFrameworkCore;
using ApliUtn.Api.Data;
namespace ApliUtn.Api

{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // var connectionString = builder.Configuration.GetConnectionString("DataContext") ?? throw new InvalidOperationException("Connection string 'DataContext' not found.");

            // ---------- MariaDB (comentado) ----------
            //    builder.Services.AddDbContext<DataContext>(options =>
            //    options.UseMySql(
            //        builder.Configuration.GetConnectionString("MariaDB"),
            //        ServerVersion.AutoDetect(
            //            builder.Configuration.GetConnectionString("MariaDB")
            //        )
            //    )
            // );

            // ---------- PostgreSQL (activo) ----------
            builder.Services.AddDbContext<DataContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("Posgrest")));

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            // builder.Services.AddControllersWithViews();
            builder.Services.AddEndpointsApiExplorer();   // nueva
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.UseSwagger();       // nueva
            app.UseSwaggerUI();     // nueva

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllers();   // nueva
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            // app.MapControllerRoute(
            //
            //     name: "default",
            //     pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}