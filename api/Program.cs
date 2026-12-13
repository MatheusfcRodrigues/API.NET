using System.Text.Json.Serialization;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Api.Data;
using Api.Errors;
using Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=chamados.db"));
builder.Services.AddScoped<IChamadoService, ChamadoService>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<RegraNegocioHandler>();
builder.Services.AddEndpointsApiExplorer();
var auth = builder.Configuration.GetValue<bool>("Auth:Habilitado");
var chave = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
builder.Services.AddSingleton(chave);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
    o.TokenValidationParameters = new() { IssuerSigningKey = chave, ValidateIssuer = false, ValidateAudience = false });
builder.Services.AddAuthorization();
builder.Services.AddSwaggerGen(o =>
{
    if (!auth) return;
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer" });
    o.AddSecurityRequirement(doc => new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference("Bearer", doc)] = [] });
});
builder.Services.AddHealthChecks();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Usa migrations quando existirem
    if (db.Database.GetMigrations().Any()) await db.Database.MigrateAsync();
    else await db.Database.EnsureCreatedAsync();
    await Seed.ExecutarAsync(db);
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseSwagger();
app.UseSwaggerUI();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
var rotas = app.MapControllers();
if (auth) rotas.RequireAuthorization();
app.MapHealthChecks("/health");
app.MapFallbackToFile("/chamados", "index.html");
app.Run();
