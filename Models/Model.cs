using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Mime;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjetES.ViewModels;

namespace ProjetES.Models;

public class Model
{
    // Private list to store all the saves (backups).
    private List<Save> saves;

    // Constructor to initialize the saves list when a new Model is created.
    public Model()
    {
        saves = new List<Save>();
    }

    // Method to retrieve the list of all saves (backups).
    public List<Save> getSaves()
    {
        return saves;
    }

    // Method to add a new save (backup) to the list.
    public void AddSave(Save save)
    {
        saves.Add(save);
    }

    // Method to execute the save operation.
    // It calls the `performSave()` method on the Save object.
    public void executeSave(Save save)
    {
        save.performSave();
    }

}