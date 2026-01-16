using Control.Application.Commands.CreateCargaArchivo;
using Control.Application.Interfaces;
using Control.Infrastructure.Messaging;
using Control.Infrastructure.Persistence;
using Control.Infrastructure.Storage;
using ControlService.API.Extensions;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ControlDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
});

//mediatR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateCargaArchivoCommand).Assembly);
});
builder.Services.AddValidatorsFromAssembly(
    typeof(CreateCargaArchivoValidator).Assembly);
// fs
builder.Services.Configure<SeaweedFsSettings>(
    builder.Configuration.GetSection("SeaweedFs"));


// colas
builder.Services.Configure<RabbitMqSettings>(
        builder.Configuration.GetSection("RabbitMQ")
    );

builder.Services.AddSingleton<IConnection>(sp => 
    {
        var settings = sp.GetRequiredService<IOptions<RabbitMqSettings>>().Value;
        return RabbitMqConnectionFactory.Create(settings).GetAwaiter().GetResult();
    });

builder.Services.AddSingleton<IMessagePublisher,RabbitMqPublisher>();

//DI
DIExtensions.Addconfigurations(builder.Services);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Auth:Authority"];
        options.Audience = builder.Configuration["Auth:Audience"];
        options.RequireHttpsMetadata = false; 

        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


//app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
