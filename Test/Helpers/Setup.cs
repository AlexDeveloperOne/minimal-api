using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MinimalApi.Dominio.Interfaces;
using Test.Mocks;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Helpers;

public class Setup
{
    public const string PORT = "5001";
    public static TestContext testContext = default!;
    public static WebApplicationFactory<Startup> http = default!;
    public static HttpClient client = default!;

    public static void ClassInit(TestContext testContext)
    {
        Setup.testContext = testContext;
        Setup.http = new WebApplicationFactory<Startup>();

        Setup.http = Setup.http.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("https_port", Setup.PORT).UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                services.AddScoped<IAdministradorServico, AdministradorServicoMock>();
            });

        });

        Setup.client = Setup.http.CreateClient();
    }

    public static void ClassCleanup()
    {
        Setup.http.Dispose();
    }
}





                /*

                public static async Task ExecutarComandosSqlAsync(string sql)
                {
                    await new DbContexto().Database.ExecuteSqlRawAsync(sql);
                }

                public static async Task ExecutarEntityCountAsync(int id, string nome)
                {
                    //
                }
                
                
                var conexao = "Server=localhost;Database=minimal_apitest;Uid=root;Pwd=Rsc95kj3$86gvr;";
                services.AddDbContext<DbContexto>(options =>
                {
                    options.UseMySql(conexao, ServerVersion.AutoDetect(conexao));
                });*/