using System;

namespace VitoRestbox.Abstractions
{
	public interface IHeaderBuilder
	{
		IRequestBuilder WithBearerToken(string token);
		IRequestBuilder WithHeader(string key, string value);
		IRequestBuilder WithAuthentication(string scheme, string token);

		IRequestBuilder WithHeaders(params Action<HeaderBuilder>[] headerActions);
	}
}
