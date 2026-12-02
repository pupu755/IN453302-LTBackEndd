using EduHub.MiniApi.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EduHub.MiniApi.Tests.Support;

/// <summary>
/// Chạy API thật trong bộ nhớ cho kiểm thử tích hợp (không cần PostgreSQL và Redis thật).
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public FakeEduHubRepository Repository { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            // Thay PostgreSQL repository bằng dữ liệu giả trong bộ nhớ
            services.RemoveAll<IEduHubRepository>();
            services.AddSingleton<IEduHubRepository>(Repository);

            // Thay Redis bằng cache phân tán trong bộ nhớ
            services.RemoveAll<IDistributedCache>();
            services.AddDistributedMemoryCache();
        });
    }
}
