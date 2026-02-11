using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OrganizationalSurveyAPI.Database;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

string? connectionString = builder.Configuration.GetConnectionString("SurveyManagement");

if (connectionString is null)
    return;

builder.Services.AddDbContext<SurveyManagementContext>(option =>
            option.UseSqlServer(connectionString, x => x.MigrationsHistoryTable("__EFMigrationsHistory_api")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
