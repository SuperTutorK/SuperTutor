using Domain.Entities;
using Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddIdentity().AddIdentityApiEndpoints<User>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseAuthentication();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapIdentityApi<User>();

app.MapGet("/", () => "Hello World!");

app.Run();