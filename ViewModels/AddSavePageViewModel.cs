using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjetES.Models;
using ProjetES.Services;

namespace ProjetES.ViewModels;

public partial class AddSavePageViewModel : ViewModelBase
{
    private readonly Translate _translate;                      // Translation service instance
    private string _langue = "fr";                              // Current language (default: French)

    private MainWindowViewModel _mainWindowViewModel;           // Reference to the main ViewModel

    //Save Details
    [ObservableProperty] private string _saveName = "";
    [ObservableProperty] private string _sourcePath = "";
    [ObservableProperty] private string _sourceCompletePath = "";

    [ObservableProperty] private string _destinationPath = "";

    //Save type
    [ObservableProperty] private bool _isCompleteBackup = true;
    [ObservableProperty] private bool _isDifferentialBackup = false;

    // Translatable UI texts
    [ObservableProperty] private string _addSavePageTitle;
    [ObservableProperty] private string _backupNameLabel;
    [ObservableProperty] private string _selectSourceButton;
    [ObservableProperty] private string _selectDestinationButton;
    [ObservableProperty] private string _sourcePathLabel;
    [ObservableProperty] private string _sourceCompletePathLabel;
    [ObservableProperty] private string _destinationPathLabel;
    [ObservableProperty] private string _backupStrategyLabel;
    [ObservableProperty] private string _completeBackupOption;
    [ObservableProperty] private string _differentialBackupOption;
    [ObservableProperty] private string _addSaveButton;

    // Commands to set Save Details
    public ICommand SelectSourceCommand { get; }
    
    public ICommand SelectCompleteSourceCommand { get; }

    public ICommand SelectDestinationCommand { get; }
    public ICommand AddSaveCommand { get; }
    
    public AddSavePageViewModel(MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _translate = Translate.GetInstance();
        _langue = _mainWindowViewModel.Langue;              // Get the actuel language

        // Subscribe to the language change event
        _mainWindowViewModel.LanguageChanged += OnLanguageChanged;

        InitializeTranslations();
        
        SelectSourceCommand = new AsyncRelayCommand(SelectSource);
        SelectCompleteSourceCommand = new AsyncRelayCommand(SelectCompleteSource);
        SelectDestinationCommand = new AsyncRelayCommand(SelectDestination);
        AddSaveCommand = new RelayCommand(AddSave);
        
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
        AddSavePageTitle = _translate.GetTranslation(_langue, "AddSavePageTitle");
        BackupNameLabel = _translate.GetTranslation(_langue, "BackupNameLabel");
        SelectSourceButton = _translate.GetTranslation(_langue, "SelectSourceButton");
        SelectDestinationButton = _translate.GetTranslation(_langue, "SelectDestinationButton");
        SourcePathLabel = _translate.GetTranslation(_langue, "SourcePathLabel");
        SourceCompletePathLabel = _translate.GetTranslation(_langue, "SourceCompletePathLabel");
        DestinationPathLabel = _translate.GetTranslation(_langue, "DestinationPathLabel");
        BackupStrategyLabel = _translate.GetTranslation(_langue, "BackupStrategyLabel");
        CompleteBackupOption = _translate.GetTranslation(_langue, "CompleteBackupOption");
        DifferentialBackupOption = _translate.GetTranslation(_langue, "DifferentialBackupOption");
        AddSaveButton = _translate.GetTranslation(_langue, "AddSaveButton");
    }

    // Opens a dialog to select the source folder
    private async Task SelectSource()
    {
        var dialog = new OpenFolderDialog { Title = "Sélectionner le dossier source" };
        var result = await dialog.ShowAsync(GetWindow());

        if (result != null)
        {
            SourcePath = result;
        }
    }
    
    private async Task SelectCompleteSource()
    {
        var dialog = new OpenFolderDialog { Title = "Sélectionner le dossier source de la dernière backup complète" };
        var result = await dialog.ShowAsync(GetWindow());

        if (result != null)
        {
            SourceCompletePath = result;
        }
    }

    // Opens a dialog to select the destination folder
    private async Task SelectDestination()
    {
        var dialog = new OpenFolderDialog { Title = "Sélectionner le dossier de destination" };
        var result = await dialog.ShowAsync(GetWindow());

        if (result != null)
        {
            DestinationPath = result;
        }
    }

    // Adds a new save operation with the selected parameters
    private void AddSave()
    {
        if (!string.IsNullOrEmpty(DestinationPath))
        {
            string backupType = IsCompleteBackup ? "Complète" : "Différentielle";
            string saveData = $"Sauvegarde '{SaveName}' - Type: {backupType}, Source: {SourcePath}, Destination: {DestinationPath}";

            Save save = new Save(SaveName, SourcePath, DestinationPath);
            
            //save.ConditionMet += OnConditionMet; // S'abonner à l'événement


            //save.Progress += OnRobotReady;
            //save.OnProgress += () => Console.WriteLine("Hello");    
            
            Console.WriteLine(IsCompleteBackup);
            
            if (IsCompleteBackup)
            {
                save.setStrategy(new StrategySaveComplete());       // Set complete strategy
                _mainWindowViewModel.listsave.Add(save);
            }

            else if (!IsCompleteBackup)
            {
                save.setStrategy(new StrategySaveDiff(SourceCompletePath)); // Set diff strategy
                _mainWindowViewModel.listsave.Add(save);
            }

            //_mainWindowViewModel.AddSave(saveData);
            
        }
    }


    // Retrieves the main application window
    private Window? GetWindow()
    {
        return Avalonia.Application.Current?.ApplicationLifetime switch
        {
            Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop => desktop.MainWindow,
            _ => null
        };
    }
    
    /*partial void OnIsCompleteBackupChanged(bool value)
    {
        if (value)
        {
            IsDifferentialBackup = false; // Désactiver l’autre option
        }
    }

    partial void OnIsDifferentialBackupChanged(bool value)
    {
        if (value)
        {
            IsCompleteBackup = false; // Désactiver l’autre option
        }
    }*/

    
    
}
