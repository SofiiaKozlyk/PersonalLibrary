using Library.Services.Security;
using Xunit;

namespace Library.Tests.Services.Security;

public class PasswordHasherTests
{
    private const string Password = "some pas test";

    [Fact]
    public void Hash_ReturnsBcryptHashThatVerifiesThePassword()
    {
        var hash = PasswordHasher.Hash(Password);

        Assert.NotEqual(Password, hash);
        Assert.True(PasswordHasher.IsHashed(hash));
        Assert.True(PasswordHasher.Verify(Password, hash));
    }

    [Fact]
    public void Hash_UsesDifferentSaltForEachHash()
    {
        var firstHash = PasswordHasher.Hash(Password);
        var secondHash = PasswordHasher.Hash(Password);

        Assert.NotEqual(firstHash, secondHash);
        Assert.True(PasswordHasher.Verify(Password, firstHash));
        Assert.True(PasswordHasher.Verify(Password, secondHash));
    }

    [Fact]
    public void Verify_WhenHashedPasswordDoesNotMatch_ReturnsFalse()
    {
        var hash = PasswordHasher.Hash(Password);

        Assert.False(PasswordHasher.Verify("different password", hash));
    }

    [Theory]
    [InlineData("$2a$")]
    [InlineData("$2b$")]
    [InlineData("$2y$")]
    public void IsHashed_WhenStoredPasswordUsesSupportedPrefix_ReturnsTrue(string prefix)
    {
        Assert.True(PasswordHasher.IsHashed(prefix + "example"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("plain text password")]
    public void IsHashed_WhenStoredPasswordIsNotBcrypt_ReturnsFalse(string storedPassword)
    {
        Assert.False(PasswordHasher.IsHashed(storedPassword));
    }

    [Fact]
    public void Verify_WhenStoredPasswordIsLegacyPlainText_ReturnsTrueForMatchingPassword()
    {
        Assert.True(PasswordHasher.Verify(Password, Password));
    }

    [Fact]
    public void Verify_WhenLegacyStoredPasswordHasTrailingWhitespace_ReturnsTrue()
    {
        Assert.True(PasswordHasher.Verify(Password, Password + "  "));
    }

    [Fact]
    public void Verify_WhenLegacyPlainTextDoesNotMatch_ReturnsFalse()
    {
        Assert.False(PasswordHasher.Verify("different password", Password));
    }
}
