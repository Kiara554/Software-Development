using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Mime;
using Avalonia;
using Avalonia.Controls;
using System.Threading.Tasks;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjetES.ViewModels;

namespace ProjetES.Models;

public class Save
{
    // Private fields for the save's name, source path, destination path, and backup strategy.
    private string _name;
    private string _pathSource;
    private string _pathDestination;
    private string _strategytype;
    private IStrategySave _strategy;
    
    //public event Action OnProgress;
    public event Action<long, long, long, long, string, string> ConditionMet; // Nouvel événement




    // Constructor to initialize a new Save instance with a name, source path, and destination path.
    public Save(string name, string pathSource, string pathDestination)
    {
        _name = name;
        _pathSource = pathSource;
        _pathDestination = pathDestination;
    }

    // Method to set the backup strategy (e.g., full, differential, or custom strategy).
    public void setStrategy(IStrategySave strategy)
    {
        _strategy = strategy;
        if (_strategy is StrategySaveComplete completeStrategy)
        {
            completeStrategy.ConditionMet += OnConditionMet; // S'abonner à l'événement
        } else if (_strategy is StrategySaveDiff completeStrategySaveDiff)
        {
            completeStrategySaveDiff.ConditionMet += OnConditionMet; // S'abonner à l'événement
        }
    }

    // Method to perform the backup operation based on the current strategy.
    public async Task performSave()
    {
        // If the backup strategy is 'differential', execute a differential backup.
        if (_strategy is StrategySaveDiff)
        {
            _strategy.executeSave(_pathSource, _pathDestination, _strategy.GetBackupPath());
        }
        // If the backup strategy is 'complete', execute a complete backup. 
        else if (_strategy is StrategySaveComplete)
        {
            
            _strategy.executeSave(_pathSource, _pathDestination);
        }
    }


    // Override ToString() method to return a string representation of the Save object.
    // This will return the save name, source path, and destination path.
    public string ToString()
    {
        return "Nom de la sauvegarde : " + _name + " - Source : " + _pathSource + " - Destination : " + _pathDestination + " - Stratégie : " + _strategytype; 
    }

    // Getter method to retrieve the name of the save.
    public string getName()
    {
        return _name;
    }

    // Getter methods for the source and destination paths.
    public string getPathSource() { return _pathSource; }
    public string getPathDestination() { return _pathDestination; }

    // Getter method for the strategy associated with the save.
    public IStrategySave getStrategy() { return _strategy; }
    
    private void OnConditionMet(long getTotalCurrentSize, long getTotalCurrentFiles,
    long GetTotalSize, long GetTotalFiles, string name, string filename)
    {
        // Ajoute ici le code que tu veux exécuter dans Save
        ConditionMet?.Invoke(getTotalCurrentSize, getTotalCurrentFiles, GetTotalSize, GetTotalFiles, _name, filename);
    }
    
    
}