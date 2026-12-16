using DotNetEnv;

using PersonalFinTracker.Business;

Env.NoClobber().TraversePath().Load();

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("Default")
	?? throw new InvalidOperationException(
		"Connection string 'Default' not found. Copy .env.example to .env at the repository root.");

builder.Services.AddBusiness(connectionString);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
