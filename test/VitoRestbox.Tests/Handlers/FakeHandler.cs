using System.Net;
using System.Net.Http;
using System.Threading;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace VitoRestbox.Tests.Handlers;


internal class FakeHandler : HttpMessageHandler
{
	private readonly object _body;
	private readonly HttpStatusCode _status;

	public FakeHandler(HttpStatusCode status, object body)
	{
		_status = status;
		_body = body;
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var response = new HttpResponseMessage(_status)
		{
			Content = JsonContent.Create(_body)
		};

		return Task.FromResult(response);
	}

	protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return CreateResponse();
	}

	private HttpResponseMessage CreateResponse()
	{
		return new HttpResponseMessage(_status)
		{
			Content = JsonContent.Create(_body)
		};
	}
}
