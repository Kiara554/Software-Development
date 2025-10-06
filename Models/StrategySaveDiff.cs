using ProjetES.ViewModels;
using System.IO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Mime;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjetES.Services;

namespace ProjetES.Models;

public class StrategySaveDiff : IStrategySave
{
    // Variable to store the backup path
    private BackupJob _backupJob;
    private string _backupPath;
    private bool _isPaused = false;
    private bool _isStopped = false;
    private string _exportFormat = "";
    private AppOpen _appMonitor;
    public event Action OnButtonClicked;  // Événement déclenché par le ViewModel
    public event Action OnStopButtonClicked;  // Événement déclenché par le ViewModel
    public event Action<long, long, long, long, string, string> ConditionMet; // Nouvel événement

    // Constructor that accepts the path to the backup directory
    public StrategySaveDiff(string backupPath)
    {
        _backupPath = backupPath;
        _appMonitor = new AppOpen(new List<string> { "CalculatorApp", "WINWORD", "gnome-calculator" });
    }

    // Method to execute the save operation for differential backup
    public void executeSave(string srcPath, string dstPath)
    { return; }

    // Method to execute the save operation for differential backup with backup path
    public async Task executeSave(string srcPath, string dstPath, string backupPath)
    {
        _backupJob = new BackupJob(srcPath, backupPath);
        Console.WriteLine("backup job started");
        _isPaused = false;
        _isStopped = false;
        CopyDirectoryDiff(srcPath, dstPath, true, backupPath);
    }
    
    // Method to perform a differential backup by copying only the files that have changed
    public void CopyDirectoryDiff(string srcPath, string dstPath, bool recursive, string backupInitPath)
    {
        // Get information about the source directory
        var dir = new DirectoryInfo(srcPath);

        // Check if the source directory exists
        if (!dir.Exists)
            throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

        // Cache directories before we start copying
        DirectoryInfo[] dirs = dir.GetDirectories();

        // Create the destination directory
        Directory.CreateDirectory(dstPath);
        
        if (_appMonitor.IsApplicationRunning())
        { return; }
        // Get the files in the source directory and copy to the destination directory
        foreach (FileInfo file in dir.GetFiles())
        {

            //FileInfo newFile = new FileInfo(Path.Combine(backupInitPath, file.Name));
            string targetFilePath = Path.Combine(dstPath, file.Name);
            
            
            if (!ComparerFichiers(Path.Combine(srcPath, file.Name), Path.Combine(backupInitPath, file.Name)))
            {
                file.CopyTo(targetFilePath, true);
                _backupJob.setCurrentFile(_backupJob.getTotalCurrentFiles() + 1);
                _backupJob.setCurrentSize(_backupJob.getTotalCurrentSize() + file.Length);
                
                
                Dictionary<string, string> dict = new Dictionary<string, string>
                {
                    { "Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")},
                    { "SourceFilePath", file.FullName },
                    { "TargetFilePath", targetFilePath },
                    { "CurrentTotalSize", _backupJob.getTotalCurrentSize().ToString() },
                    { "TotalSize", _backupJob.GetTotalSize().ToString()},
                    { "CurrentTotalFile", _backupJob.getTotalCurrentFiles().ToString() },
                    { "TotalFile", _backupJob.GetTotalFiles().ToString()}
                };
                Log.GetInstance().WriteLog(dict, _exportFormat);
                ConditionMet?.Invoke(_backupJob.getTotalCurrentSize(), _backupJob.getTotalCurrentFiles(), _backupJob.GetTotalSize(), _backupJob.GetTotalFiles(), "", file.Name);
                Task.Delay(100).Wait();
            }
            
            if (_isPaused)
            {
                do
                {
                    Task.Delay(100).Wait();
                } while (_isPaused);
            } else if (_isStopped)
            {
                return;
            }
        }
        // If recursive and copying subdirectories, recursively call this method
        if (recursive)
        {
            foreach (DirectoryInfo subDir in dirs)
            {
                string newDestinationDir = Path.Combine(dstPath, subDir.Name);
                CopyDirectoryDiff(subDir.FullName, newDestinationDir, true, backupInitPath);
            }
        }    
    }


    // Method to perform a full copy of the directory (including subdirectories and files)
    public void CopyDirectory(string srcPath, string dstPath, bool recursive)
    { return; }


    // Method to compare two files to check if they are identical

    private static bool ComparerFichiers(string fichier1, string fichier2)
    {
        Console.WriteLine(fichier1 + " " + fichier2);
        if (!File.Exists(fichier1) || !File.Exists(fichier2))
        {
            return false;
        }
        if (new FileInfo(fichier1).Length != new FileInfo(fichier2).Length)
        {
            return false;
        }
        return true;
    }


    // Getter method to retrieve the backup path
    public string GetBackupPath() => _backupPath;
    
    public void NotifyButtonClicked()
    {
        Dictionary<string, string> dict = new Dictionary<string, string>
        {
            { "Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") },
            { "Action", _isPaused ? "Pause" : "Resume" },
        };
        Log.GetInstance().WriteLog(dict, _exportFormat);
        _isPaused = !_isPaused;
        OnButtonClicked?.Invoke();  // Informe que le bouton a été cliqué
    }

    public void NotifyStop()
    {
        Dictionary<string, string> dict = new Dictionary<string, string>
        {
            { "Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") },
            { "Action", "Stop" },
        };
        Log.GetInstance().WriteLog(dict, _exportFormat);
        _isStopped = !_isStopped;
        OnStopButtonClicked?.Invoke();  // Informe que le bouton a été cliqué
    }
}