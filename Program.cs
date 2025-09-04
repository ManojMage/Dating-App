//(Startup class - Any services that our .net application are going to use will be register inside this file)
//Wene we execute dotnet run , A main method in this fill will get executed. .net hiddend in backroung for boilerplate code.
using System.Text;
using API.Data;
using API.Interfaces;
using API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opts => opts.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddCors();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    var tokenKey = builder.Configuration["TokenKey"] ?? throw new Exception("No token key found - Program.cs");
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

//service lifetime
// .AddSingleton - when application startup it create the service and keep it running as long as the application alive.
// .AddTransient - Create a new instance of the service for every single (subsequent) request.
// .AddScoped - It going to be scoped to the level of the request (http request).

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi(); //tool used to automatically document the apis

var app = builder.Build();

// Configure the HTTP request pipeline. (Configure the middleware pipeline)

// app.UseHttpsRedirection();

app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200"));
app.UseAuthentication();//Who are u
app.UseAuthorization(); //Are they alled to do what they are trying to do //Note: order is important 1.authentication next authorization
app.MapControllers();



app.Run();
