using ProjetES.ViewModels;
using System.IO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Mime;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ProjetES.Models;

public class BackupJob
{

    public long CurrentFile;
    public long TotalFiles;
    public long TotalSize;
    public long CurrentSize;


    public BackupJob(string srcPath)
    {
        TotalFiles = GetNbElem(srcPath);
        TotalSize = GetSize(srcPath);
        CurrentFile = 0;
        CurrentSize = 0;
    }

    public BackupJob(string srcPath, string backupPath)
    {
        TotalFiles = GetNbElemDiff(srcPath, backupPath);
        TotalSize = GetSizeDiff(srcPath, backupPath);
        CurrentFile = 0;
        CurrentSize = 0;
    }

    public static long GetSize(string srcPath)
    {
        long size = 0;
        string[] filePaths = Directory.GetFiles(srcPath);

        foreach (string filePath in filePaths)
        {
            size += new FileInfo(filePath).Length;
        }

        string[] subdirPaths = Directory.GetDirectories(srcPath);

        foreach (string subdirPath in subdirPaths)
        {
            size += GetSize(subdirPath);
        }
        return size;

    }

    public static long GetSizeDiff(string srcPath, string backupPath)
    {
        long size = 0;
        DirectoryInfo dir = new DirectoryInfo(srcPath);

        //string[] filePaths = Directory.GetFiles(srcPath);
        FileInfo[] files = dir.GetFiles();
        

        foreach (FileInfo filePath in files)
        {
            Console.WriteLine(filePath.Name);
            if (!ComparerFichiers(filePath.FullName, Path.Combine(backupPath, filePath.Name)))
            {
                //size += new FileInfo(filePath).Length;  
                size += filePath.Length;
            }

        }

        string[] subdirPaths = Directory.GetDirectories(srcPath);
        string[] subdirPathsBackup = Directory.GetDirectories(backupPath);

        /*foreach (string subdirPath in subdirPaths)
        {
            size += GetSizeDiff(subdirPath, subdirPathsBackup);
        }*/

        for (int i = 0; i < subdirPaths.Length; i++)
        {
            size += GetSizeDiff(subdirPaths[i], subdirPathsBackup[i]);

        }
        
        return size;

    }
    

    public static long GetNbElem(string srcPath)
    {
        long nb = 0;
        string[] filePaths = Directory.GetFiles(srcPath);

        foreach (string filePath in filePaths)
        {
            nb += 1;
        }

        string[] subdirPaths = Directory.GetDirectories(srcPath);

        foreach (string subdirPath in subdirPaths)
        {
            nb += GetNbElem(subdirPath);
        }
        return nb;

    }

    public static long GetNbElemDiff(string srcPath, string backupPath)
    {
        long nb = 0;
        //string[] filePaths = Directory.GetFiles(srcPath);
        
        DirectoryInfo dir = new DirectoryInfo(srcPath);

        //string[] filePaths = Directory.GetFiles(srcPath);
        FileInfo[] files = dir.GetFiles();

        foreach (FileInfo filePath in files)
        {
            Console.WriteLine(filePath.Name);
            if (!ComparerFichiers(filePath.FullName, Path.Combine(backupPath, filePath.Name)))
            {
                //size += new FileInfo(filePath).Length;  
                nb += 1;
            }

        }

        string[] subdirPaths = Directory.GetDirectories(srcPath);
        string[] subdirPathsBackup = Directory.GetDirectories(backupPath);


        for (int i = 0; i < subdirPaths.Length; i++)
        {
            nb += GetNbElemDiff(subdirPaths[i], subdirPathsBackup[i]);

        }

        return nb;
    }


    // Method to see the progession during the backup
    public void UpdateProgress(string namefile)
    {
        string timestamp = DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss:ffff");

    }

    public void setCurrentFile(long CurFile) { CurrentFile = CurFile; }

    public void setCurrentSize(long CurSize) { CurrentSize = CurSize; }
    public long getTotalCurrentFiles() { return CurrentFile; }

    public long getTotalCurrentSize() { return CurrentSize; }

    public long GetTotalSize() { return TotalSize; }

    public long GetTotalFiles() { return TotalFiles; }

    public static String GetTimestamp(DateTime value)
    {
        return value.ToString("yyyy:MM:dd:HH:mm:ss:ffff");
    }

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
}
