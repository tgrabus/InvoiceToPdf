using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using System.Text;
using HtmlToPdf.ServiceDefaults;
using HtmlToPdf.Tasks;
using HtmlToPdf.Tasks.Infrastructure.Auth;
using HtmlToPdf.Tasks.Infrastructure.OpenApi;
using HtmlToPdf.Tasks.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddSerilogDefaults("HtmlToPdf.Tasks");

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSchemeDocumentTransformer>();
    options.AddOperationTransformer<GlobalErrorResponsesOperationTransformer>();
});

builder.Services.AddGlobalErrorHandling();

builder.AddInfrastructure();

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

app.UseAuthentication();
app.UseAuthorization();
app.UseRequestTimeouts();
app.UseOutputCache();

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
app.MapTasksEndpoints();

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
