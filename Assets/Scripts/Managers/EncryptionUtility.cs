using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class EncryptionUtility
{
  private static readonly string encriptionKey = "74ad5073bedbcad80ec814883606f68b0c43d55ffa7953afed5d13afc6124d1b";

  public static string EncryptString(string plainText)
  {
    byte[] key = Encoding.UTF8.GetBytes(encriptionKey[..32]);

    using Aes aesAlgo = Aes.Create();

    aesAlgo.Key = key;
    aesAlgo.GenerateIV();

    ICryptoTransform encryptor = aesAlgo.CreateEncryptor(aesAlgo.Key, aesAlgo.IV);

    using var msEcrypt = new MemoryStream();

    msEcrypt.Write(aesAlgo.IV, 0, aesAlgo.IV.Length);
    
    using (var csEncrypt = new CryptoStream(msEcrypt, encryptor, CryptoStreamMode.Write))
    {
      using var swEncrypt = new StreamWriter(csEncrypt);
      swEncrypt.Write(plainText);
    }

    return Convert.ToBase64String(msEcrypt.ToArray());
  }

  public static string DecryptString(string cipherText)
  {
    byte[] fullCipher = Convert.FromBase64String(cipherText);
    byte[] iv = new byte[16];
    byte[] cipher = new byte[fullCipher.Length - 16];

    Array.Copy(fullCipher, iv, iv.Length);
    Array.Copy(fullCipher, 16, cipher, 0, cipher.Length);

    byte[] key = Encoding.UTF8.GetBytes(encriptionKey.Substring(0, 32));

    using Aes aesAlgo = Aes.Create();
    aesAlgo.Key = key;
    aesAlgo.IV = iv;

    ICryptoTransform decrypter = aesAlgo.CreateDecryptor(aesAlgo.Key, aesAlgo.IV);

    using var msDecrypt = new MemoryStream(cipher);
    using var csDecrypt = new CryptoStream(msDecrypt, decrypter, CryptoStreamMode.Read);
    using var srDecrypt = new StreamReader(csDecrypt);

    return srDecrypt.ReadToEnd();
  }
}
