using withEFCore.Data;
using withEFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using withEFCore.Services;

var builder = WebApplication.CreateBuilder(args);

// register the DbContext with dependency injection
builder.Services.AddDbContext<ContosoPizzaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ContosoPizza")));

builder.Services.AddRazorPages();  
builder.Services.AddScoped<TokenService>();

// JWT authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();



var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ContosoPizzaContext>();
    if (!context.Products.Any())
    {
        context.Products.Add(new Product { Name = "Veggie Special Pizza", Price = 9.99M });
        context.Products.Add(new Product { Name = "Deluxe Meat Pizza", Price = 12.99M });
        context.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();   // must come before authorization
app.UseAuthorization();

app.MapRazorPages();

app.MapGet("/", () => "Hello World!");

app.MapPost("/register", async (ContosoPizzaContext context, User user) =>
{
    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash); //reusing field for plain password input
    context.Users.Add(user);
    await context.SaveChangesAsync();
    return Results.Created($"/users/{user.Id}", new { user.Id, user.Username });
});

app.MapPost("/login", async (ContosoPizzaContext context, TokenService tokenService, User login, ILogger<Program> logger) =>
{
    var user = await context.Users.FirstOrDefaultAsync(u => u.Username == login.Username);
    if (user is null || !BCrypt.Net.BCrypt.Verify(login.PasswordHash, user.PasswordHash))
        return Results.Unauthorized();

    var token = tokenService.GenerateToken(user.Username);
    logger.LogInformation("Generated JWT for {Username}: {Token}", user.Username, token);

    return Results.Ok(new { token });
});

//product endpoints with protected endpoints
app.MapGet("api/products", async (ContosoPizzaContext context) =>
    await context.Products.ToListAsync())
    .RequireAuthorization();   //requires a valid JWT

app.MapPost("api/products", async (ContosoPizzaContext context, Product product) =>
{
    context.Products.Add(product);
    await context.SaveChangesAsync();
    return Results.Created($"/products/{product.Id}", product);
})
.RequireAuthorization(); 

app.Run();