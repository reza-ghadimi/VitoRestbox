using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace VitoRestbox.Abstractions
{
	public interface IRequestExecutor
	{
		IRequestExecutor AfterSend(Action<HttpResponseMessage> action);
		IRequestExecutor BeforeSend(Action<HttpRequestMessage> action);
		IRequestExecutor OnException(Action<Exception> action);
		IRequestExecutor OnFailure(Action<HttpResponseMessage> action);
		IRequestExecutor WithTimeout(int seconds);
		IRequestExecutor SuppressExceptions(bool suppress = true);

		T? Send<T>();
		void Send();
		Task SendAsync(CancellationToken cancellationToken = default);
		Task<T?> SendAsync<T>(CancellationToken cancellationToken = default);
	}

}
