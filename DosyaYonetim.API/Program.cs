using AutoMapper;
using DosyaYonetim.API.Mapping;
using DosyaYonetim.API.Models;
using DosyaYonetim.API.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(MapProfile));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Dosya Yonetim API", Version = "v1" });

    // Swagger ekranýna Authorize butonunu ekliyoruz
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Lütfen token'ý þu formatta giriniz: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    // Ýstek atarken bu token'ý kullanmasýný söylüyoruz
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
            new string[] {}
        }
    });
});
//veritabaný
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("sqlCon")));
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
// identity 
builder.Services.AddIdentity<AppUser, AppRole>(options => {
    options.User.RequireUniqueEmail = true; // Herkesin tek bir e-postasý olsun
    options.Password.RequireNonAlphanumeric = false; // Þifrelerde özel karakter zorunluluðunu kaldýrdým
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["TokenOption:Issuer"],
        ValidAudience = builder.Configuration["TokenOption:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["TokenOption:SecurityKey"]))
    };
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        b => b.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//ALTIN SIRALAMA:
app.UseRouting(); // 1. Önce isteðin nereye gideceðini anla
app.UseCors("AllowAll"); // 2. Dýþarýdan (UI'dan) geliyorsa kapýyý aç
app.UseAuthentication(); // 3. Kimliðini kontrol et (Token var mý?)
app.UseAuthorization(); // 4. Yetkisi var mý kontrol et

app.MapControllers(); // 5. Ve son olarak Controller'a gönder

app.Run();
