using HtmlToPdf.Api.Common;
using HtmlToPdf.Api.Configuration;
using HtmlToPdf.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using System.Text;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting {Application}", "HtmlToPdf.Api");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.SigningKey) &&
            Encoding.UTF8.GetByteCount(options.SigningKey) >= 32,
        $"{JwtOptions.SectionName}:SigningKey must contain at least 32 UTF-8 bytes.")
    .ValidateOnStart();

builder.AddServiceDefaults();

builder.AddSerilogDefaults("HtmlToPdf.Api");

builder.Services.AddOpenApi(options =>
    options.AddDocumentTransformer<BearerSchemeDocumentTransformer>());
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((options, jwtOptionsAccessor) =>
    {
        var jwtOptions = jwtOptionsAccessor.Value;
        options.IncludeErrorDetails = false;
        options.SaveToken = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
        };
    });

builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.AddInfrastructure(builder.Configuration);
builder.Services.AddEndpoints();

var app = builder.Build();

app.UseExceptionHandler();
app.UseSerilogRequestLogging(options =>
{
    options.GetLevel = (httpContext, _, exception) => exception is not null
        ? LogEventLevel.Error
        : httpContext.Response.StatusCode >= 500
            ? LogEventLevel.Error
            : LogEventLevel.Information;
});

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    var jwtOptions = app.Services.GetRequiredService<IOptions<JwtOptions>>().Value;
    var developmentToken = CreateDevelopmentToken(jwtOptions);

    app.MapOpenApi()
        .AllowAnonymous();

    app.MapScalarApiReference(options => options
        .WithTitle("HtmlToPdf.API")
        .AddPreferredSecuritySchemes([JwtBearerDefaults.AuthenticationScheme])
        .AddHttpAuthentication(JwtBearerDefaults.AuthenticationScheme, authentication =>
        {
            authentication.Token = developmentToken;
        })
        .WithProxy(null!))
        .AllowAnonymous();
}

app.MapDefaultEndpoints();
app.MapEndpoints();

await app.RunAsync();

static string CreateDevelopmentToken(JwtOptions jwtOptions)
{
    var signingCredentials = new SigningCredentials(
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
        SecurityAlgorithms.HmacSha256);
    var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = jwtOptions.Issuer,
        Audience = jwtOptions.Audience,
        NotBefore = DateTime.UtcNow,
        Expires = DateTime.UtcNow.AddHours(8),
        SigningCredentials = signingCredentials
    });

    return token;
}
