using OpenCvSharp.Internal;
using OpenCvSharp.Internal.Vectors;

namespace OpenCvSharp.Dnn;

/// <summary>
/// Tokenizer for LLM / VLM text (OpenCV 5). Provides a simple API to encode text to token ids
/// and decode token ids back to text. Supports the BPE (e.g. GPT-2 / GPT-4), Gemma, SentencePiece,
/// Unigram and WordPiece families.
/// </summary>
public class Tokenizer : CvObject
{
    private Tokenizer(IntPtr ptr)
    {
        SetSafeHandle(new OpenCvPtrSafeHandle(ptr, ownsHandle: true,
            static h => NativeMethods.HandleException(NativeMethods.dnn_Tokenizer_delete(h))));
    }

    /// <summary>
    /// Loads a tokenizer from a model directory. The directory must contain a config.json and a tokenizer.json.
    /// The optional <c>method</c> field of config.json ("BPE", "Gemma", "SentencePiece", "Unigram" or "WordPiece")
    /// selects the tokenizer family; without it, the family is detected from tokenizer.json,
    /// so a stock Hugging Face config works unmodified.
    /// </summary>
    /// <param name="modelConfig">Path to the model directory, or to its config.json.</param>
    /// <returns>A ready-to-use Tokenizer.</returns>
    public static Tokenizer Load(string modelConfig)
    {
        ArgumentNullException.ThrowIfNull(modelConfig);

        NativeMethods.HandleException(
            NativeMethods.dnn_Tokenizer_load(modelConfig, out var ptr));
        if (ptr == IntPtr.Zero)
            throw new OpenCvSharpException($"Failed to load {nameof(Tokenizer)}");
        return new Tokenizer(ptr);
    }

    /// <summary>
    /// Encodes UTF-8 text to token ids.
    /// </summary>
    /// <param name="text">UTF-8 input string.</param>
    /// <returns>The token ids.</returns>
    public int[] Encode(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        ThrowIfDisposed();

        using var vec = new StdVector<int>();
        NativeMethods.HandleException(
            NativeMethods.dnn_Tokenizer_encode(Handle, text, vec.CvPtr));
        return vec.ToArray();
    }

    /// <summary>
    /// Encodes several UTF-8 text chunks as one sequence.
    /// </summary>
    /// <remarks>
    /// <para>The chunks are laid out the way the model's <c>post_processor</c> declares a <c>pair</c> of sequences,
    /// repeated for as many chunks as are given. For a BERT-family tokenizer that is
    /// <c>[CLS] chunk0 [SEP] chunk1 [SEP] ... chunkN-1 [SEP]</c>; for T5 it is <c>chunk0 &lt;/s&gt; chunk1 &lt;/s&gt; ...</c>.</para>
    /// <para>A single chunk is encoded exactly like <see cref="Encode(string)"/>. Two or more chunks require a
    /// tokenizer with a <c>pair</c> template: BERT, ALBERT, T5 and Gemma have one, while byte-level BPE models
    /// such as GPT-2 do not.</para>
    /// </remarks>
    /// <param name="textChunks">UTF-8 input chunks. Must not be empty or contain null.</param>
    /// <returns>The token ids.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="textChunks"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="textChunks"/> contains a null element.</exception>
    /// <exception cref="OpenCVException"><paramref name="textChunks"/> is empty, or it holds more than one chunk
    /// and the loaded tokenizer has no <c>pair</c> template.</exception>
    public int[] Encode(IEnumerable<string> textChunks)
    {
        ArgumentNullException.ThrowIfNull(textChunks);
        ThrowIfDisposed();

        var chunksArray = textChunks.ToArray();
        if (Array.IndexOf(chunksArray, null) >= 0)
            throw new ArgumentException("textChunks contains null element", nameof(textChunks));

        using var vec = new StdVector<int>();
        NativeMethods.HandleException(
            NativeMethods.dnn_Tokenizer_encodeChunks(Handle, chunksArray, chunksArray.Length, vec.CvPtr));
        return vec.ToArray();
    }

    /// <summary>
    /// Decodes token ids back to text.
    /// </summary>
    /// <param name="tokens">The token ids.</param>
    /// <returns>The decoded UTF-8 string.</returns>
    public string Decode(int[] tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        ThrowIfDisposed();

        using var stdString = new StdString();
        NativeMethods.HandleException(
            NativeMethods.dnn_Tokenizer_decode(Handle, tokens, tokens.Length, stdString.CvPtr));
        return stdString.ToString();
    }
}
