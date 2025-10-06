using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace ProjetES.Services
{
    public class Translate
    {
        private static Translate? _instance;
        //private Dictionary<string, Dictionary<string, string>> _translations;
        //private string _currentLanguage = "fr"; // Langue par défaut

        private Translate()
        {
        }

        public static Translate GetInstance()
        {
            return _instance ??= new Translate();
        }
        public JsonDocument LoadTranslationFile()
        {
            // Get the current directory of the application
            string currentDirectory = Directory.GetCurrentDirectory();
            // Path to the translations.json file
            string logpath = "Assets/translations.json";

            // Get the parent directories of the current directory to locate the file
            DirectoryInfo parent = Directory.GetParent(currentDirectory);
            DirectoryInfo parent2 = Directory.GetParent(parent.FullName);
            DirectoryInfo parent3 = Directory.GetParent(parent2.FullName);


            // Combine the parent directory path with the translations file path
            String combine = Path.Combine(parent3.FullName, logpath);

            // Read the content of the JSON translation file with UTF-8 encoding
            string json = File.ReadAllText(combine, Encoding.UTF8);

            // Parse the JSON content and return the document
            return JsonDocument.Parse(json);
        }


        public string GetTranslation(string language, string keyword)
        {
            // Load the translation file and retrieve the root element of the JSON
            JsonElement root = LoadTranslationFile().RootElement;

            // Get the translation data for the specific language
            JsonElement lan = root.GetProperty(language);

            // Return the translation corresponding to the keyword
            return lan.GetProperty(keyword).GetString();
        }
    }
}
