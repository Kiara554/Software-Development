using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Logging;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjetES.Models;
using ProjetES.Services;

namespace ProjetES.ViewModels;

public partial class ExecuteSavePageViewModel : ViewModelBase
{
    private readonly Translate _translate;                      // Translation service instance
    private string _langue = "fr";                              // Current language (default: French)
    private readonly MainWindowViewModel _mainWindowViewModel;
    private AppOpen _appMonitor;
    private bool _selectAll;
    

    [ObservableProperty] private ObservableCollection<SaveItem> _savesItems = new(); // Liste observable des sauvegardes
    
    [ObservableProperty] private ObservableCollection<Save> _saves = new(); // Liste observable des sauvegardes

    // Translatable UI texts
    [ObservableProperty] private string _executeSaveButton;
    [ObservableProperty] private string _selectAllButton;
    [ObservableProperty] private string _loading;
    [ObservableProperty] private string _selectAllText;
    [ObservableProperty] private bool _isClientConnected;
    [ObservableProperty] private string _offlineStatus;
    [ObservableProperty] private string _onlineStatus;
    [ObservableProperty] private string _selectExtension;
    [ObservableProperty] private string _selectExportFormat;
    [ObservableProperty] private string _appOpenInfo;
    [ObservableProperty] private string _ipAdressClient;
    [ObservableProperty] private string _nameClient;
    
    [ObservableProperty] private bool _isDisable = false;




    

    
    List<Task> _savesTask = new();
    
    //[ObservableProperty]
    public ObservableCollection<Button> DynamicButtons { get; set; } = new ObservableCollection<Button>();

    //public string _extension = ".pdf";

    
    public ObservableCollection<ItemExtension> Extensions { get; } = new ObservableCollection<ItemExtension>
    {
        new ItemExtension { Name = " " },
        new ItemExtension { Name = ".pdf" },
        new ItemExtension { Name = ".png" },
        new ItemExtension { Name = ".html" }
    };
    
    
    public ObservableCollection<ItemExtension> ExportFormats { get; } = new ObservableCollection<ItemExtension>
    {
        new ItemExtension { Name = "json" },
        new ItemExtension { Name = "xml" }
    };
    
    public ItemExtension SelectedExtension { get; set; }
    public ItemExtension SelectedExportFormats { get; set; }
    
    

    ICommand Aq { get; }

    //[ObservableProperty] private Tuple<SaveItem, Save> _backup = new Tuple<SaveItem, Save>(_saves, _saveslist);
    public ExecuteSavePageViewModel(MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _translate = Translate.GetInstance();
        _langue = _mainWindowViewModel.Langue;              // Get the actuel language

        // Subscribe to the language change event
        _mainWindowViewModel.LanguageChanged += OnLanguageChanged;

        InitializeTranslations();
        UpdateSelectAllText();
        
        SelectedExtension = Extensions.FirstOrDefault();
        SelectedExportFormats = ExportFormats.FirstOrDefault(x => x.Name == "json");
        

        for (int i = 0; i < _mainWindowViewModel.listsave.Count; i++)
        {
            SaveItem s = new SaveItem(_mainWindowViewModel.listsave[i].getName());
            ICommand buttonCommand = new RelayCommand(() => OnButtonClicked(s.Name));
            ICommand buttonCommandStop = new RelayCommand(() => OnStopButtonClicked(s.Name));
            Console.WriteLine(i + "\\\\\\\\\\\\\\\\\\\\\\\\\\\\");
            s.GetButton().Command = buttonCommand;
            s.GetButtonStop().Command = buttonCommandStop;
            SavesItems.Add(s);
        }

        Task.Run(() =>
        {
            LaunchServer();
           
        });

        Task.Run(() =>
        {
            while (true)
            {
                _appMonitor = new AppOpen(new List<string> { "CalculatorApp", "WINWORD", "gnome-calculator" });
                if (_appMonitor.IsApplicationRunning())
                { IsDisable = true; }
                else
                { IsDisable = false; } } });

    }
    
    private void UpdateClientConnectionStatus(bool status)
    {
        Dispatcher.UIThread.InvokeAsync(() =>
        {
            IsClientConnected = status;

            // ✅ Notifie l'UI que ClientStatusText et ClientStatusColor ont changé
            OnPropertyChanged(nameof(ClientStatusText));
            OnPropertyChanged(nameof(ClientStatusColor));
        });
    }
    
    // Method to update translations when the language changes
    private void OnLanguageChanged()
    {
        _langue = _mainWindowViewModel.Langue;
        InitializeTranslations();
        UpdateSelectAllText();

    }

    // Initializes translations for UI elements
    private void InitializeTranslations()
    {
        ExecuteSaveButton = _translate.GetTranslation(_langue, "ExecuteSaveButton");
        SelectAllButton = _translate.GetTranslation(_langue, "SelectAll");
        Loading = _translate.GetTranslation(_langue, "Loading");
        OfflineStatus = _translate.GetTranslation(_langue, "OfflineStatus");
        OnlineStatus = _translate.GetTranslation(_langue, "OnlineStatus");
        SelectExtension = _translate.GetTranslation(_langue, "SelectExtension");
        SelectExportFormat = _translate.GetTranslation(_langue, "SelectExportFormat");
        AppOpenInfo = _translate.GetTranslation(_langue, "AppOpen");


        // ✅ Notifier l'UI que ClientStatusText et ClientStatusColor ont changé
        OnPropertyChanged(nameof(ClientStatusText));
        OnPropertyChanged(nameof(ClientStatusColor));

    }
    
    public string ClientStatusText => IsClientConnected ? "🟢"+OnlineStatus : "🔴"+OfflineStatus;
    public string ClientStatusColor => IsClientConnected ? "Green" : "Red";
    
    [RelayCommand]
    public async Task ExecuteSelected()
    {
        foreach (var save in SavesItems.Where(s => s.IsSelected))
        {
            Console.WriteLine($"Execute backup : {save.Name}");
            foreach (var save_bis in _mainWindowViewModel.listsave)
            {
                if (save_bis.getName() == save.Name)
                {
                    Saves.Add(save_bis);
                }
            }
        }
        
        foreach (var save in _saves)
        {
            if (save.getStrategy() is StrategySaveComplete strategy)
            {
                strategy.SetExtension(SelectedExtension.Name);
                strategy.SetExportFormat(SelectedExportFormats.Name);
            }
        }

        
        foreach (var save in _saves)
        {
            save.ConditionMet += OnConditionMet; // S'abonner à l'événement
            Task t = Task.Run(() => save.performSave());
            _savesTask.Add(t);
        }
        
        await Task.WhenAll(_savesTask);
        
        _savesTask.Clear();
        _saves.Clear();
        DynamicButtons.Clear();
        
        
    }
    
    
    private void OnButtonClicked(string name)
    {
        
        foreach (var save in _saves)
        {
            if (save.getName() == name && save.getStrategy() is StrategySaveComplete strategy)
            {
                strategy.NotifyButtonClicked();
                break;
            }

            if (save.getName() == name && save.getStrategy() is StrategySaveDiff strategy2)
            {
                strategy2.NotifyButtonClicked();
            }
        }

    }
    
    private void OnStopButtonClicked(string name)
    {
        
        foreach (var save in _saves)
        {
            if (save.getName() == name && save.getStrategy() is StrategySaveComplete strategy)
            {
                strategy.NotifyStop();
                break;
            }

            if (save.getName() == name && save.getStrategy() is StrategySaveDiff strategy2)
            {
                strategy2.NotifyStop();
            }
        }

    }

    public void OnConditionMet(long getTotalCurrentSize, long getTotalCurrentFiles,
        long GetTotalSize, long GetTotalFiles, string name, string filename)
    {
        foreach (var saveItem in SavesItems)
        {
            if (saveItem.Name == name)
            {
                double p = (double)getTotalCurrentFiles / GetTotalFiles * 100;
                saveItem.UpdateProgress(Math.Round(p, 2));
                saveItem.UpdateFileCopy(filename);
                break;
            }
        }
    }

    private void LaunchServer()
    {
        // 1. Create a socket that listens on a specific port.
        TcpListener listener = new TcpListener(IPAddress.Any, 5051); // Port 12345 is just an example.
        listener.Start();

     
        Console.WriteLine("Server started. Waiting for connections...");

        while (true)
        {

            // 2. Wait for a client to connect.
            TcpClient client = listener.AcceptTcpClient();
            Console.WriteLine("Client connected!");
            Console.WriteLine(client.Client.RemoteEndPoint);
            IpAdressClient = client.Client.RemoteEndPoint.ToString();
            
            IPEndPoint remoteIpEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
            IPAddress remoteIpAddress = remoteIpEndPoint.Address;
            IPHostEntry hostEntry = Dns.GetHostEntry(remoteIpAddress);
            Console.WriteLine(hostEntry.HostName);
            NameClient = hostEntry.HostName;

            // 3. Get the network stream to read and write data.
            NetworkStream stream = client.GetStream();
            
            bool connected = true;
            UpdateClientConnectionStatus(true); // Avant la connexion, "Online"

            while (connected)
            {
                
                // 4. Read data from the client.
                byte[] buffer = new byte[1024];
                try
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string data = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    Console.WriteLine("Received: " + data);

                    List<string> split = data.Split(" ").ToList();
                    
                    if (data == "ShowProgress")
                    {
                        string d = GetAllInformationsBackupProgress();
                        byte[] rB = Encoding.ASCII.GetBytes(d);
                        stream.Write(rB, 0, rB.Length);
                    } else if (split.Count == 2)
                    {
                        SaveItem foundSaveItem = SavesItems.FirstOrDefault(s => s.Name == split[0]);
                        Console.WriteLine(split[0]);
                        Console.WriteLine(split[1]);
                        if (foundSaveItem != null)
                        {
                            switch (split[1])
                            {
                                case "play":
                                case "pause":
                                    OnButtonClicked(foundSaveItem.Name);
                                    break;
                                case "stop":
                                    OnStopButtonClicked(foundSaveItem.Name);
                                    break;
                            }
                        }
                    }

                }
                catch (Exception e)
                {
                    connected = false;
                }
            }
            UpdateClientConnectionStatus(false); // Avant la connexion, "🔴 Offline"
            client.Close();
        }

        // 6. Close the connection.
        listener.Stop();
        Console.WriteLine("Server stopped.");
    }

    private string GetAllInformationsBackupProgress()
    {
        string result = "";
        for (int i = 0; i < SavesItems.Count; i++)
        {
            result = result + SavesItems[i].Name + "~" + SavesItems[i].Progress;
            if (i < SavesItems.Count - 1)
            {
                result += "&&&";
            }
        }
        return result;
    }

    private void UpdateSelectAllText()
    {
        SelectAllText = SelectAll
            ? _translate.GetTranslation(_langue, "DeselectAll")
            : _translate.GetTranslation(_langue, "SelectAll");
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
                foreach (var saveItem in _savesItems)
                {
                    saveItem.IsSelected = value;
                }
            }
        }
    }
    
}

public partial class SaveItem : ObservableObject
{
    [ObservableProperty] private string _name;
    [ObservableProperty] private bool _isSelected;
    [ObservableProperty] private double _progress;
    [ObservableProperty] private string _filenamecopy;
    [ObservableProperty] private Button _button;
    [ObservableProperty] private Button _buttonStop;

    public SaveItem(string name)
    {
        Name = name;
        IsSelected = false;
        
        _button = new Button();
        StackPanel stackPanel = new StackPanel();
        stackPanel.Orientation = Orientation.Horizontal;
        Image image = new Image();
        image.Width = 20;
        image.Height = 20;
        // Get the current directory where the program is running.
        string currentDirectory = Directory.GetCurrentDirectory();
        string logpath = "Assets/play.png";
        // Traverse up the directory tree to locate the desired folder (3 levels up in this case).
        DirectoryInfo parent = Directory.GetParent(currentDirectory);
        DirectoryInfo parent2 = Directory.GetParent(parent.FullName);
        DirectoryInfo parent3 = Directory.GetParent(parent2.FullName);
        String combine = Path.Combine(parent3.FullName, logpath);

        image.Source = new Bitmap(combine);
        stackPanel.Children.Add(image);
        //_button.Content = "PAUSE";
        _button.Content = stackPanel;
        
        
        _buttonStop = new Button();
        StackPanel stackPanel2 = new StackPanel();
        stackPanel2.Orientation = Orientation.Horizontal;
        Image image2 = new Image();
        image2.Width = 20;
        image2.Height = 20;
        // Get the current directory where the program is running.
        string currentDirectory2 = Directory.GetCurrentDirectory();
        string logpath2 = "Assets/stop.png";
        // Traverse up the directory tree to locate the desired folder (3 levels up in this case).
        DirectoryInfo parent4 = Directory.GetParent(currentDirectory);
        DirectoryInfo parent5 = Directory.GetParent(parent4.FullName);
        DirectoryInfo parent6 = Directory.GetParent(parent5.FullName);
        String combine2 = Path.Combine(parent6.FullName, logpath2);

        image2.Source = new Bitmap(combine2);
        stackPanel2.Children.Add(image2);
        //_button.Content = "PAUSE";
        _buttonStop.Content = stackPanel2;
        
    }

    public void UpdateProgress(double progress)
    {
        Progress = progress;
    }

    public void UpdateFileCopy(string filename)
    {
        Filenamecopy = filename;
    }

    public Button GetButton()
    {
        return _button;
    }

    public Button GetButtonStop()
    {
        return _buttonStop;
    }
    
}

public class ItemExtension : ObservableObject
{
    public string Name { get; set; }
}