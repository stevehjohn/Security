namespace Security.Secrets;

public interface IGf256
{
    byte[] Generate(int degree, byte input);

    byte Evaluate(byte[] polynomial, byte part);

    byte Interpolate(byte[][] points);
    
    byte[] GetWeights(byte[] xs);

    byte Interpolate(byte[] weights, byte[] ys);
}