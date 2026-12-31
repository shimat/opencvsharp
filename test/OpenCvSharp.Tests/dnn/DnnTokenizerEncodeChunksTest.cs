using OpenCvSharp.Dnn;
using Xunit;

namespace OpenCvSharp.Tests.Dnn;

// Tests for Tokenizer.Encode(IEnumerable<string>) against tiny handwritten tokenizers, so no model download is needed.
public sealed class DnnTokenizerEncodeChunksTest : TestBase, IDisposable
{
    // WordPiece with BERT's post_processor. Ids are the values in "vocab".
    private const string WordPieceTokenizerJson = """
        {
          "added_tokens": [
            { "id": 1, "content": "[CLS]", "special": true },
            { "id": 2, "content": "[SEP]", "special": true }
          ],
          "normalizer": { "type": "BertNormalizer", "lowercase": false, "strip_accents": false },
          "post_processor": {
            "type": "TemplateProcessing",
            "single": [
              { "SpecialToken": { "id": "[CLS]" } },
              { "Sequence": { "id": "A" } },
              { "SpecialToken": { "id": "[SEP]" } }
            ],
            "pair": [
              { "SpecialToken": { "id": "[CLS]" } },
              { "Sequence": { "id": "A" } },
              { "SpecialToken": { "id": "[SEP]" } },
              { "Sequence": { "id": "B" } },
              { "SpecialToken": { "id": "[SEP]" } }
            ]
          },
          "model": {
            "type": "WordPiece",
            "unk_token": "[UNK]",
            "continuing_subword_prefix": "##",
            "vocab": { "[UNK]": 0, "[CLS]": 1, "[SEP]": 2, "hello": 3, "world": 4, "こんにちは": 5, "世": 6, "界": 7, "café": 8 }
          }
        }
        """;

    // Byte-level BPE (GPT-2 shape): no post_processor, hence no pair template.
    private const string BpeTokenizerJson = """
        {
          "pre_tokenizer": { "type": "ByteLevel" },
          "model": {
            "type": "BPE",
            "vocab": { "h": 0, "i": 1, "hi": 2 },
            "merges": [ "h i" ]
          }
        }
        """;

    private readonly string directory = Path.Combine(Path.GetTempPath(), $"ocs_tokenizer_{Guid.NewGuid():N}");

    public void Dispose()
    {
        if (Directory.Exists(directory))
            Directory.Delete(directory, true);
    }

    private Tokenizer Load(string method, string tokenizerJson)
    {
        var modelDirectory = Path.Combine(directory, method);
        Directory.CreateDirectory(modelDirectory);
        File.WriteAllText(Path.Combine(modelDirectory, "config.json"), $$"""{ "method": "{{method}}" }""");
        File.WriteAllText(Path.Combine(modelDirectory, "tokenizer.json"), tokenizerJson);
        return Tokenizer.Load(modelDirectory + Path.DirectorySeparatorChar);
    }

    [Fact]
    public void SingleChunkEqualsStringOverload()
    {
        using var tokenizer = Load("WordPiece", WordPieceTokenizerJson);

        var expected = tokenizer.Encode("hello world");

        Assert.Equal([1, 3, 4, 2], expected);
        Assert.Equal(expected, tokenizer.Encode(["hello world"]));
    }

    [Fact]
    public void MultipleChunksFollowPairTemplate()
    {
        using var tokenizer = Load("WordPiece", WordPieceTokenizerJson);

        Assert.Equal([1, 3, 2, 4, 2], tokenizer.Encode(["hello", "world"]));
        Assert.Equal([1, 3, 2, 4, 2, 3, 4, 2], tokenizer.Encode(new List<string> { "hello", "world", "hello world" }));
    }

    [Fact]
    public void NonAsciiChunksArePassedAsUtf8()
    {
        using var tokenizer = Load("WordPiece", WordPieceTokenizerJson);

        Assert.Equal([1, 5, 2, 6, 7, 2, 8, 2], tokenizer.Encode(["こんにちは", "世界", "café"]));
    }

    [Fact]
    public void EmptyChunksThrow()
    {
        using var tokenizer = Load("WordPiece", WordPieceTokenizerJson);

        Assert.Throws<OpenCVException>(() => tokenizer.Encode(Array.Empty<string>()));
    }

    [Fact]
    public void NullArgumentsThrow()
    {
        using var tokenizer = Load("WordPiece", WordPieceTokenizerJson);

        Assert.Throws<ArgumentNullException>(() => tokenizer.Encode((IEnumerable<string>)null!));
        Assert.Throws<ArgumentException>(() => tokenizer.Encode(["hello", null!]));
    }

    [Fact]
    public void MultipleChunksWithoutPairTemplateThrow()
    {
        using var tokenizer = Load("BPE", BpeTokenizerJson);

        Assert.Equal(tokenizer.Encode("hi"), tokenizer.Encode(["hi"]));
        Assert.Throws<OpenCVException>(() => tokenizer.Encode(["hi", "hi"]));
    }
}
