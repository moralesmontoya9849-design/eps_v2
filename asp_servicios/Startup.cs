// Clase de configuración e inicio de la aplicación API
// Configura servicios, controladores, CORS, Swagger y el pipeline de la aplicación
using asp_servicios.Controllers;
using lib_repositorios.Dao;
using lib_repositorios.Implementaciones;
using lib_repositorios.Interfaces;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.OpenApi.Models;

namespace asp_servicios
{
    public class Startup
    {
        // Constructor que recibe la configuración de la aplicación
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        // Propiedad estática para acceder a la configuración
        public static IConfiguration? Configuration { set; get; }

        // Configura los servicios de la aplicación
        // builder: constructor de la aplicación web
        // services: colección de servicios para inyección de dependencias
        public void ConfigureServices(WebApplicationBuilder builder, IServiceCollection services)
        {
            // Permite operaciones síncronas de I/O (necesario para algunos casos)
            services.Configure<KestrelServerOptions>(x => {
                x.AllowSynchronousIO = true;
            });
            services.Configure<IISServerOptions>(x => { x.AllowSynchronousIO = true; });
            
            // Agrega controladores de la API
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "EPS — API (REST + capas + DAO SQL)",
                    Version = "v1",
                    Description = "Documentación del servicio web. Recurso REST completo: CategoriasDaoRestController (GET/POST/PUT/DELETE) con persistencia vía patrón DAO y sentencias SQL con ADO.NET (conexión manual)."
                });
            });

            var cadenaEpsSql = builder.Configuration.GetConnectionString("EpsSql");
            if (string.IsNullOrWhiteSpace(cadenaEpsSql))
                throw new InvalidOperationException("Configure ConnectionStrings:EpsSql en asp_servicios/appsettings.json (por ejemplo LocalDB).");
            services.AddScoped<ICategoriaDao>(_ => new CategoriaSqlDao(cadenaEpsSql));

            // Registro de repositorios e interfaces para inyección de dependencias
            services.AddScoped<IConexion, Conexion>();
            
            // Aplicaciones de cada entidad
            services.AddScoped<IAfiliadosAplicacion, AfiliadosAplicacion>();
            
            // Servicio de tokens
            services.AddScoped<TokenAplicacion, TokenAplicacion>();
            
            // Controlador de tokens
            services.AddScoped<TokenController, TokenController>();
            
            // Configuración de CORS para permitir peticiones desde cualquier origen
            services.AddCors(o => o.AddDefaultPolicy(b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));
        }

        // Configura el pipeline de la aplicación HTTP
        // app: aplicación web construida
        // env: entorno de ejecución (Development, Production, etc.)
        public void Configure(WebApplication app, IWebHostEnvironment env)
        {
            app.UseSwagger();
            app.UseSwaggerUI(o =>
            {
                o.SwaggerEndpoint("/swagger/v1/swagger.json", "EPS API v1");
            });

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors();
            app.UseAuthorization();
            app.MapControllers();
        }
    }
}

