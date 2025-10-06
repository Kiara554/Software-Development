using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjetES.Models;
using ProjetES.Services;

namespace ProjetES.ViewModels;

public partial class DeleteSavePageViewModel : ViewModelBase
{
    private readonly Translate _translate;                      // Translation service instance
    private string _langue = "fr";                              // Current language (default: French)
    private bool _selectAll;
    private readonly MainWindowViewModel _mainWindowViewModel;
    [ObservableProperty] private string _deleteResultMessage;


    [ObservableProperty] private ObservableCollection<Save> _saves = new(); // Initialize collection

    private ObservableCollection<Save> _listsaves;

    
    [ObservableProperty] private string _nameSaveToRemove;

    // Translatable UI texts
    [ObservableProperty] private string _deleteSavePageTitle;
    [ObservableProperty] private string _selectBackup;
    [ObservableProperty] private string _deleteSaveButton;
    [ObservableProperty] private ObservableCollection<RemoveItem> _removeItems = new();

    [ObservableProperty] private string _selectAllButton;
    public DeleteSavePageViewModel(MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _translate = Translate.GetInstance();
        _langue = _mainWindowViewModel.Langue;              // Get the actuel language

        // Subscribe to the language change event
        _mainWindowViewModel.LanguageChanged += OnLanguageChanged;

        InitializeTranslations();

        _saves = _mainWindowViewModel.listsave;
        

        // Remplir la liste avec les sauvegardes existantes
        foreach (var save in _saves)
        {
            RemoveItem rm=new RemoveItem(save.getName());
            RemoveItems.Add(rm);
        }
      

    }

    // Method to update translations when the language changes
    private void OnLanguageChanged()
    {
        _langue = _mainWindowViewModel.Langue;
        InitializeTranslations();
    }

    // Initializes translations for UI elements
    private void InitializeTranslations()
    {
        DeleteSavePageTitle = _translate.GetTranslation(_langue, "DeleteSavePageTitle");
        SelectAllButton = _translate.GetTranslation(_langue, "SelectAll");
        DeleteSaveButton = _translate.GetTranslation(_langue, "DeleteSaveButton");
    }

    [RelayCommand]
    public void DeleteSaveCommand()
    {
        
        List<string> listel = new List<string>();
        foreach (var save in RemoveItems.Where(s => s.IsSelected))
        {
            listel.Add(save.Name);
        }

        List<Save> l =  _saves.Where(s => listel.Contains(s.getName())).ToList();

        foreach(var item in l)
        {
            _saves.Remove(item);
        }
        if (l.Count > 0)
        {
            DeleteResultMessage = "La suppression a bien été effectuée.";
        }
        else
        {
            DeleteResultMessage = "Aucune sauvegarde n'a été sélectionnée";
        }
        listel.Clear();
        RemoveItems.Clear();
        
        foreach (var save in _saves)
        {
            RemoveItem rm = new RemoveItem(save.getName());
            RemoveItems.Add(rm);
        }
        
    }
    public bool SelectAll
    {
        get => _selectAll;
        set
        {
            if (_selectAll != value)
            {
                _selectAll = value;
                OnPropertyChanged();
                foreach (var removeItem in RemoveItems)
                {
                    removeItem.IsSelected = value;
                }
            }
        }
    }
}
public partial class RemoveItem : ObservableObject
{

    [ObservableProperty] private string _name;
    [ObservableProperty] private bool _isSelected;

    public RemoveItem(string name)
    {
        Name = name;
        IsSelected = false;
    }
}

