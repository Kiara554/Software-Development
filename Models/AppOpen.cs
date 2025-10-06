using System;
using System.Collections.Generic;
using ProjetES.ViewModels;

namespace ProjetES.Models;
using System.Diagnostics;
using ProjetES.Views;

public class AppOpen
{
    private List<string> _applicationsToMonitor;
    private MainWindowViewModel _mainWindowViewModel;                            // Instance of IView to retrieve the selected language
    // Constructor for AppOpen with List<string> and IView as parameters
    public AppOpen(List<string> applications)
    {
        _applicationsToMonitor = applications;
        //_mainWindowViewModel = mainWindowViewModel;                                // Initialize the IView instance
    }

    // Method to check if any monitored applications are currently running
    public bool IsApplicationRunning()
    {
        //Translate tr = Translate.GetInstance();     // Translation instance to retrieve localized text
       // string langue = _view.GetLanguage();        // Get the current language from the view

        // Display the translated message according to the selected language
        //Console.WriteLine(tr.GetTranslation(langue, "Checking_running_processes"));

        // Iterate through the monitored applications and check if they are running
        foreach (var app in _applicationsToMonitor)
        {
            var processes = Process.GetProcessesByName(app);
            if (processes.Length > 0)
            {
                //Console.WriteLine($"Application {app} {tr.GetTranslation(langue, "Stop_backup_app")}");
                return true;
            }
        }
        return false;
    }

    // Getter method to retrieve the view instance
    public MainWindowViewModel GetView()
    {
        return _mainWindowViewModel;
    }
}