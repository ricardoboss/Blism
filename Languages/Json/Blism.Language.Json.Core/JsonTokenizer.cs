using System.Text.RegularExpressions;
using Blism.Core;

namespace Blism.Language.Json.Core;

public class JsonTokenizer : BaseTokenizer<JsonTokenType>
{
	public static readonly JsonTokenizer Instance = new();

	protected override IEnumerable<(Regex regex, JsonTokenType type)> GetTokenDefinitions()
	{
		yield return (new(@"\s+"), JsonTokenType.Whitespace);
		yield return (new(@"""(?:\\.|[^""\\])*""(?=\s*:)"), JsonTokenType.PropertyKey);
		yield return (new(@"""(?:\\.|[^""\\])*"""), JsonTokenType.String);
		yield return (new(@"-?(?:0|[1-9]\d*)(?:\.\d+)?(?:[eE][+-]?\d+)?"), JsonTokenType.Number);
		yield return (new(@"\b(?:true|false)\b"), JsonTokenType.Boolean);
		yield return (new(@"\bnull\b"), JsonTokenType.Null);
		yield return (new(@"[\[\]{},:]"), JsonTokenType.Punctuation);
	}

	protected override JsonTokenType UnknownTokenType => JsonTokenType.Unknown;
}
