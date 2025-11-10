using LinkValidatorApi.Interfaces;
using LinkValidatorApi.Models;
using LinkValidatorApi.Repository;
using LinkValidatorApi.Services;

var builder = WebApplication.CreateBuilder(args);

// MongoDB configuration
builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("MongoSettings"));

// DI Registrations
builder.Services.AddSingleton<ILinkRepository, LinkRepository>();
builder.Services.AddSingleton<LinkValidator>();
builder.Services.AddTransient<LinkService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
