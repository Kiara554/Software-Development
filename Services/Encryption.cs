using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ProjetES.Services;

public class Encryption
{

    private static Encryption _instance;
    private readonly object _lock = new object();


    public Encryption() { }
    
    public static Encryption GetInstance()
    {
        // If _instance is null (i.e., Log hasn't been created yet), create a new instance.
        if (_instance == null)
        {
            _instance = new Encryption();
        }
        return _instance;
    }
    
    public async Task EncryptFile(string inputFile, string outputFile)
    {
        
        Console.WriteLine($"Encrypting file: {inputFile}");
        Console.WriteLine($"Output file: {outputFile}");

        using (SymmetricAlgorithm aes = Aes.Create())
        {

            aes.GenerateKey();
            aes.GenerateIV();

            using (FileStream fileStream = new FileStream(outputFile, FileMode.Create))
            using (CryptoStream cryptoStream = new CryptoStream(fileStream, aes.CreateEncryptor(aes.Key, aes.IV),
                       CryptoStreamMode.Write))
                lock (_lock)
                {
                    using (FileStream inputFileStream = new FileStream(inputFile, FileMode.Open))
                    {
                        inputFileStream.CopyTo(cryptoStream);
                    }
                }

        }

        

    }

    public void DecryptFile(string inputFile, string outputFile, byte[] key, byte[] iv)
    {
        using (SymmetricAlgorithm aes = Aes.Create())
        using (FileStream fileStream = new FileStream(inputFile, FileMode.Open))
        using (CryptoStream cryptoStream = new CryptoStream(fileStream, aes.CreateDecryptor(key, iv), CryptoStreamMode.Read))
        using (FileStream outputFileStream = new FileStream(outputFile, FileMode.Create))
        {
            cryptoStream.CopyTo(outputFileStream);
        }
    }
    
}