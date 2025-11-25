//using AutoMapper;
//using Far7tnaBackend.Api.Application.Interfaces;
//using Far7tnaBackend.Api.Infrastructure.Services;
//using Far7tnaBackend.Application.Interfaces;
//using Far7tnaBackend.Application.Mapping;
//using Far7tnaBackend.Domain.Entities;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Far7tnaBackend.Infrastructure.Seed;
//using Far7tnaBackend.Infrastructure.Services;
//using FluentValidation;
//using FluentValidation.AspNetCore;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;

//var builder = WebApplication.CreateBuilder(args);

//// Connection string
////var conn = builder.Configuration.GetConnectionString("Default")
////    ?? "Server=localhost;Database=Far7tnaDb;Trusted_Connection=True;TrustServerCertificate=True;";
//builder.Services.AddDbContext<AppDbContext>(opt =>
//    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

//// Add services
////builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(conn));

//builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
//builder.Services.AddScoped<IServiceService, ServiceService>();
//builder.Services.AddScoped<IProductService, ProductService>();
//builder.Services.AddScoped<IVendorService, VendorService>();
//builder.Services.AddScoped<IAuthService, AuthService>();
//builder.Services.AddScoped<IAuditService, AuditService>();

//builder.Services.AddFluentValidationAutoValidation();
//builder.Services.AddValidatorsFromAssemblyContaining<Far7tnaBackend.Application.Validators.ServiceDtoValidator>();

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// JWT ready (optional for now)
//var jwtKey = builder.Configuration["Jwt:Key"] ?? "dev-secret-key-change";
//var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(o =>
//    {
//        o.TokenValidationParameters = new()
//        {
//            ValidateIssuer = false,
//            ValidateAudience = false,
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = key
//        };
//    });

//builder.Services.AddAuthentication("Bearer")
//    .AddJwtBearer("Bearer", o =>
//    {
//        o.RequireHttpsMetadata = false; // لو بتشتغل http على 5000
//        o.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = false,
//            ValidateAudience = false,
//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
//            ClockSkew = TimeSpan.Zero
//        };
//    });
//builder.Services.AddAuthorization();

//builder.Services.AddCors(o => o.AddPolicy("AllowUI", p =>
//    p.WithOrigins("http://localhost:5173", "https://localhost:5173")
//     .AllowAnyHeader()
//     .AllowAnyMethod()
//));

//builder.Services.AddHealthChecks();

//var app = builder.Build();




//// Error middleware
//app.UseMiddleware<Far7tnaBackend.Api.Middleware.ErrorHandlingMiddleware>();

//// Swagger
//app.UseSwagger();
//app.UseSwaggerUI();
//app.UseRouting();
//app.UseHttpsRedirection();
//app.UseAuthentication();
//app.UseAuthorization();


//app.UseCors("AllowUI");

//app.MapHealthChecks("/health");
//app.MapControllers();

//app.Run();

using AutoMapper;
using Far7tnaBackend.Api.Application.Interfaces;
using Far7tnaBackend.Api.Application.Interfaces.Auth;
using Far7tnaBackend.Api.Infrastructure.Services;

using Far7tnaBackend.Api.Services.Auth;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Application.Mapping;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Far7tnaBackend.Infrastructure.Seed;
using Far7tnaBackend.Infrastructure.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

/* =========================
 * Services registration
 * ========================= */

// DbContext
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// App services
builder.Services.AddScoped<IServiceService, ServiceService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IVendorService, VendorService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuditService, AuditService>();

builder.Services.AddScoped<ITokenService, TokenService>();
// Password hasher (لـ AppSeeder)

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Far7tnaBackend.Application.Validators.ServiceDtoValidator>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Far7tna Backend API",
        Version = "v1",
        Description = "Far7tna API for admin, vendor, and customer roles"
    });

    // تفعيل الـJWT في Swagger UI
    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter JWT Bearer token only (no 'Bearer ' prefix needed)",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    };

    c.AddSecurityDefinition("Bearer", securityScheme);

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// JWT (مرّة واحدة فقط)
var jwtKey = builder.Configuration["Jwt:Key"] ?? "dev-secret-key-change";
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false; // للتطوير المحلي http
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ClockSkew = TimeSpan.Zero,
            //// المهم: خلّي ASP.NET يعرف من وين يقرأ الدور
            //RoleClaimType = ClaimTypes.Role,    // أو "role" إذا أنت بتصدرها بهذا الاسم
            //NameClaimType = ClaimTypes.NameIdentifier

        };
    });

builder.Services.AddAuthorization();

// CORS للواجهة
builder.Services.AddCors(o => o.AddPolicy("AllowUI", p =>
    p.WithOrigins("http://localhost:5173", "https://localhost:5173")
     .AllowAnyHeader()
     .AllowAnyMethod()
));

builder.Services.AddHealthChecks();

/* =========================
 * Build app
 * ========================= */

var app = builder.Build();

/* =========================
 * Seed (مرة عند التشغيل)
 * ========================= */
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
    await AppSeeder.SeedAsync(db, hasher); // يضيف Admin + Categories + AuditLog أولي
}

/* =========================
 * Middleware pipeline (الترتيب مهم)
 * ========================= */

app.UseSwagger();
app.UseSwaggerUI();


app.UseRouting();

app.UseCors("AllowUI");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Error middleware (حطه بعد البايبس الأساسية)
app.UseMiddleware<Far7tnaBackend.Api.Middleware.ErrorHandlingMiddleware>();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();

