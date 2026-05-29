using ApiSeriesAWSProxy.Data;
using ApiSeriesAWSProxy.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace ApiSeriesAWSProxy;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();

        string connectionString = this.Configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<SeriesDbContext>(options => options.UseMySQL(connectionString));
        services.AddTransient<RepositorySeries>();

        // Este tipo de APIs usan Proxys, por lo que es necesario configurar CORS para permitir el acceso desde cualquier origen
        services.AddCors(options =>
        {
            options.AddPolicy("Allow", x => x.AllowAnyOrigin());
        });
        services.AddOpenApi();
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseCors(x => x.AllowAnyOrigin());

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapOpenApi();
            endpoints.MapScalarApiReference();
            endpoints.MapControllers();
            endpoints.MapGet("/", context =>
            {
                context.Response.Redirect("/scalar");
                return Task.CompletedTask;
            });
        });
    }
}