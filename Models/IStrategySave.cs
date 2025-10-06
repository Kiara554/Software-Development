using System.Threading.Tasks;

namespace ProjetES.Models;

// The IStrategySave interface defines the methods that any backup strategy must implement.
// It is used to provide different backup strategies (e.g., complete backup, incremental backup, etc.).
public interface IStrategySave
{
    // The executeSave method is responsible for executing the backup process.
    // It takes source and destination paths as parameters, and an optional backupPath.
    // The backupPath could be used for incremental or differential backups.
    //public void executeSave(string srcPath, string dstPath, string backupPath = null);
    public Task executeSave(string srcPath, string dstPath, string backupPath = null);

    // The CopyDirectory method is responsible for copying the entire directory from source to destination.
    // The recursive parameter determines if the copy operation should include subdirectories.
    public void CopyDirectory(string srcPath, string dstPath, bool recursive);
    //public Task CopyDirectory(string srcPath, string dstPath, bool recursive);

    // The GetBackupPath method returns the path to the backup location.
    // This could be useful for strategies that need to refer to a specific backup location.
    public string GetBackupPath();
    
}