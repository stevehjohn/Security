using System;

namespace Security.Crypto;

public interface ISymmetricCipher
{
    [Obsolete("Use the overload that automatically generates a secure IV.")]
    byte[] Encrypt(byte[] secret, byte[] key, byte[] iv, byte[] associatedData = null);

    [Obsolete("Use the overload that automatically generates a secure IV.")]
    byte[] Decrypt(byte[] cipherText, byte[] key, byte[] iv, byte[] associatedData = null);

    byte[] Encrypt(byte[] secret, byte[] key);
    
    byte[] Decrypt(byte[] cipherText, byte[] key);
}