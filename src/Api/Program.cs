
using Api;
using Api.Extensions;
using Application.Abstractions;
using Infrastructure;
using Infrastructure.Database;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddPresentation(builder.Configuration)
    .AddInfrastructure(builder.Configuration);

builder.Services.AddDbContext<IAppDbContext, AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("localdb")));
//// The following line is potentially useful if extracting this logic to a DI.cs file in /Infrastructure
// builder.Services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapEndpoints();
app.MapGroup("/account").MapIdentityApi<AppUser>();
app.MapScalarApiReference();

app.Run();