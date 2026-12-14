using GitHubPortfolio.Service.Options;
using GitHubPortfolio.Service.Interfaces;
using GitHubPortfolio.Service.Services;
using GitHubPortfolio.Api.Decorators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<GitHubOptions>(
    builder.Configuration.GetSection("GitHub")
);

builder.Services.AddScoped<IGitHubService, GitHubService>();
builder.Services.Decorate<IGitHubService, CachedGitHubService>();

// Add services to the container.
builder.Services.AddMemoryCache();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
