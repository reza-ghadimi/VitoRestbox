using System.Collections.Generic;

namespace VitoRestbox.Abstractions
{
	public class HeaderBuilder
	{
		private readonly Dictionary<string, string> _headers = new();

		public HeaderBuilder Add(string key, string value)
		{
			_headers[key] = value;
			return this;
		}

		internal IReadOnlyDictionary<string, string> Build() => _headers;
	}
}