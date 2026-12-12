using System;
using System.Security.Cryptography;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

namespace Security.Crypto;

public class SymmetricCipher : ISymmetricCipher
{
    [Obsolete("Use the overload that automatically generates a secure IV.")]
    public byte[] Encrypt(byte[] secret, byte[] key, byte[] iv, byte[] associatedData = null)
    {
        return EncryptInternal(secret, key, iv, associatedData);
    }


    [Obsolete("Use the overload that extracts the embedded IV.")]
    public byte[] Decrypt(byte[] cipherText, byte[] key, byte[] iv, byte[] associatedData = null)
    {
        return DecryptInternal(cipherText, key, iv, associatedData);
    }

    public byte[] Encrypt(byte[] secret, byte[] key)
    {
        var iv = RandomNumberGenerator.GetBytes(12);

        var cipherText = EncryptInternal(secret, key, iv);

        var result = new byte[iv.Length + cipherText.Length];

        iv.CopyTo(result, 0);

        cipherText.CopyTo(result, iv.Length);

        return result;
    }

    public byte[] Decrypt(byte[] cipherText, byte[] key)
    {
        if (cipherText.Length < 28)
        {
            throw new ArgumentException("Invalid ciphertext.", nameof(cipherText));
        }

        var iv = cipherText[..12];

        return DecryptInternal(cipherText[12..], key, iv);
    }

    private static byte[] EncryptInternal(byte[] secret, byte[] key, byte[] iv, byte[] associatedData = null)
    {
        var cipherParameters = associatedData == null
            ? new AeadParameters(new KeyParameter(key), 128, iv)
            : new AeadParameters(new KeyParameter(key), 128, iv, associatedData);

        var cipher = new GcmBlockCipher(new AesEngine());

        cipher.Init(true, cipherParameters);

        var cipherText = new byte[cipher.GetOutputSize(secret.Length)];

        var len = cipher.ProcessBytes(secret, 0, secret.Length, cipherText, 0);

        cipher.DoFinal(cipherText, len);

        return cipherText;
    }


    private static byte[] DecryptInternal(byte[] cipherText, byte[] key, byte[] iv, byte[] associatedData = null)
    {
        var cipherParameters = associatedData == null
            ? new AeadParameters(new KeyParameter(key), 128, iv)
            : new AeadParameters(new KeyParameter(key), 128, iv, associatedData);

        var cipher = new GcmBlockCipher(new AesEngine());

        cipher.Init(false, cipherParameters);

        var plainText = new byte[cipher.GetOutputSize(cipherText.Length)];

        var len = cipher.ProcessBytes(cipherText, 0, cipherText.Length, plainText, 0);

        cipher.DoFinal(plainText, len);

        return plainText;
    }
}