using Blism.Core;

namespace Blism.Language.Json.Core;

public class JsonTokenStyleMapper : ITokenStyleMapper<JsonTokenType>
{
	public static readonly JsonTokenStyleMapper Instance = new();

	public StyleTokenType MapTokenType(JsonTokenType tokenType)
	{
		return tokenType switch
		{
			JsonTokenType.PropertyKey => StyleTokenType.Identifier,
			JsonTokenType.String => StyleTokenType.String,
			JsonTokenType.Number => StyleTokenType.Number,
			JsonTokenType.Boolean => StyleTokenType.Keyword,
			JsonTokenType.Null => StyleTokenType.Keyword,
			JsonTokenType.Punctuation => StyleTokenType.Punctuation,
			JsonTokenType.Whitespace => StyleTokenType.Whitespace,
			_ => StyleTokenType.Unknown,
		};
	}
}
