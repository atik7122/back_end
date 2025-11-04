using Microsoft.EntityFrameworkCore;
using TravelPlanner.Data;
using TravelPlanner.Data.Interfaces;
using TravelPlanner.Data.Repositories;
using TravelPlanner.Business.Interfaces;
using TravelPlanner.Business.Services;
using AutoMapper;
using TravelPlanner.Api.Mapping;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;





var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<TravelPlannerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IDestinationRepository, DestinationRepository>();
builder.Services.AddScoped<IDestinationService, DestinationService>();

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddControllers();

var key = builder.Configuration["Jwt:Key"];
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!))
    };
});
builder.Services.AddAuthorization();
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

app.UseHttpsRedirection(); // optional

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
