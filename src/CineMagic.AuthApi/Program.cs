using CineMagic.AuthApi.Extensions;
using CineMagic.Database.Auth.Extensions;
using CineMagic.Database.Auth.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging(services => services.AddConsole().SetMinimumLevel(LogLevel.Trace));
builder.AddIdentityAuthorizaiton();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.ApplyIdentityMigrations();
app.MapControllers();
app.MapGroup("auth").MapIdentityApi<AuthUser>().WithTags("Auth");
app.Run();
