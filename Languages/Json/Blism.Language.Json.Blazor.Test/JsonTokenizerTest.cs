using System.Collections.Immutable;
using Blism.Core;
using Blism.Language.Json.Core;

namespace Blism.Language.Json.Blazor.Test;

public static class JsonTokenizerTest
{
	[Test]
	public static void TestTokenizeObjectWithEscapedStringsNumbersBooleansAndNull()
	{
		const string source = "{\"name\": \"Blism \\\"JSON\\\"\", \"count\": -12.5e+2, \"enabled\": true, \"disabled\": false, \"extra\": null}";

		var result = JsonTokenizer.Instance.Tokenize(source).ToImmutableList();

		var nonWhitespace = result.Where(t => t.Type != JsonTokenType.Whitespace).ToImmutableList();
		Assert.Multiple(() =>
		{
			Assert.That(nonWhitespace[0].Type, Is.EqualTo(JsonTokenType.Punctuation));
			Assert.That(nonWhitespace[0].Value, Is.EqualTo("{"));

			Assert.That(nonWhitespace[1].Type, Is.EqualTo(JsonTokenType.PropertyKey));
			Assert.That(nonWhitespace[1].Value, Is.EqualTo("\"name\""));

			Assert.That(nonWhitespace[2].Type, Is.EqualTo(JsonTokenType.Punctuation));
			Assert.That(nonWhitespace[2].Value, Is.EqualTo(":"));

			Assert.That(nonWhitespace[3].Type, Is.EqualTo(JsonTokenType.String));
			Assert.That(nonWhitespace[3].Value, Is.EqualTo("\"Blism \\\"JSON\\\"\""));

			Assert.That(nonWhitespace[5].Type, Is.EqualTo(JsonTokenType.PropertyKey));
			Assert.That(nonWhitespace[5].Value, Is.EqualTo("\"count\""));

			Assert.That(nonWhitespace[7].Type, Is.EqualTo(JsonTokenType.Number));
			Assert.That(nonWhitespace[7].Value, Is.EqualTo("-12.5e+2"));

			Assert.That(nonWhitespace[9].Type, Is.EqualTo(JsonTokenType.PropertyKey));
			Assert.That(nonWhitespace[9].Value, Is.EqualTo("\"enabled\""));

			Assert.That(nonWhitespace[11].Type, Is.EqualTo(JsonTokenType.Boolean));
			Assert.That(nonWhitespace[11].Value, Is.EqualTo("true"));

			Assert.That(nonWhitespace[15].Type, Is.EqualTo(JsonTokenType.Boolean));
			Assert.That(nonWhitespace[15].Value, Is.EqualTo("false"));

			Assert.That(nonWhitespace[19].Type, Is.EqualTo(JsonTokenType.Null));
			Assert.That(nonWhitespace[19].Value, Is.EqualTo("null"));

			Assert.That(nonWhitespace[20].Type, Is.EqualTo(JsonTokenType.Punctuation));
			Assert.That(nonWhitespace[20].Value, Is.EqualTo("}"));
		});
	}

	[Test]
	public static void TestTokenStyleMapping()
	{
		var mapper = JsonTokenStyleMapper.Instance;

		Assert.Multiple(() =>
		{
			Assert.That(mapper.MapTokenType(JsonTokenType.PropertyKey), Is.EqualTo(StyleTokenType.Identifier));
			Assert.That(mapper.MapTokenType(JsonTokenType.String), Is.EqualTo(StyleTokenType.String));
			Assert.That(mapper.MapTokenType(JsonTokenType.Number), Is.EqualTo(StyleTokenType.Number));
			Assert.That(mapper.MapTokenType(JsonTokenType.Boolean), Is.EqualTo(StyleTokenType.Keyword));
			Assert.That(mapper.MapTokenType(JsonTokenType.Null), Is.EqualTo(StyleTokenType.Keyword));
			Assert.That(mapper.MapTokenType(JsonTokenType.Punctuation), Is.EqualTo(StyleTokenType.Punctuation));
			Assert.That(mapper.MapTokenType(JsonTokenType.Whitespace), Is.EqualTo(StyleTokenType.Whitespace));
			Assert.That(mapper.MapTokenType(JsonTokenType.Unknown), Is.EqualTo(StyleTokenType.Unknown));
		});
	}
}
