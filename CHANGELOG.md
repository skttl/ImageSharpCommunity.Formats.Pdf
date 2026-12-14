# Changelog

## 0.2.1

- Fixes a native PDFium crash during decoding and identification by keeping the PDF buffer pinned until the document closes ([#4](https://github.com/skttl/ImageSharpCommunity.Formats.Pdf/issues/4)).
- Adds regression tests for both operations under compacting garbage collection.
- Simplifies PDF registration in the Umbraco example.
- Uses NuGet Trusted Publishing for stable and preview releases on the ImageSharp 3 branch.
