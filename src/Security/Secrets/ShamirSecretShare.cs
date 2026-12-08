using System;
using System.Collections.Generic;
using System.Linq;
using Security.Random;

namespace Security.Secrets;

public class ShamirSecretShare : IShamirSecretShare
{
    private readonly IGf256 _gf256;
    
    private readonly IRng _rng;

    public ShamirSecretShare(IGf256 gf256, IRng rng)
    {
        _gf256 = gf256;
        
        _rng = rng;
    }

    public IEnumerable<byte[]> Split(byte[] secret, int parts, int minimum)
    {
        ArgumentNullException.ThrowIfNull(secret);

        if (parts is < 1 or > 15)
        {
            throw new ArgumentOutOfRangeException(nameof(parts));
        }

        if (minimum < 1 || minimum > parts)
        {
            throw new ArgumentOutOfRangeException(nameof(minimum));
        }

        var length = secret.Length;
        
        var shares = new byte[parts][];
        
        var header = new byte[1];

        for (var j = 0; j < parts; j++)
        {
            shares[j] = new byte[length + 1];

            _rng.GetBytes(header);

            shares[j][0] = (byte)((header[0] & 0xF0) | (j + 1));
        }

        for (var i = 0; i < length; i++)
        {
            var polynomial = _gf256.Generate(minimum - 1, secret[i]);

            for (var j = 0; j < parts; j++)
            {
                shares[j][i + 1] = _gf256.Evaluate(polynomial, (byte)(j + 1));
            }
        }

        return shares;
    }

    public byte[] Join(IEnumerable<byte[]> parts)
    {
        var shares = parts.ToArray();
        
        var partCount = shares.Length;

        if (partCount is < 1 or > 15)
        {
            throw new ArgumentException("Invalid share count.", nameof(parts));
        }

        var length = shares[0].Length - 1;

        var xs = new byte[partCount];
        
        var ys = new byte[partCount];

        var seen = 0;

        for (var j = 0; j < partCount; j++)
        {
            if (shares[j].Length == 0 || shares[j].Length != length + 1)
            {
                throw new ArgumentException("Invalid share length.", nameof(parts));
            }

            var x = (byte)(shares[j][0] & 0x0F);
            
            var mask = 1 << x;

            if (x == 0 || (seen & mask) != 0)
            {
                throw new ArgumentException("Invalid share identifier.", nameof(parts));
            }

            seen |= mask;
            
            xs[j] = x;
        }

        var weights = _gf256.GetWeights(xs);
        
        var secret = new byte[length];

        for (var i = 0; i < length; i++)
        {
            for (var j = 0; j < partCount; j++)
            {
                ys[j] = shares[j][i + 1];
            }

            secret[i] = _gf256.Interpolate(weights, ys);
        }

        return secret;
    }}