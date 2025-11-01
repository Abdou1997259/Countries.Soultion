using Countries.API.Middleware;
using Countries.Core.Dtos;
using Countries.Infrastructure;
using Countries.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{

    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Values
     .SelectMany(v => v.Errors)
     .Select(e => e.ErrorMessage)
     .ToList();
        var result = Result<string>.FailWithErrors("Validation Failed", errors);
        return new OkObjectResult(result);
    };
});
builder.Services.AddServices(builder.Configuration);
builder.Services.AddInfrastructure();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});
app.UseSwagger();
app.UseSwaggerUI();
app.UseGlobalExceptionMiddleware();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.Run();
