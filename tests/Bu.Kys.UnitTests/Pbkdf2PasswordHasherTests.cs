using Bu.Kys.Infrastructure.Security;

namespace Bu.Kys.UnitTests;

public sealed class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher hasher = new();

    [Fact]
    public void Hash_VerifiesCorrectPasswordAndRejectsWrongOne()
    {
        var hash = hasher.Hash("Kalite-Parola-ğüşiöç");

        Assert.StartsWith("pbkdf2-sha512$210000$", hash);
        Assert.DoesNotContain("Kalite-Parola", hash);
        Assert.True(hasher.Verify(hash, "Kalite-Parola-ğüşiöç"));
        Assert.False(hasher.Verify(hash, "kalite-parola-ğüşiöç"));
    }

    [Fact]
    public void Hash_UsesRandomSalt()
    {
        Assert.NotEqual(hasher.Hash("ayni-parola"), hasher.Hash("ayni-parola"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("duz-metin")]
    [InlineData("pbkdf2-sha512$abc$tuz$hash")]
    [InlineData("pbkdf2-sha512$1000$*gecersiz*$*base64*")]
    public void Verify_ReturnsFalseForMalformedHash(string malformed)
    {
        Assert.False(hasher.Verify(malformed, "herhangi"));
    }
}
