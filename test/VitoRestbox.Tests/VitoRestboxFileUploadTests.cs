using Xunit;
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using VitoRestbox.Tests.Models;
using Microsoft.AspNetCore.Http.Internal;

namespace VitoRestbox.Tests;

public class VitoRestboxFileUploadTests
{
	private readonly HttpClient _client = new HttpClient
	{
		BaseAddress = new Uri("http://localhost:5000") // adjust to match your test server
	};

	[Fact]
	public async Task Should_Upload_Text_File_SuccessfullyAsync()
	{
		FormFile formFile = await GetFileAsync();

		var result = await VitoRestboxRequest
			.New(_client)
			.To("api/upload")
			.PostMultipart(form =>
			{
				form.Add(new StringContent("Reza"), "username");
				form.Add(new StreamContent(formFile.OpenReadStream()), "file", formFile.FileName);
			})
			.SendAsync<UploadResponseModel>();

		Assert.NotNull(result);
		Assert.Equal("File uploaded successfully.", result.Message);
		Assert.Equal("hello.txt", result.FileName);
		Assert.Equal("Reza", result.Username);
	}

	private static async Task<FormFile> GetFileAsync()
	{
		var filePath = "docs/hello.txt";
		var fileStream = File.OpenRead(filePath);
		var fileName = Path.GetFileName(filePath);
		var memoryStream = new MemoryStream();
		await fileStream.CopyToAsync(memoryStream);
		memoryStream.Position = 0;

		FormFile formFile = new
			(baseStream: memoryStream, baseStreamOffset: 0, length: memoryStream.Length, name: "file", fileName: fileName)
		{
			Headers = new Microsoft.AspNetCore.Http.HeaderDictionary(),
			ContentType = "text/plain"
		};
		return formFile;
	}

	[Fact]
	public async Task Should_Upload_Text_File_Successfully()
	{
		var fileBytes = Encoding.UTF8.GetBytes("Hello from Reza!");

		var result = await VitoRestboxRequest
			.New(_client)
			.To("api/upload")
			.PostMultipart(form =>
			{
				form.Add(new StringContent("Reza"), "username");
				form.Add(new ByteArrayContent(fileBytes), "file", "hello.txt");
			})
			.SendAsync<UploadResponseModel>();

		Assert.NotNull(result);
		Assert.Equal("File uploaded successfully.", result.Message);
		Assert.Equal("hello.txt", result.FileName);
		Assert.Equal("Reza", result.Username);
	}

	[Fact]
	public async Task Should_Reject_Empty_File()
	{
		var result = await VitoRestboxRequest
			.New(_client)
			.To("api/upload")
			.PostMultipart(form =>
			{
				form.Add(new StringContent("Reza"), "username");
				form.Add(new ByteArrayContent(Array.Empty<byte>()), "file", "empty.txt");
			})
			.SuppressExceptions()
			.SendAsync<UploadResponseModel>();

		Assert.Null(result); // server returns 400
	}

	[Fact]
	public async Task Should_Reject_Missing_File()
	{
		var result = await VitoRestboxRequest
			.New(_client)
			.To("api/upload")
			.PostMultipart(form =>
			{
				form.Add(new StringContent("Reza"), "username");
				// no file added
			})
			.SuppressExceptions()
			.SendAsync<UploadResponseModel>();

		Assert.Null(result); // server returns 400
	}
}
