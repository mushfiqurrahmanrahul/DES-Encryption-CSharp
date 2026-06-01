using DESImplementation;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage:");
            Console.WriteLine("-g key.key");
            Console.WriteLine("-e key.key input.txt encrypted.bin");
            Console.WriteLine("-d key.key encrypted.bin output.txt");
            return;
        }

        switch (args[0])
        {
            case "-g":
            {
                byte[] key = DESService.GenerateKey();
                File.WriteAllBytes(args[1], key);

                Console.WriteLine("Key Generated");
                break;
            }

            case "-e":
            {
                byte[] key = File.ReadAllBytes(args[1]);
                byte[] data = File.ReadAllBytes(args[2]);

                byte[] encrypted =
                    DESService.Encrypt(data, key);

                File.WriteAllBytes(args[3], encrypted);

                Console.WriteLine("Encryption Complete");
                break;
            }

            case "-d":
            {
                byte[] key = File.ReadAllBytes(args[1]);
                byte[] data = File.ReadAllBytes(args[2]);

                byte[] decrypted =
                    DESService.Decrypt(data, key);

                File.WriteAllBytes(args[3], decrypted);

                Console.WriteLine("Decryption Complete");
                break;
            }
        }
    }
}