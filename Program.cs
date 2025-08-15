//(Startup class - Any services that our .net application are going to use will be register inside this file)
//Wene we execute dotnet run , A main method in this fill will get executed. .net hiddend in backroung for boilerplate code.
using API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opts => opts.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi(); //tool used to automatically document the apis

var app = builder.Build();

// Configure the HTTP request pipeline. (Configure the middleware pipeline)
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

// app.UseHttpsRedirection();

// app.UseAuthorization();

app.MapControllers();

app.Run();
