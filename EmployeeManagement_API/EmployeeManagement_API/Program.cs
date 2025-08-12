using Microsoft.EntityFrameworkCore;
using EmployeeManagement_API.Data;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});

//builder.Services.AddSession(options =>
//{
//    options.Cookie.Name = ".EmployeeManagement.Session";
//    options.IdleTimeout = TimeSpan.FromMinutes(30); // Set session timeout
//    options.Cookie.IsEssential = true;
//});


var connectionString = builder.Configuration.GetConnectionString("MySqlCon");
//builder.Services.AddDbContext<EmployeeMgtContext>(options =>
//{
//    options.UseMySQL(builder.Configuration.GetConnectionString("MySqlCon"));
//});

builder.Services.AddDbContext<EmployeeMgtContext>(options =>
{
    options.UseMySQL(connectionString); // Pass the connection string
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
