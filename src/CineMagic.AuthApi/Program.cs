using CineMagic.AuthApi.Extensions;
using CineMagic.Database.Identity.Extensions;
using CineMagic.Database.Identity.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddIdentityAuthorizaiton(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.ApplyIdentityMigrations();
app.MapControllers();
app.MapGroup("auth").MapIdentityApi<User>().WithTags("Auth");
app.Run();
