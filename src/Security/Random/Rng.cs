using System.Security.Cryptography;

namespace Security.Random;

public class Rng : IRng
{
    public void GetBytes(byte[] bytes)
    {
        RandomNumberGenerator.Fill(bytes);
    }
}