using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace VirusAntivirus
{
    class Program
    {
        // Simple hardcoded virus signatures (MD5 hashes)
        // These are examples. In a real app, these would be in a database.
        static Dictionary<string, string> VirusSignatures = new Dictionary<string, string>
        {
            { "44d88612fea8a8f36de82e1278abbb03", "EICAR-Test-File (Standard)" },
            { "fc47b0ce7b4c785870e02d05772de835", "EICAR-Test-File (Local)" },
            { "5eb63bbbe01eeed093cb22bb8f5acdc3", "Trojan.Generic.123" },
            { "9e107d9d372bb6826bd81d3542a419d6", "Worm.Explorer.A" }
        };

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   VirüsAntivirüs Uygulamasına Hoşgeldiniz");
            Console.WriteLine("========================================\n");

            while (true)
            {
                Console.WriteLine("1. Klasör Tara");
                Console.WriteLine("2. Çıkış");
                Console.Write("\nSeçiminiz: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Taranacak klasör yolunu girin: ");
                    string path = Console.ReadLine();

                    if (Directory.Exists(path))
                    {
                        ScanDirectory(path);
                    }
                    else
                    {
                        Console.WriteLine("Hata: Belirtilen klasör bulunamadı.");
                    }
                }
                else if (choice == "2")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim.");
                }
                Console.WriteLine("\n----------------------------------------\n");
            }
        }

        static void ScanDirectory(string directoryPath)
        {
            Console.WriteLine($"\nTarama başlatıldı: {directoryPath}");
            int scannedFiles = 0;
            int infectedFiles = 0;

            try
            {
                string[] files = Directory.GetFiles(directoryPath, "*.*", SearchOption.AllDirectories);
                foreach (string file in files)
                {
                    scannedFiles++;
                    string hash = GetMD5Hash(file);
                    
                    if (VirusSignatures.ContainsKey(hash))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[TEHLİKE] Virüs Tespit Edildi: {Path.GetFileName(file)} -> {VirusSignatures[hash]}");
                        Console.ResetColor();
                        infectedFiles++;
                    }
                    else
                    {
                        Console.WriteLine($"[TEMİZ] {Path.GetFileName(file)}");
                    }
                }

                Console.WriteLine($"\nTarama Tamamlandı.");
                Console.WriteLine($"Toplam Dosya: {scannedFiles}");
                Console.WriteLine($"Tespit Edilen Virüs: {infectedFiles}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata oluştu: {ex.Message}");
            }
        }

        static string GetMD5Hash(string filePath)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    byte[] hashBytes = md5.ComputeHash(stream);
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < hashBytes.Length; i++)
                    {
                        sb.Append(hashBytes[i].ToString("x2"));
                    }
                    return sb.ToString();
                }
            }
        }
    }
}
