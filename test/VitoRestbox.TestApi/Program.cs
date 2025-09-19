using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;

internal class Program
{
	private static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		// Optional: Customize JSON options
		builder.Services.Configure<JsonOptions>(options =>
		{
			options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
			options.SerializerOptions.PropertyNameCaseInsensitive = true;
		});

		var app = builder.Build();

		app.UseHttpsRedirection();

		// In-memory store
		var users = new List<UserDto>
		{
			new UserDto { Id = 1, Name = "Reza" },
			new UserDto { Id = 2, Name = "Dariush" },
		};

		// GET all users
		app.MapGet("/api/users", (string? name) =>
		{
			var result = string.IsNullOrWhiteSpace(name)
				? users
				: users.Where(u => u.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

			return Results.Ok(result);
		});

		// GET by ID
		app.MapGet("/api/users/{id:int}", (int id) =>
		{
			var user = users.FirstOrDefault(u => u.Id == id);
			return user is null ? Results.NotFound() : Results.Ok(user);
		});

		// POST
		app.MapPost("/api/users", (UserDto dto) =>
		{
			dto.Id = users.Max(u => u.Id) + 1;
			users.Add(dto);
			return Results.Created($"/api/users/{dto.Id}", dto);
		});

		// PUT
		app.MapPut("/api/users/{id:int}", (int id, UserDto dto) =>
		{
			var user = users.FirstOrDefault(u => u.Id == id);

			if (user is null)
			{
				return Results.NotFound();
			}

			user.Name = dto.Name;

			return Results.Ok(user);
		});

		// DELETE
		app.MapDelete("/api/users/{id:int}", (int id) =>
		{
			var user = users.FirstOrDefault(u => u.Id == id);
			if (user is null) return Results.NotFound();

			users.Remove(user);
			return Results.NoContent();
		});

		app.Run();
	}
}

public class UserDto
{
	public int Id { get; set; }

	public string Name { get; set; }
}
