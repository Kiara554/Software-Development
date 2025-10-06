using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjetES.Models;
using ProjetES.Services;


namespace ProjetES.ViewModels;

public partial class ShowAllSavePageViewModel : ViewModelBase
{
    private readonly Translate _translate;                      // Translation service instance
    private string _langue = "fr";                              // Current language (default: French)
    private readonly MainWindowViewModel _mainWindowViewModel;


    [ObservableProperty] private ObservableCollection<string> _saves = new(); // Initializes the collection

    // Translatable UI texts
    [ObservableProperty] private string _showAllSavePageTitle;

    public ShowAllSavePageViewModel(MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _translate = Translate.GetInstance();
        _langue = _mainWindowViewModel.Langue;                  // Get the current language

        // Subscribe to the language change event
        _mainWindowViewModel.LanguageChanged += OnLanguageChanged;

        InitializeTranslations();

        // Remplir la liste avec les sauvegardes existantes
        foreach (var save in _mainWindowViewModel.listsave)
        {
            Saves.Add(save.ToString());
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
        ShowAllSavePageTitle = _translate.GetTranslation(_langue, "ShowAllSavePageTitle");
    }
}