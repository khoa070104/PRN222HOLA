using Microsoft.EntityFrameworkCore;
using Q2.Models;
using Q2.Repositories;

var builder = WebApplication.CreateBuilder(args);


//Use the connection string below to connect to the database.
var connectionStr = builder.Configuration.GetConnectionString("MyCnn");

builder.Services.AddDbContext<PePrnSum25B5WaContext>(options =>
    options.UseSqlServer(connectionStr)
);

builder.Services.AddRazorPages();
builder.Services.AddScoped<IEmplRepository, EmplRepository>();


var app = builder.Build();


app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.MapGet("/", context => {
    context.Response.Redirect("/Employee/List");
    return Task.CompletedTask;
    });

app.Run();
