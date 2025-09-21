using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using VitoRestbox.Abstractions;
using System.Collections.Generic;

namespace VitoRestbox
{
	public class VitoRestboxRequest : IRequestTargetSelector, IRequestBuilder, IRequestExecutor
	{
		#region Constructor(s)
		private VitoRestboxRequest
			(HttpClient httpClient, JsonSerializerOptions serializerOptions) : base()
		{
			_httpClient = httpClient;
			_serializerOptions = serializerOptions;
		}
		#endregion /Constructor(s)

		#region NewRequest()
		public static IRequestTargetSelector New
			(HttpClient httpClient, JsonSerializerOptions? serializerOptions = null)
		{
			serializerOptions ??= new JsonSerializerOptions
			{
				MaxDepth = 0,
				IncludeFields = true,
				IgnoreReadOnlyFields = false,
				IgnoreReadOnlyProperties = false,
				PropertyNameCaseInsensitive = true
			};

			return new VitoRestboxRequest
				(httpClient: httpClient, serializerOptions: serializerOptions);
		}
		#endregion /NewRequest()

		#region Field(s)
		private object? _body;
		private string? _query;
		private string? _targetAddress;
		private HttpMethod? _method;
		private AuthenticationHeaderValue? _authHeader;
		private readonly HttpClient _httpClient;
		private readonly JsonSerializerOptions _serializerOptions;
		private readonly Dictionary<string, string> _headers = new(StringComparer.OrdinalIgnoreCase);
		#endregion /Field(s)

		#region To()
		public IRequestBuilder To(string? value = null)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				if (_httpClient.BaseAddress is null)
				{
					throw new ArgumentException("Endpoint cannot be null or empty when HttpClient.BaseAddress is not set.");
				}

				_targetAddress = string.Empty;

				return this;
			}

			var trimmed = value.Trim();

			// اگر آدرس کامل باشه ولی base address هم تنظیم شده باشه، خطا می‌دیم
			if (Uri.IsWellFormedUriString(trimmed, UriKind.Absolute))
			{
				if (_httpClient.BaseAddress is not null)
				{
					throw new InvalidOperationException("Cannot use absolute endpoint when HttpClient.BaseAddress is already set.");
				}

				_targetAddress = trimmed;
			}
			else if (_httpClient.BaseAddress is not null)
			{
				_targetAddress = trimmed;
			}
			else
			{
				throw new InvalidOperationException("Relative endpoint provided, but HttpClient.BaseAddress is not set.");
			}

			return this;
		}
		#endregion /To()

		private MultipartFormDataContent? _content;

		public IRequestExecutor PostMultipart(Action<MultipartFormDataContent> builder)
		{
			_content = null;

			var content = new MultipartFormDataContent();
			builder(content);

			_method = HttpMethod.Post;
			_content = content;

			return this;
		}

		public IRequestExecutor PutMultipart(Action<MultipartFormDataContent> builder)
		{
			_content = null;

			var content = new MultipartFormDataContent();

			builder(content);

			_method = HttpMethod.Put;
			_content = content;

			return this;
		}

		public IRequestExecutor PatchMultipart(Action<MultipartFormDataContent> builder)
		{
			_content = null;

			var content = new MultipartFormDataContent();
			builder(content);

			_method = HttpMethod.Patch;
			_content = content;

			return this;
		}

		public IRequestExecutor Post<T>(T value)
		{
			_method = HttpMethod.Post;
			_body = value;
			return this;
		}

		public IRequestExecutor Put<T>(T value)
		{
			_method = HttpMethod.Put;
			_body = value;
			return this;
		}

		public IRequestExecutor Patch<T>(T value)
		{
			_method = HttpMethod.Patch;
			_body = value;
			return this;
		}

		public IRequestExecutor Get(string? query = null)
		{
			_method = HttpMethod.Get;
			_query = query;
			return this;
		}

		public IRequestExecutor Delete(string? query = null)
		{
			_method = HttpMethod.Delete;
			_query = query;
			return this;
		}

		public IRequestBuilder WithHeader(string key, string value)
		{
			_headers[key] = value;

			return this;
		}

		public IRequestBuilder WithHeaders(params Action<HeaderBuilder>[] headerActions)
		{
			var builder = new HeaderBuilder();

			foreach (var action in headerActions)
			{
				action.Invoke(builder);
			}

			foreach (var (key, value) in builder.Build())
			{
				_headers[key] = value;
			}

			return this;
		}

		public IRequestBuilder WithBearerToken(string token)
		{
			if (string.IsNullOrWhiteSpace(token))
			{
				throw new ArgumentNullException(nameof(token));
			}

			_authHeader = new AuthenticationHeaderValue("Bearer", token);

			return this;
		}

		public IRequestBuilder WithAuthentication(string scheme, string token)
		{
			if (string.IsNullOrWhiteSpace(scheme))
			{
				throw new ArgumentNullException(nameof(scheme));
			}

			if (string.IsNullOrWhiteSpace(token))
			{
				throw new ArgumentNullException(nameof(token));
			}

			_authHeader = new AuthenticationHeaderValue(scheme, token);

			return this;
		}

		#region Send()
		public T? Send<T>()
		{
			try
			{
				using HttpRequestMessage request = CreateRequest();

				_beforeSend?.Invoke(request);

				var response = _httpClient.Send(request);

				_afterSend?.Invoke(response);

				if (response.IsSuccessStatusCode is false)
				{
					_onFailure?.Invoke(response);
				}

				response.EnsureSuccessStatusCode();

				var result = response.Content.ReadFromJsonAsync<T>().GetAwaiter().GetResult();

				return result;
			}
			catch (Exception ex)
			{
				_onException?.Invoke(ex);

				if (_suppressExceptions is false)
				{
					throw;
				}

				return default;
			}
		}

		public void Send()
		{
			try
			{
				using HttpRequestMessage request = CreateRequest();

				_beforeSend?.Invoke(request);

				var response = _httpClient.Send(request);

				_afterSend?.Invoke(response);

				if (response.IsSuccessStatusCode is false)
				{
					_onFailure?.Invoke(response);
				}

				response.EnsureSuccessStatusCode();
			}
			catch (Exception ex)
			{
				_onException?.Invoke(ex);

				if (_suppressExceptions is false)
				{
					throw;
				}
			}
		}
		#endregion /Send()

		#region SendAsync()
		public async Task SendAsync(CancellationToken cancellationToken = default)
		{
			try
			{
				using HttpRequestMessage request = CreateRequest();

				_beforeSend?.Invoke(request);

				var response = await _httpClient.SendAsync(request, cancellationToken);

				_afterSend?.Invoke(response);

				if (response.IsSuccessStatusCode is false)
				{
					_onFailure?.Invoke(response);
				}

				response.EnsureSuccessStatusCode();
			}
			catch (Exception ex)
			{
				_onException?.Invoke(ex);

				if (_suppressExceptions is false)
				{
					throw;
				}
			}
		}

		public async Task<T?> SendAsync<T>(CancellationToken cancellationToken = default)
		{
			try
			{
				using HttpRequestMessage request = CreateRequest();

				_beforeSend?.Invoke(request);

				var response = await _httpClient.SendAsync(request, cancellationToken);

				_afterSend?.Invoke(response);

				if (response.IsSuccessStatusCode is false)
				{
					_onFailure?.Invoke(response);
				}

				response.EnsureSuccessStatusCode();

				return await response.Content.ReadFromJsonAsync<T>(_serializerOptions, cancellationToken);
			}
			catch (Exception ex)
			{
				_onException?.Invoke(ex);

				if (_suppressExceptions is false)
				{
					throw;
				}

				return default;
			}
		}
		#endregion /SendAsync()

		private HttpRequestMessage CreateRequest()
		{
			var uri = string.IsNullOrWhiteSpace(_query) ? _targetAddress : $"{_targetAddress}?{_query}";

			var request = new HttpRequestMessage(_method!, uri);

			request.Headers.Clear();

			foreach (var header in _headers)
			{
				request.Headers.Add(header.Key, header.Value);
			}

			if (_method != HttpMethod.Get && _method != HttpMethod.Delete)
			{
				if (_body is not null)
				{
					request.Content = JsonContent.Create(_body, options: _serializerOptions);
				}
				else if (_content is not null)
				{
					request.Content = _content;
				}
			}

			if (_authHeader != null)
			{
				request.Headers.Authorization = _authHeader;
			}

			foreach (var (key, value) in _headers)
			{
				request.Headers.TryAddWithoutValidation(key, value);
			}

			return request;
		}

		private Action<HttpRequestMessage>? _beforeSend;
		public IRequestExecutor BeforeSend(Action<HttpRequestMessage> action)
		{
			_beforeSend = action;
			return this;
		}

		private Action<HttpResponseMessage>? _afterSend;
		public IRequestExecutor AfterSend(Action<HttpResponseMessage> action)
		{
			_afterSend = action;
			return this;
		}

		private Action<HttpResponseMessage>? _onFailure;
		public IRequestExecutor OnFailure(Action<HttpResponseMessage> action)
		{
			_onFailure = action;
			return this;
		}


		private Action<Exception>? _onException;
		public IRequestExecutor OnException(Action<Exception> action)
		{
			_onException = action;
			return this;
		}

		public IRequestExecutor WithTimeout(int seconds)
		{
			if (seconds < 0)
			{
				throw new ArgumentException("Timeout must be non-negative.", nameof(seconds));
			}

			_httpClient.Timeout = TimeSpan.FromSeconds(seconds);

			return this;
		}

		private bool _suppressExceptions;
		public IRequestExecutor SuppressExceptions(bool suppress = true)
		{
			_suppressExceptions = suppress; ;

			return this;
		}
	}
}
