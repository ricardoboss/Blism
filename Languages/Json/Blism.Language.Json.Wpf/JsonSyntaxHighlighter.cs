using Blism.Language.Json.Core;
using Blism.Wpf;

namespace Blism.Language.Json.Wpf;

public class JsonSyntaxHighlighter : SyntaxHighlighter<JsonTokenType>
{
	public JsonSyntaxHighlighter()
	{
		Tokenizer = JsonTokenizer.Instance;
		StyleMapper = JsonTokenStyleMapper.Instance;
	}
}
