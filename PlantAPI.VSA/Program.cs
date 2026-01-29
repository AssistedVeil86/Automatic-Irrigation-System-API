using FluentValidation;
using PlantAPI.VSA.Features.Authentication;
using PlantAPI.VSA.Features.Lectures;
using PlantAPI.VSA.Features.Plant;
using PlantAPI.VSA.Features.User;
using PlantAPI.VSA.Infrastructure.Auth;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Infrastructure.Extensions;
using PlantAPI.VSA.Infrastructure.SignalR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpContextAccessor();

//ServiceExtensions
builder.Services.RegisterDbContext(builder.Configuration);
builder.Services.ConfigureJwtAuthentication(builder.Configuration);

builder.Services.RegisterServices();
builder.Services.RegisterAuthHandlers();
builder.Services.RegisterUserHandlers();
builder.Services.RegisterPlantHandlers();
builder.Services.RegisterLectureHandlers();

//Add Validators to DI Container
builder.Services.RegisterValidators();

//Register SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

//MapEndpoints
app.MapAuthEndpoints();
app.MapPlantEndpoints();
app.MapLectureEndpoints();
app.MapUserEndpoints();
app.MapHub<PlantLectureHub>("/lectureHub");

app.Run();