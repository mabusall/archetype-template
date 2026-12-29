namespace Archetype.Shared.DataProtection;

public interface IAesGcmProtector
{
    string Protect(string plaintext);
    string Unprotect(string protectedPayload);
}

public interface IOtpEmailCodeProtector : IAesGcmProtector { }

public sealed class OtpEmailCodeProtector(string keyMaterial) : IOtpEmailCodeProtector
{
    private const int NonceLength = 12;
    private const int TagLength = 16;
    private readonly byte[] _key = DeriveKey(keyMaterial);

    public string Protect(string otpCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(otpCode);

        byte[] nonce = RandomNumberGenerator.GetBytes(NonceLength);
        byte[] plaintext = Encoding.UTF8.GetBytes(otpCode);
        byte[] ciphertext = new byte[plaintext.Length];
        byte[] tag = new byte[TagLength];

        using AesGcm aes = new(_key, TagLength);
        aes.Encrypt(nonce, plaintext, ciphertext, tag);

        return Convert.ToBase64String([.. nonce, .. tag, .. ciphertext]);
    }

    public string Unprotect(string protectedOtpCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(protectedOtpCode);

        byte[] payload = Convert.FromBase64String(protectedOtpCode);
        if (payload.Length <= NonceLength + TagLength)
            throw new CryptographicException("The protected OTP payload is invalid.");

        byte[] nonce = payload[..NonceLength];
        byte[] tag = payload[NonceLength..(NonceLength + TagLength)];
        byte[] ciphertext = payload[(NonceLength + TagLength)..];
        byte[] plaintext = new byte[ciphertext.Length];

        using AesGcm aes = new(_key, TagLength);
        aes.Decrypt(nonce, ciphertext, tag, plaintext);

        return Encoding.UTF8.GetString(plaintext);
    }

    private static byte[] DeriveKey(string keyMaterial)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keyMaterial);
        return SHA256.HashData(Encoding.UTF8.GetBytes(keyMaterial));
    }
}
