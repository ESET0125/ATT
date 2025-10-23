// Creates a builder object to configure the app and services (like dependency injection, logging, etc.)
using System;
using FirstWebApplication.Data.Context;
using FirstWebApplication.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<WebAppDBContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

//LINQ

List<User> users = new()
{
    new User { UserId = 1, Name = "Alice", Age = 25, Email = "alice@example.com" },
    new User { UserId = 2, Name = "Bob", Age = 17, Email = "bob@example.com" },
    new User { UserId = 3, Name = "Charlie", Age = 30, Email = "charlie@example.com" },
    new User { UserId = 4, Name = "David", Age = 16, Email = "david@example.com" }
};

//Find users older than 21, ordered by name S
var AdultPeople = from User in users
                  where User.Age > 21
                  orderby User.Name
                  select users;

Console.WriteLine(" order by age");
foreach (var user in AdultPeople)
{

}

var groupByAge = from User in users
                 where User.Age > 21
                 orderby User.Name
                 select users;
Console.WriteLine("Group by Age");
foreach (var group in groupByAge)
{
    Console.WriteLine($"Age: {group}, Count: {group.Count}");
}

// exist / not exist
bool exists = users.Any(u => u.Email == "alice@example.com");
Console.WriteLine(exists ? "Alice exists." : "Alice not found.");

bool notExists = !users.Any(u => u.Email == "john@example.com");
Console.WriteLine(notExists ? "John does NOT exist." : "John exists.");


// like / not like
var likeExample = users.Where(u => u.Email.Contains("@example.com"));

Console.WriteLine("Users with emails LIKE '%@example.com':");
foreach (var user in likeExample)
{
    Console.WriteLine(user.Email);
}

// in / not in
// Get users with UserId IN (1, 3)
var allowedIds = new List<int> { 1, 3 };
var inUsers = users.Where(u => allowedIds.Contains(u.UserId)).ToList();
// Get users with UserId NOT IN (1, 3)
var notInUsers = users.Where(u => !allowedIds.Contains(u.UserId)).ToList();


// Group users by Age and only return groups having more than 1 user
var havingExample = users
    .GroupBy(u => u.Age)
    .Where(g => g.Count() > 1)
    .Select(g => new { Age = g.Key, Users = g.ToList() })
    .ToList();




