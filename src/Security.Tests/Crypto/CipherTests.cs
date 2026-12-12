using System.Diagnostics.CodeAnalysis;
using NUnit.Framework;
using Security.Crypto;
using System.Text;

namespace Security.Tests.Crypto;

[TestFixture]
[SuppressMessage("Performance", "CA1859:Use concrete types when possible for improved performance")]
public class CipherTests
{
    private ISymmetricCipher _cipher;

    [SetUp]
    public void SetUp()
    {
        _cipher = new SymmetricCipher();
    }

    [Test]
    public void Encrypts_data_and_decrypting_yields_initial_secret()
    {
        var key = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1 };
        var iv = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5 };
        var associatedData = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5 };

        const string secretText = "This is a secret don't you know";

        var secretBytes = Encoding.ASCII.GetBytes(secretText);

#pragma warning disable CS0618 // Type or member is obsolete - still needs unit tests
        var cipherBytes = _cipher.Encrypt(secretBytes, key, iv, associatedData);

        Assert.That(secretBytes, Is.Not.EqualTo(cipherBytes));

        var decipheredBytes = _cipher.Decrypt(cipherBytes, key, iv, associatedData);
#pragma warning restore CS0618 // Type or member is obsolete

        var decipheredText = Encoding.ASCII.GetString(decipheredBytes);

        Assert.That(decipheredText, Is.EqualTo(secretText));
    }

    [Test]
    public void Encrypts_data_and_decrypting_yields_initial_secret_with_more_secure_methods()
    {
        var key = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1 };
        var associatedData = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5 };

        const string secretText = "This is a secret don't you know";

        var secretBytes = Encoding.ASCII.GetBytes(secretText);

#pragma warning disable CS0618 // Type or member is obsolete - still needs unit tests
        var cipherBytes = _cipher.Encrypt(secretBytes, key, associatedData);

        Assert.That(secretBytes, Is.Not.EqualTo(cipherBytes));

        var decipheredBytes = _cipher.Decrypt(cipherBytes, key, associatedData);
#pragma warning restore CS0618 // Type or member is obsolete

        var decipheredText = Encoding.ASCII.GetString(decipheredBytes);

        Assert.That(decipheredText, Is.EqualTo(secretText));
    }
}