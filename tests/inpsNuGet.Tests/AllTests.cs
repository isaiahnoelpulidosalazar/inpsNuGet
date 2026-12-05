using inpsNuGet;
using Xunit;

namespace inpsNuGet.Tests;

public class CipherTests
{
    [Fact] public void Caesar_ReadmeExample() => Assert.Equal("KHOOR ZRUOG", Cipher.CaesarCipher("HELLO WORLD", 3));
    [Fact] public void Caesar_NegativeAndLargeShifts() =>
        Assert.Equal(Cipher.CaesarCipher("ABC", 3), Cipher.CaesarCipher("ABC", -23));
    [Fact] public void Keyword_ReadmeExample() => Assert.Equal("AOGGJ UJNGW", Cipher.KeywordCipher("HELLO WORLD", "KEYWORD"));
    [Fact] public void Giovanni_ReadmeExample() => Assert.Equal("RYCCH SHLCE", Cipher.GiovanniCipher("HELLO WORLD", "KEYWORD", "C"));
    [Fact] public void Giovanni_BadKeyLetterThrows() =>
        Assert.Throws<ArgumentException>(() => Cipher.GiovanniCipher("A", "K", "1"));
    [Fact] public void Transposition_ReadmeExample() => Assert.Equal("HLOOLELWRD", Cipher.TranspositionCipher("HELLO WORLD"));
}

public class StringConvertTests
{
    [Fact] public void Reverse() => Assert.Equal("olleh", StringConvert.Reverse("hello"));
    [Fact] public void Hex_Ascii() => Assert.Equal("68656C6C6F", StringConvert.ToHex("hello"));
    [Theory]
    [InlineData("hello")]
    [InlineData("héllo €")]
    public void Hex_RoundTrip(string s) => Assert.Equal(s, StringConvert.FromHex(StringConvert.ToHex(s)));
    [Theory]
    [InlineData("hello")]
    [InlineData("héllo €")]
    public void Binary_RoundTrip(string s) => Assert.Equal(s, StringConvert.FromBinary(StringConvert.ToBinary(s)));
    [Fact] public void Binary_Ascii() => Assert.Equal("0110100001100101011011000110110001101111", StringConvert.ToBinary("hello"));
    [Fact] public void FromBinary_BadLengthThrows() => Assert.Throws<FormatException>(() => StringConvert.FromBinary("0101"));
    [Fact] public void ToDouble_IsCultureInvariant()
    {
        var old = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("de-DE");
            Assert.Equal(3.14, StringConvert.ToDouble("3.14"));
        }
        finally { System.Globalization.CultureInfo.CurrentCulture = old; }
    }
}

public class TextTests
{
    [Fact] public void Extracts() => Assert.Equal("Welcome User", Text.GetTextFromDoubleQuotations("The message is \"Welcome User\" today."));
    [Theory]
    [InlineData("none")]
    [InlineData("one \" quote")]
    public void TooFewQuotes(string s)
    {
        Assert.False(Text.TryGetTextFromDoubleQuotations(s, out _));
        Assert.Throws<FormatException>(() => Text.GetTextFromDoubleQuotations(s));
    }
}

public class CheckTests
{
    [Theory]
    [InlineData("+639171234567", true)]
    [InlineData("09171234567", true)]
    [InlineData("0917-123-4567", true)]
    [InlineData("0817123456", false)]
    [InlineData(null, false)]
    public void PhMobile(string? s, bool expected) => Assert.Equal(expected, Check.IsAValidPhilippineMobileNumber(s));

    [Fact] public void CharacterChecks()
    {
        Assert.True(Check.IsAllNumbers("12345"));
        Assert.False(Check.IsAllNumbers(""));
        Assert.True(Check.HasNumbers("abc1"));
        Assert.False(Check.HasNumbers(null));
        Assert.True(Check.IsAllSymbols("$$$"));
        Assert.True(Check.IsAllPunctuations("..."));
        Assert.True(Check.HasSpecialCharacters("Test#"));
        Assert.True(Check.IsAllSpaces("   "));
        Assert.True(Check.HasNoSpaces("NoSpacesHere"));
        Assert.False(Check.HasNoSpaces("a b"));
    }

    [Fact] public void TimeLeft() =>
        Assert.Equal(9000.0, Check.HowManySecondsLeft(new DateTime(2026, 1, 1, 0, 0, 0), new DateTime(2026, 1, 1, 2, 30, 0)));
}

public class EmailDomainValidatorTests
{
    [Fact] public void SplitMode()
    {
        var v = new EmailDomainValidator().AddDomainName("gmail").AddDomainExtension("com");
        Assert.True(v.IsValid("test@gmail.com"));
        Assert.True(v.IsValid("test@GMAIL.COM"));
        Assert.False(v.IsValid("test@gmail.org"));
        Assert.False(v.IsValid("a@b@gmail.com"));
        Assert.False(v.IsValid("@gmail.com"));
        Assert.False(v.IsValid(null));
    }

    [Fact] public void FullDomainMode()
    {
        var v = new EmailDomainValidator { UseFullDomain = true }.AddDomain("company.co.uk");
        Assert.True(v.IsValid("user@company.co.uk"));
        Assert.False(v.IsValid("user@other.co.uk"));
    }

    [Fact] public void MultiDotExtension()
    {
        var v = new EmailDomainValidator().AddDomainName("company").AddDomainExtension("co.uk");
        Assert.True(v.IsValid("user@company.co.uk"));
    }
}

public class AreaCalculatorTests
{
    [Fact] public void Basics()
    {
        Assert.Equal(16.0, AreaCalculator.SquareArea(4));
        Assert.Equal(78.5398, AreaCalculator.CircleArea(5), 4);
        Assert.Equal(13.0900, AreaCalculator.SectorArea(5, 60), 4);
        Assert.Equal(2.2647, AreaCalculator.SegmentArea(5, 60), 3);
        Assert.Equal(54.0, AreaCalculator.CubeSurfaceArea(3));
        Assert.Equal(113.0973, AreaCalculator.SphereSurfaceArea(3), 4);
    }

    [Fact] public void Shoelace()
    {
        var v = new List<(double X, double Y)> { (0, 0), (4, 0), (4, 3), (0, 3) };
        Assert.Equal(12.0, AreaCalculator.PolygonShoelaceArea(v));
        Assert.Equal(0.0, AreaCalculator.PolygonShoelaceArea(v.Take(2).ToList()));
    }
}

public class SimpleFileHandlerTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "inps-" + Guid.NewGuid().ToString("N"));
    public SimpleFileHandlerTests() => Directory.CreateDirectory(_dir);
    public void Dispose() { try { Directory.Delete(_dir, true); } catch { } }

    [Fact] public void ReadWriteAppend()
    {
        string f = Path.Combine(_dir, "a.txt");
        SimpleFileHandler.Write(f, "a");
        SimpleFileHandler.Append(f, "b");
        Assert.Equal("ab", SimpleFileHandler.Read(f));
    }

    [Fact] public void ExtractZipSafe_ExtractsNormalZip()
    {
        string zip = Path.Combine(_dir, "ok.zip");
        using (var fs = File.Create(zip))
        using (var za = new System.IO.Compression.ZipArchive(fs, System.IO.Compression.ZipArchiveMode.Create))
        using (var w = new StreamWriter(za.CreateEntry("sub/hello.txt").Open())) w.Write("hi");

        string target = Path.Combine(_dir, "out");
        SimpleFileHandler.ExtractZipSafe(zip, target);
        Assert.Equal("hi", File.ReadAllText(Path.Combine(target, "sub", "hello.txt")));
    }

    [Fact] public void ExtractZipSafe_BlocksZipSlip()
    {
        string zip = Path.Combine(_dir, "evil.zip");
        using (var fs = File.Create(zip))
        using (var za = new System.IO.Compression.ZipArchive(fs, System.IO.Compression.ZipArchiveMode.Create))
        using (var w = new StreamWriter(za.CreateEntry("../escaped.txt").Open())) w.Write("x");

        string target = Path.Combine(_dir, "out2");
        Assert.Throws<IOException>(() => SimpleFileHandler.ExtractZipSafe(zip, target));
        Assert.False(File.Exists(Path.Combine(_dir, "escaped.txt")));
    }
}
