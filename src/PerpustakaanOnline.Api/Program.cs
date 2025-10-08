using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PerpustakaanOnline.Api.Data;
using PerpustakaanOnline.Api.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers
builder.Services.AddControllers();

// Database Context (SQLite default)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity PasswordHasher
builder.Services.AddScoped<
    Microsoft.AspNetCore.Identity.IPasswordHasher<PerpustakaanOnline.Api.Models.User>,
    Microsoft.AspNetCore.Identity.PasswordHasher<PerpustakaanOnline.Api.Models.User>
>();

// Token Service
builder.Services.AddScoped<TokenService>();

// JWT Configuration
var jwtKey = builder.Configuration["Jwt:Key"] ?? "ChangeThisSampleKeyToEnvVar12345";
var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// Swagger Configuration (✅ JWT Authorize button)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PerpustakaanOnline.Api",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Masukkan token JWT Anda dengan format: Bearer {token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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

var app = builder.Build();

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Middleware pipeline
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ✅ Database seeding
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    ctx.Database.EnsureCreated();

    if (!ctx.Users.Any())
    {
        var ph = scope.ServiceProvider.GetRequiredService<
            Microsoft.AspNetCore.Identity.IPasswordHasher<PerpustakaanOnline.Api.Models.User>
        >();

        var admin = new PerpustakaanOnline.Api.Models.User
        {
            Email = "admin@perpus.local",
            IsAdmin = true
        };
        admin.PasswordHash = ph.HashPassword(admin, "Admin1234");

        ctx.Users.Add(admin);
        ctx.Books.Add(new PerpustakaanOnline.Api.Models.Book
        {
            Title = "Clean Code",
            Author = "Robert C. Martin",
            CopiesAvailable = 2
        });
        ctx.Books.Add(new PerpustakaanOnline.Api.Models.Book
        {
            Title = "The Pragmatic Programmer",
            Author = "Andrew Hunt",
            CopiesAvailable = 1
        });

        ctx.SaveChanges();
    }
}

app.Run();
