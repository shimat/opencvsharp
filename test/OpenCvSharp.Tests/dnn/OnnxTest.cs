using System.Runtime.InteropServices;
using OpenCvSharp.Dnn;
using Xunit;

#pragma warning disable CA1707

namespace OpenCvSharp.Tests.Dnn;

public class OnnxTest : TestBase
{
    // Platform check for conditional test execution
    public static bool IsWindowsOrLinux => RuntimeInformation.IsOSPlatform(OSPlatform.Windows) || RuntimeInformation.IsOSPlatform(OSPlatform.Linux);

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void LoadExternalWeights(bool unicode, bool mapExternalData)
    {
        AssertExternalWeights(unicode, path => Cv2.Dnn.ReadNetFromONNX(path, EngineType.Auto, mapExternalData));
    }

    [Fact]
    public void LoadExternalWeightsWithDefaultOptions()
    {
        AssertExternalWeights(true, path => Net.ReadNetFromONNX(path));
    }

    [Fact]
    public void InferOnnxWithExternalWeightsFromUnicodePath()
    {
        AssertExternalWeights(true, path => Cv2.Dnn.ReadNet(path));
    }

    private static void AssertExternalWeights(bool unicode, Func<string, Net?> load)
    {
        // ONNX opset 13: y = x + w, with w stored as four float32 values in weight.bin.
        const string model = "CAg6gAEKDgoBeAoBdxIBeSIDQWRkEgR0ZXN0Kj4IAQgEEAFCAXdqFgoIbG9jYXRpb24SCndlaWdodC5iaW5q" +
            "CwoGb2Zmc2V0EgEwagwKBmxlbmd0aBICMTZwAVoTCgF4Eg4KDAgBEggKAggBCgIIBGITCgF5Eg4KDAgBEggKAggBCgIIBEICEA0=";
        var suffix = unicode ? "_\U0001F600" : "";
        var directory = Directory.CreateTempSubdirectory("onnx" + suffix);
        try
        {
            var path = Path.Combine(directory.FullName, $"model{suffix}.onnx");
            File.WriteAllBytes(path, Convert.FromBase64String(model));
            using (var writer = new BinaryWriter(File.Create(Path.Combine(directory.FullName, "weight.bin"))))
            {
                for (int i = 1; i <= 4; i++)
                    writer.Write((float)i);
            }

            using var net = load(path);
            Assert.NotNull(net);
            using var input = Mat.FromArray(new float[,] { { 10, 20, 30, 40 } });
            net.SetInput(input);
            using var output = net.Forward();
            using var expected = Mat.FromArray(new float[,] { { 11, 22, 33, 44 } });
            Assert.Equal(0d, Cv2.Norm(output, expected, NormTypes.INF));
        }
        finally
        {
            directory.Delete(true);
        }
    }

    [Fact(Skip = "Only runs on Windows or Linux", SkipUnless = nameof(IsWindowsOrLinux))]
    public void ReadModelFromMemorySegment()
    {
        var model = File.ReadAllBytes(Path.Combine("_data", "model", "mnist-8.onnx"));
        var data = new byte[model.Length + 8];
        model.CopyTo(data, 6);
        using var stream = new MemoryStream(data, 2, model.Length + 4, false, true);
        stream.Position = 4;
        using var net = Cv2.Dnn.ReadNetFromONNX(stream);
        Assert.NotNull(net);
        Assert.Equal(stream.Length, stream.Position);
    }

    [Fact(Skip = "Only runs on Windows or Linux", SkipUnless = nameof(IsWindowsOrLinux))]
    // ReSharper disable once IdentifierTypo
    public void LoadMnistTrainingDataFromFile_NetRecognizesAnImageOfA9Correctly()
    {
        using var imgOf9 = LoadImage(Path.Combine("Dnn", "MNIST_9.png"), ImreadModes.Grayscale);
            
        using var img9DataBlob = Cv2.Dnn.BlobFromImage(imgOf9, 1.0 / 255.0, new Size(28, 28));
        var modelPath = Path.Combine("_data", "model", "mnist-8.onnx");
        var res = -1;

        using (var net = Cv2.Dnn.ReadNetFromONNX(modelPath))
        {
            Assert.NotNull(net);
            net!.SetInput(img9DataBlob);
               
            using (var prob = net.Forward())
                res = GetResultClass(prob);
        }

        Assert.Equal(9, res);
    }
    
    [Fact(Skip = "Only runs on Windows or Linux", SkipUnless = nameof(IsWindowsOrLinux))]
    // ReSharper disable once IdentifierTypo
    public void LoadMnistTrainingDataFromStream_NetRecognizesAnImageOfA5Correctly()
    {
        using var imgOf5 = LoadImage(Path.Combine("Dnn", "MNIST_5.png"), ImreadModes.Grayscale);

        using var img5DataBlob = Cv2.Dnn.BlobFromImage(imgOf5, 1.0 / 255.0, new Size(28, 28));
        var modelPath = Path.Combine("_data", "model", "mnist-8.onnx");
        var res = -1;

        using (var stream = new FileStream(modelPath, FileMode.Open))
        {
            using (var net = Cv2.Dnn.ReadNetFromONNX(stream))
            {
                Assert.NotNull(net);
                net!.SetInput(img5DataBlob);

                using (var prob = net.Forward())
                    res = GetResultClass(prob);
            }
        }

        Assert.Equal(5, res);
    }

    private static int GetResultClass(Mat prob)
    {
        var channels = prob.Size(1);
        using Mat strip = prob.ReshapeChannels(1, channels);

        var minIdx = new[] {-1};
        var maxIdx = new[] { -1 };
        Cv2.MinMaxIdx(strip, minIdx, maxIdx);

        return maxIdx[0];
    }
}
