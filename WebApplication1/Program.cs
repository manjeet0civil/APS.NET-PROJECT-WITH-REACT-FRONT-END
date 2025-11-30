using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<ManjeetDbContext>(options =>
{
	options.UseSqlServer(builder.Configuration.GetConnectionString("dbcs"));
});


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		// Read values safely
		var issuer = builder.Configuration["Jwt:Issuer"];
		var audience = builder.Configuration["Jwt:Audience"];
		var key = builder.Configuration["Jwt:Key"];

		// Validate configuration
		if (string.IsNullOrEmpty(issuer))
			throw new Exception("Jwt:Issuer is missing");

		if (string.IsNullOrEmpty(audience))
			throw new Exception("Jwt:Audience is missing");

		if (string.IsNullOrEmpty(key))
			throw new Exception("Jwt:Key is missing");

		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateIssuerSigningKey = true,

			ValidIssuer = issuer,
			ValidAudience = audience,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
		};
	});

builder.Services.AddAuthorization();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseAuthentication();


app.MapControllers();

app.Run();
