using Microsoft.EntityFrameworkCore;
using MVC_Project02.Profiles;
using MVC_Project02.Repositories.Classes;
using MVC_Project02.Repositories.Interfaces;
using MVC_Project02.Services.Classes;
using MVC_Project02.Services.Interfaces;

namespace MVC_Project02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            #region Services

            builder.Services.AddDbContext<Context.GymDbContext>(options =>
            //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]));

            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<IPlanRepository,PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped(typeof(IGenericRipository<>), typeof(GenericRipository<>));

            builder.Services.AddScoped<IPlanServices, PlanService>();
            builder.Services.AddScoped<IMemberRipository, MemberRepository>();

            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped<ITrainerRipository, TrainerRepository>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();

            builder.Services.AddAutoMapper(config=>
            {
                config.AddProfile(new MappingProfile());
            }
            );

            #endregion

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
