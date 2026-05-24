using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopHere_ApplicationLayer.Service_Interfaces;
using ShopHere_DomainLayer.Entities.Identity;
using ShopHere_InfrastructureLayer;
using ShopHere_InfrastructureLayer.Extensions;
using ShopHere_InfrastructureLayer.IdentityErrors;
using ShopHere_InfrastructureLayer.Services.AuthService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ShopHereDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//add services DI
builder.Services.AddScoped<IAuthService, AuthService>();


// Add services to the container.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;

    // User settings
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ShopHereDbContext>()
 .AddErrorDescriber<CustomIdentityErrorDescriber>()
.AddDefaultTokenProviders();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle


//JWT authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
