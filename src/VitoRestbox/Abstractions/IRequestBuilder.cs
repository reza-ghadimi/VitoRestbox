namespace VitoRestbox.Abstractions;

public interface IRequestBuilder : IHeaderBuilder
{
	IRequestExecutor Post<T>(T value);
	IRequestExecutor Put<T>(T value);
	IRequestExecutor Patch<T>(T value);
	IRequestExecutor Get(string? query = null);
	IRequestExecutor Delete(string? query = null);
}
