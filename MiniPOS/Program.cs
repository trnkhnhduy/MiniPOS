using MiniPOS;
using MiniPOS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.StaticFiles;
using MiniPOS.DbContexts;
using MiniPOS.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddDbContext<MiniPOSContexts>(dbContextOptions => dbContextOptions.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
//builder.Services.AddDbContext<MiniPOSContexts>();
builder.Services.AddDbContext<MiniPOSContexts>(dbContextOptions =>
{
    // 1. Cấu hình Database Provider (SQLite)
    dbContextOptions.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));

    //SdbContextOptions.UseLazyLoadingProxies();
});
builder.Services.AddScoped<IMiniPOSRepository, MiniPOSRepository>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.MapControllers();

app.Run();
