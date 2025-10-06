using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProjetES.Services;

// The Log class implements a Singleton pattern to handle logging functionalities.
public class Log
{
    // Private static instance to ensure only one instance of Log exists.
    private static Log _instance;
    private readonly object _lock = new object();

    // Private constructor to prevent direct instantiation.
    public Log() { }

    // Public method to get the singleton instance of the Log class.
    public static Log GetInstance()
    {
        // If _instance is null (i.e., Log hasn't been created yet), create a new instance.
        if (_instance == null)
        {
            _instance = new Log();
        }
        return _instance;
    }


    // Method to write the journal entry to a log file.
    public async Task WriteLog(Dictionary<string, string> data, string format)
    {

        string pathFile = GetPathLog(format);

        string jsonString = "";
        if (format == "json")
        {
            // Serialize with formatting options
            var options = new JsonSerializerOptions { WriteIndented = true };
            jsonString = JsonSerializer.Serialize(data, options);
        } else if (format == "xml")
        {
            // Turn the dictionary into an XML document (message)
            XElement root = new XElement("data"); // The main box
            foreach (var pair in data)
            {
                root.Add(new XElement(pair.Key, pair.Value)); // Add smaller boxes inside
            }
            jsonString = root.ToString();
        }

        lock (_lock)
        {
            // Write the journal entry to the log file.
            // Using the StreamWriter to append the log data to the file.
            using (StreamWriter sw = new StreamWriter(pathFile, true))
            {
                // Convert the journal entry to a JSON string and write it to the file.
                sw.WriteLine(jsonString);
            }
        }

    }

    public string GetPathLog(string format)
    {
        // Get the current directory where the program is running.
        string currentDirectory = Directory.GetCurrentDirectory();

        string logpath = "";
        if (format == "json")
        {
            // Define the log file name.
            logpath = "Logs/log.json";
        } else if (format == "xml")
        {
            // Define the log file name.
            logpath = "Logs/log.xml";
        }

        // Traverse up the directory tree to locate the desired folder (3 levels up in this case).
        DirectoryInfo parent = Directory.GetParent(currentDirectory);
        DirectoryInfo parent2 = Directory.GetParent(parent.FullName);
        DirectoryInfo parent3 = Directory.GetParent(parent2.FullName);

        // Combine the path to the log file in the third-level parent directory.
        String combine = Path.Combine(parent3.FullName, logpath);

        return combine;

    }
    

}