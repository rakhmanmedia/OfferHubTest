using OfferHubTest.DAL.Context;
using Microsoft.EntityFrameworkCore;
using OfferHubTest.DAL.Infrastructure;
using OfferHubTest.API;
using OfferHubTest.BLL.Mapping;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var config = builder.Configuration;
var connectionString = config.GetConnectionString("OfferHubConnectionString");

services.AddDbContext<OfferDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.
services.AddAutoMapper(_ => { }, typeof(OfferProfile).Assembly);
services.AddControllers();
services.RegisterServices();

// Add cors
services.AddCors(option => option.AddDefaultPolicy(builder => {
    builder.AllowAnyHeader()
           .AllowAnyMethod()
           .AllowAnyOrigin();
}));
//

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    var context = serviceProvider.GetRequiredService<OfferDbContext>();

    context.Database.Migrate();
    await DbInitializer.InitializerAsync(context);
}

    // Configure the HTTP request pipeline.

    app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
