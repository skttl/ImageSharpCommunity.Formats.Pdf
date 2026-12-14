using System.Diagnostics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Xunit;

namespace ImageSharpCommunity.Formats.Pdf.Tests;

public class PdfDecoderTests
{
    [Theory]
    [InlineData("Decode")]
    [InlineData("Identify")]
    public async Task FirstPageRemainsValidDuringCompactingGC(string operation)
    {
        // A native access violation would otherwise terminate the entire test host.
        using var worker = Process.Start(new ProcessStartInfo("dotnet")
        {
            ArgumentList = { typeof(PdfDecoderTests).Assembly.Location, operation },
            UseShellExecute = false,
            RedirectStandardError = true
        })!;
        var error = worker.StandardError.ReadToEndAsync();
        try
        {
            await worker.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(60));
        }
        finally
        {
            if (!worker.HasExited)
            {
                worker.Kill();
            }
        }

        Assert.True(worker.ExitCode == 0, await error);
    }

    private static void Main(string[] args)
    {
        Configuration.Default.Configure(new PdfConfigurationModule());
        var pdf = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "sample.pdf"));
        using var reference = Image.Load<Rgba32>(pdf);
        var expected = new Rgba32[reference.Width * reference.Height];
        reference.CopyPixelDataTo(expected);
        var actual = new Rgba32[expected.Length];

        var collector = new Thread(() =>
        {
            while (true)
            {
                GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
                Thread.Sleep(1);
            }
        }) { IsBackground = true };
        collector.Start();

        for (int i = 0; i < 200; i++)
        {
            using var stream = new MemoryStream(pdf);
            if (args[0] == "Identify")
            {
                Assert.Equal(reference.Size, Image.Identify(stream).Size);
            }
            else
            {
                using var image = Image.Load<Rgba32>(stream);
                Assert.Equal(reference.Size, image.Size);
                image.CopyPixelDataTo(actual);
                Assert.True(expected.AsSpan().SequenceEqual(actual), $"Pixels changed on iteration {i}");
            }
        }
    }
}
