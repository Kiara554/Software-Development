using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjetES.Models;
using ProjetES.Services;
using Avalonia.Interactivity;
using System.Threading.Tasks;

namespace ProjetES.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    
    private readonly Translate _translate;                      // Translation service instance
    public string _langue = "fr";
    public string Langue => _langue;                            // Ensure that this property exists and is accessible in other pages           
    private MainWindowViewModel _mainWindowViewModel;

    // Lists to store data
    public ObservableCollection<string> listchar { get; } = new ObservableCollection<string>();
    public ObservableCollection<Save> listsave { get; } = new ObservableCollection<Save>();

    public event Action LanguageChanged;                        // Flag Language Modifications

    // UI(user interface) Properties
    [ObservableProperty] private ListItemTemplate? _selectedListItem;
    [ObservableProperty] private bool _isPaneOpen = true;       // Whether the navigation pane is open
    [ObservableProperty] private ViewModelBase _currentPage;    // Currently displayed page

    // Button positioning properties
    [ObservableProperty] private int _gridColumnFrench;
    [ObservableProperty] private int _gridRowFrench;
    [ObservableProperty] private int _gridColumnEnglish;
    [ObservableProperty] private int _gridRowEnglish;
    [ObservableProperty] private double _languageButtonWidth = 100; // Default button width

    // Translatable UI texts
    [ObservableProperty] private string _welcomeMessage;
    [ObservableProperty] private string _buttonFrench;
    [ObservableProperty] private string _buttonEnglish;
    [ObservableProperty] private string _memoryUse;


    // Get the memory
    [ObservableProperty] private string _memoryInMB;

    [ObservableProperty] string _currentTime;
    public ObservableCollection<(Type ViewModelType, string DisplayName)> Pages { get; }  // Liste des pages disponibles

    // Commands to switch languages
    public ICommand ChangeLanguageCommandFr { get; }
    public ICommand ChangeLanguageCommandEn { get; }


    public MainWindowViewModel()
    {
        _translate = Translate.GetInstance();
        _mainWindowViewModel = this;

        InitializeTranslations();
        
        Task.Run(async () => await UpdateTime());

        // Define available pages
        Pages = new ObservableCollection<(Type, string)>
        {
            (typeof(AddSavePageViewModel), "Ajouter Sauvegarde"),
            (typeof(DeleteSavePageViewModel), "Supprimer Sauvegarde"),
            (typeof(ShowAllSavePageViewModel), "Voir Toutes les Sauvegardes"),
            (typeof(ExecuteSavePageViewModel), "Exécuter Sauvegarde")
        };

        // Set the initial page
        CurrentPage = new AddSavePageViewModel(this);
        ChangeLanguageCommandFr = new RelayCommand(ChangeLanguageFr);
        ChangeLanguageCommandEn = new RelayCommand(ChangeLanguageEn);

        UpdateGridLayout(true);

        Task.Run(() =>
        {
            while (true)
            {
                GetPerform();

            }
        });
    }

    // Initializes translations for UI elements
    public void InitializeTranslations()
    {
        WelcomeMessage = _translate.GetTranslation(_langue, "WelcomeMessage");
        ButtonFrench = _translate.GetTranslation(_langue, "ButtonFrench");
        ButtonEnglish = _translate.GetTranslation(_langue, "ButtonEnglish");
        MemoryUse = _translate.GetTranslation(_langue, "Memory");
    }

    // Changes language to French and updates UI
    public void InitializePages()
    {
        Pages.Clear();
        Pages.Add((typeof(AddSavePageViewModel), _translate.GetTranslation(_langue, "AddSavePage")));
        Pages.Add((typeof(DeleteSavePageViewModel), _translate.GetTranslation(_langue, "DeleteSavePage")));
        Pages.Add((typeof(ShowAllSavePageViewModel), _translate.GetTranslation(_langue, "ShowAllSavePage")));
        Pages.Add((typeof(ExecuteSavePageViewModel), _translate.GetTranslation(_langue, "ExecuteSavePage")));
    }
    private async Task UpdateTime()
    {
        while (true)
        {
            CurrentTime = "\ud83d\udd52 " + DateTime.Now.ToString("HH:mm:ss"); // 🕒 Met à jour l'heure
            await Task.Delay(1000); // ⏳ Attend 1 seconde avant de recommencer
        }
    }
    // Changes language to English and updates UI
    public void ChangeLanguageFr()
    {
        _langue = "fr";
        ChangeLanguage("fr");
    }

    // Updates the language and refreshes translations
    public void ChangeLanguageEn()
    {
        _langue = "en";

        // force mise à jour interface utilisateur
        ChangeLanguage("en");
    }

    // Updates the language and refreshes translations
    public void ChangeLanguage(string language)
    {
        _langue = language;
        InitializeTranslations();
        InitializePages();
        
        InitializeMenuItems(); // ✅ Met à jour les labels des boutons et des pages
    

        // Notifie les autres ViewModels du changement de langue
        LanguageChanged?.Invoke();
    }


    // Handles navigation to a new page
    [RelayCommand]
    private void NavigateTo(Type viewModelType)
    {
        if (viewModelType != null)
        {
            CurrentPage = (ViewModelBase)Activator.CreateInstance(viewModelType, this)!;   // Dynamically create an instance of the selected ViewModel
        }
    }


    // Handles changes in the selected list item and updates the current page
    partial void OnSelectedListItemChanged(ListItemTemplate? value)
    {
        if (value is null) return;
        var instance = Activator.CreateInstance(value.ModelType, this);
        if (instance is null) return;
        CurrentPage = (ViewModelBase)instance;
    }

    // List of menu items with their corresponding icons and translation keys
    public ObservableCollection<ListItemTemplate> Items { get; } = new()
    {
    new ListItemTemplate(typeof(AddSavePageViewModel), "AddRegular", "AddSavePage", "fr"),
    new ListItemTemplate(typeof(DeleteSavePageViewModel), "DeleteRegular", "DeleteSavePage", "fr"),
    new ListItemTemplate(typeof(ShowAllSavePageViewModel), "EyeShowRegular", "ShowAllSavePage", "fr"),
    new ListItemTemplate(typeof(ExecuteSavePageViewModel), "PlayCircleRegular", "ExecuteSavePage", "fr"),
    };


    ///public ICommand TriggerPaneCommand => new RelayCommand(TriggerPane);

    // Toggles the navigation pane open/closed
    [RelayCommand]
    private void TriggerPane()
    {
        IsPaneOpen = !IsPaneOpen;
    }

    // Adjusts UI layout based on whether the navigation pane is open or closed
    partial void OnIsPaneOpenChanged(bool value)
    {
        UpdateGridLayout(value);
    }

    // Updates the button layout when the navigation pane state changes
    private void UpdateGridLayout(bool isPaneOpen)
    {
        if (isPaneOpen)
        {
            // Normal mode (default width)
            GridColumnFrench = 1;
            GridRowFrench = 0;
            GridColumnEnglish = 3;
            GridRowEnglish = 0;
            LanguageButtonWidth = 100;
        }
        else
        {
            // Compact mode (buttons stacked in a column, smaller width)
            GridColumnFrench = 0;
            GridRowFrench = 0;
            GridColumnEnglish = 0;
            GridRowEnglish = 1;
            LanguageButtonWidth = 35;
        }
    }
    
    public void InitializeMenuItems()
    {
        Items.Clear();
        Items.Add(new ListItemTemplate(typeof(AddSavePageViewModel), "AddRegular", "AddSavePage", _langue));
        Items.Add(new ListItemTemplate(typeof(DeleteSavePageViewModel), "DeleteRegular", "DeleteSavePage", _langue));
        Items.Add(new ListItemTemplate(typeof(ShowAllSavePageViewModel), "EyeShowRegular", "ShowAllSavePage", _langue));
        Items.Add(new ListItemTemplate(typeof(ExecuteSavePageViewModel), "PlayCircleRegular", "ExecuteSavePage", _langue));
    }


    private void GetPerform()
    {
        Process currentProcess = Process.GetCurrentProcess();

        // Convertir la mémoire en Mo
        MemoryInMB = (currentProcess.PrivateMemorySize64 / 1024 / 1024).ToString();

    }

}

public class ListItemTemplate
{

    private readonly Translate _translate = Translate.GetInstance();
    public ListItemTemplate(Type? type, string iconKey, string translationKey, string langue)
    {
        ModelType = type;
        Label = _translate.GetTranslation(langue, translationKey); // ✅ Traduction dynamique
        Application.Current!.TryFindResource(iconKey, out var res);
        ListItemIcon = (StreamGeometry)res!;
    }
    public string Label { get; private set; }
    public Type ModelType { get; }  
    public StreamGeometry ListItemIcon { get; }
    public void UpdateTranslation(string langue, string translationKey)
    {
        Label = _translate.GetTranslation(langue, translationKey);
    }
}



//// Represents a menu item (tab) with a translated label and an associated icon
//public class ListItemTemplate
//{
//    private readonly Translate _translate = Translate.GetInstance();

//    public ListItemTemplate(Type? type, string iconKey, string translationKey, string langue)
//    {
//        ModelType = type;
//        Label = _translate.GetTranslation(langue, translationKey);

//        Application.Current!.TryFindResource(iconKey, out var res);
//        ListItemIcon = (StreamGeometry)res!;
//    }

//    public string Label { get; private set; }                   // Displayed name of the menu item
//    public Type ModelType { get; }                              // Corresponding ViewModel type
//    public StreamGeometry ListItemIcon { get; }                 // Icon of the menu item

//    // Updates the label when the language changes
//    public void UpdateTranslation(string langue, string translationKey)
//    {
//        Label = _translate.GetTranslation(langue, translationKey);
//    }
//}
