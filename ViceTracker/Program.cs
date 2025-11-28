using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ViceTracker.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string keyString = builder.Configuration["JwtSecret"] ?? string.Empty;
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));

builder.Services.AddDbContext<AppDb>(opt =>
{
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Pg"));
});

builder.Services.AddAuthentication("Bearer").AddJwtBearer("Bearer", opt => {
    opt.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = false,
        ValidateActor = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key
    };
});
builder.Services.AddAuthorization();
builder.Services.AddControllers();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/login", (UserLogin login) =>
{
    //TODO: Write verification of existing user

    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        claims: new[] { new Claim("sub", login.Username) },
        expires: DateTime.UtcNow.AddHours(8),
        signingCredentials: creds
    );

    var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
    return Results.Ok(new { token = tokenString });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.RoutePrefix = string.Empty;
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "APP v1");
    });
}

app.MapGet("/secure", () => "ok")
    .RequireAuthorization();

app.MapGet("/", () => "API running");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.MapControllers();
app.Run();
