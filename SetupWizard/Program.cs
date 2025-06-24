using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("==== Setup Wizard - Installation de DataExtract ====\n");

        try
        {
            string sourceDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            string targetDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                @"Autodesk\Navisworks Manage 2025\Plugins\DataExtract"
            );

            Console.WriteLine("Création du dossier cible...");
            Directory.CreateDirectory(targetDir);

            string[] filesToCopy = { "DataExtract.dll", "Newtonsoft.Json.dll" };

            foreach (var fileName in filesToCopy)
            {
                string sourcePath = Path.Combine(sourceDir, fileName);
                string destPath = Path.Combine(targetDir, fileName);

                if (!File.Exists(sourcePath))
                {
                    Console.WriteLine($"[ERREUR] Fichier introuvable : {fileName}");
                    continue;
                }

                Console.WriteLine($"Copie de {fileName}...");
                File.Copy(sourcePath, destPath, overwrite: true);
            }

            Console.WriteLine("\nInstallation terminée avec succès.");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"\n[ERREUR] Accès refusé : {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"\n[ERREUR] Problème de fichier : {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERREUR INCONNUE] : {ex.Message}");
        }

        Console.WriteLine("\nAppuyez sur une touche pour quitter...");
        Console.ReadKey();
    }
}