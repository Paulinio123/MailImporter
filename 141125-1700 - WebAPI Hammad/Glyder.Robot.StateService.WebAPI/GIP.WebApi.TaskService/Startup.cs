using System;
using GIP.Core.DataAccess;
using GIP.Core.Repositories;
using GIP.Core.Repositories.Implementation;
using GIP.Core.Services;
using GIP.Core.Services.Implementation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GIP.WebApi.TaskService
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services
                .AddDbContext<DataContext>(options =>
                    options.UseSqlServer(Configuration.GetConnectionString("Default")));

            services.AddControllers();

            services
                .AddScoped(typeof(IRepository<>), typeof(BaseRepository<>))
                .AddTransient<IJobService, JobService>()
                .AddScoped<DbContext>(provider => (DataContext)provider.GetService(typeof(DataContext)));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
