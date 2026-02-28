using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Models;

// Note: Your namespace is TaskTracker.API based on your screenshot

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// ---> ADD THESE LINES TO REGISTER MYSQL <---
builder.Services.AddDbContext<TaskTrackerDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")));
// ------------------------------------------


// ---> ADD THIS CORS POLICY <---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev",
        builder =>
        {
            builder.WithOrigins("http://localhost:4200")
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});
// ------------------------------


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// If you are using Swagger as discussed, ensure Swagger services are added if you configured them earlier.
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ---> ADD THIS LINE TO USE THE POLICY (Must be before UseAuthorization) <---
app.UseCors("AllowAngularDev");


app.UseAuthorization();

app.MapControllers();

app.Run();