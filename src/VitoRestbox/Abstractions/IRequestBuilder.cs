using System;
using System.Net.Http;

namespace VitoRestbox.Abstractions
{
	public interface IRequestBuilder : IHeaderBuilder
	{
		IRequestExecutor Post<T>(T value);
		IRequestExecutor Put<T>(T value);
		IRequestExecutor Patch<T>(T value);
		IRequestExecutor Get(string? query = null);
		IRequestExecutor Delete(string? query = null);
		IRequestExecutor PatchMultipart(Action<MultipartFormDataContent> builder);
		IRequestExecutor PutMultipart(Action<MultipartFormDataContent> builder);
		IRequestExecutor PostMultipart(Action<MultipartFormDataContent> builder);
	}
}
