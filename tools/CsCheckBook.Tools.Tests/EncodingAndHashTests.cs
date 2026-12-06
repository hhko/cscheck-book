using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Policy;

namespace CsCheckBook.Tools.Tests;

/// <summary>인코딩 검사(D-018)와 출처 해시 정규화(D-015) 골든 테스트.</summary>
public sealed class EncodingAndHashTests
{
    [Test]
    public async Task HasBom_distinguishes_utf8_with_and_without_bom()
    {
        var dir = Directory.CreateTempSubdirectory("cscheckbook-enc-");
        try
        {
            var withBom = Path.Combine(dir.FullName, "a.ps1");
            var withoutBom = Path.Combine(dir.FullName, "b.ps1");
            File.WriteAllText(withBom, "# 한글", new System.Text.UTF8Encoding(true));
            File.WriteAllText(withoutBom, "# 한글", new System.Text.UTF8Encoding(false));
            await Assert.That(EncodingCommand.HasBom(withBom)).IsTrue();
            await Assert.That(EncodingCommand.HasBom(withoutBom)).IsFalse();
        }
        finally
        {
            dir.Delete(true);
        }
    }

    [Test]
    public async Task Sha256_ignores_line_ending_style() =>
        await Assert.That(Hashing.Sha256("a\r\nb\r\n")).IsEqualTo(Hashing.Sha256("a\nb\n"));

    [Test]
    [Arguments("abc", "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad")]
    [Arguments("", "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855")]
    public async Task Sha256_matches_known_digests(string text, string digest) =>
        await Assert.That(Hashing.Sha256(text)).IsEqualTo(digest);

    [Test]
    public async Task Sha256_changes_when_content_changes() =>
        await Assert.That(Hashing.Sha256("a\nb\n")).IsNotEqualTo(Hashing.Sha256("a\nc\n"));

    [Test]
    public async Task Sha256_is_lowercase_hex_of_fixed_length()
    {
        var h = Hashing.Sha256("CsCheck");
        await Assert.That(h.Length).IsEqualTo(64);
        await Assert.That(h).IsEqualTo(h.ToLowerInvariant());
    }
}
