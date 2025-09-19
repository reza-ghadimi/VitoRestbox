using Xunit;
using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using VitoRestbox.Tests.Handlers;
using VitoRestbox.Tests.Models;

namespace VitoRestbox.Tests;

public class VitoRestboxRequestTests
{
	private readonly JsonSerializerOptions _options = new()
	{
		PropertyNameCaseInsensitive = true
	};

	private HttpClient CreateClient(HttpStatusCode status = HttpStatusCode.OK, object? responseBody = null)
	{
		var handler = new FakeHandler(status, responseBody ?? new UserModel { Id = 1, Name = "Reza" });
		return new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000") };
	}


	[Fact]
	public void Should_Execute_Sync_Post()
	{
		var client = CreateClient();
		var result = VitoRestboxRequest
			.New(client, _options)
			.To("/api/users")
			.Post(new { Name = "Reza" })
			.Send<UserModel>();

		Assert.NotNull(result);
		Assert.Equal("Reza", result.Name);
	}

	[Fact]
	public async Task Should_Execute_Async_Get()
	{
		var client = CreateClient();
		var result = await VitoRestboxRequest
			.New(client, _options)
			.To("/api/users/1")
			.Get()
			.SendAsync<UserModel>();

		Assert.NotNull(result);
		Assert.Equal("Reza", result.Name);
	}

	[Fact]
	public void Should_Inject_Single_Header()
	{
		var client = CreateClient();
		bool headerFound = false;

		var request = VitoRestboxRequest
			.New(client)
			.To("/api/users")
			.WithHeader("X-Test", "123")
			.Post(new { Name = "Reza" })
			.BeforeSend(req =>
			{
				headerFound = req.Headers.Contains("X-Test");
			});

		request.Send();

		Assert.True(headerFound);
	}

	[Fact]
	public void Should_Inject_Multiple_Headers_WithBuilder()
	{
		var client = CreateClient();
		bool oneFound = false, twoFound = false;

		var request = VitoRestboxRequest
			.New(client)
			.To("/api/users")
			.WithHeaders(h => h.Add("X-One", "1").Add("X-Two", "2"))
			.Post(new { Name = "Reza" })
			.BeforeSend(req =>
			{
				oneFound = req.Headers.Contains("X-One");
				twoFound = req.Headers.Contains("X-Two");
			});

		request.Send();

		Assert.True(oneFound);
		Assert.True(twoFound);
	}

	[Fact]
	public void Should_Inject_Bearer_Token()
	{
		var client = CreateClient();
		string? scheme = null, token = null;

		var request = VitoRestboxRequest
			.New(client)
			.To("/api/users")
			.WithBearerToken("abc123")
			.Post(new { Name = "Reza" })
			.BeforeSend(req =>
			{
				scheme = req.Headers.Authorization?.Scheme;
				token = req.Headers.Authorization?.Parameter;
			});

		request.Send();

		Assert.Equal("Bearer", scheme);
		Assert.Equal("abc123", token);
	}

	[Fact]
	public void Should_Trigger_Lifecycle_Hooks()
	{
		var client = CreateClient();
		bool beforeCalled = false, afterCalled = false;

		VitoRestboxRequest
			.New(client)
			.To("/api/users")
			.Post(new { Name = "Reza" })
			.BeforeSend(req => beforeCalled = true)
			.AfterSend(res => afterCalled = true)
			.Send();

		Assert.True(beforeCalled);
		Assert.True(afterCalled);
	}

	[Fact]
	public void Should_Trigger_OnFailure()
	{
		var client = CreateClient(HttpStatusCode.BadRequest);
		bool failureCalled = false;

		Assert.Throws<HttpRequestException>(() =>
			VitoRestboxRequest
				.New(client)
				.To("/api/users")
				.Post(new { Name = "Reza" })
				.OnFailure(res => failureCalled = true)
				.Send());

		Assert.True(failureCalled);
	}

	[Fact]
	public void Should_Trigger_OnException()
	{
		var client = CreateClient();
		bool exceptionCalled = false;

		var request = VitoRestboxRequest
			.New(client)
			.To()
			.Post(new { Name = "Reza" })
			.BeforeSend(current => current.Dispose()) // force exception
			.OnException(ex => exceptionCalled = true);

		Assert.Throws<InvalidOperationException>(() => request.Send());
		Assert.True(exceptionCalled);
	}

	[Fact]
	public void Should_Respect_Timeout()
	{
		var client = CreateClient();
		var request = VitoRestboxRequest
			.New(client)
			.To("/api/users")
			.Get()
			.WithTimeout(1);

		request.Send(); // just ensure it doesn't crash
		Assert.Equal(TimeSpan.FromSeconds(1), client.Timeout);
	}

	[Fact]
	public void Should_Suppress_Exceptions()
	{
		var client = CreateClient(HttpStatusCode.BadRequest);
		var request = VitoRestboxRequest
			.New(client)
			.To("/api/users")
			.Post(new { Name = "Reza" })
			.SuppressExceptions()
			.OnFailure(res => { /* handled */ });

		var ex = Record.Exception(() => request.Send());
		Assert.Null(ex); // no exception thrown
	}

	[Fact]
	public void Should_Throw_When_Relative_Without_BaseAddress()
	{
		var client = new HttpClient(); // No BaseAddress
		var request = VitoRestboxRequest.New(client);

		var ex = Assert.Throws<InvalidOperationException>(() => request.To("/users"));
		Assert.Equal("Relative endpoint provided, but HttpClient.BaseAddress is not set.", ex.Message);
	}

	[Fact]
	public void Should_Throw_When_Absolute_Used_With_BaseAddress()
	{
		var client = new HttpClient { BaseAddress = new Uri("https://api.example.com/") };
		var request = VitoRestboxRequest.New(client);

		var ex = Assert.Throws<InvalidOperationException>(() => request.To("https://other.com/users"));

		Assert.NotNull(ex);
	}

	[Fact]
	public void Should_Throw_When_To_Is_Null_And_No_BaseAddress()
	{
		var client = new HttpClient();
		var request = VitoRestboxRequest.New(client);

		var ex = Assert.Throws<ArgumentException>(() => request.To(null));

		Assert.NotNull(ex);
	}
}
