using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.ApplicationSettings;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CalCertWinUI
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {

        public static MainWindow Instance { get; private set; }  

        public MainWindow()
        {
            this.InitializeComponent();
            Instance = this;
            NavView.SelectionChanged += NavView_SelectionChanged;
        }

        public void LoadFilesIntoNavigationView()
        {
            string folderPath = SharedFolderData.SelectedFolderPath;
            if (!string.IsNullOrEmpty(folderPath) && Directory.Exists(folderPath))
            {
                var existingCalReportsItem = new NavigationViewItem
                {
                    Content = "Existing Cal Reports",
                    Icon = new SymbolIcon(Symbol.Folder)
                };

                var files = Directory.GetFiles(folderPath, "*.fwc");
                foreach (var file in files)
                {
                    var fileName = Path.GetFileName(file);
                    var navItem = new NavigationViewItem
                    {
                        Content = fileName,
                        Tag = file,
                        Icon = new SymbolIcon(Symbol.Document)
                    };
                    existingCalReportsItem.MenuItems.Add(navItem);
                }

                NavView.MenuItems.Add(existingCalReportsItem);
            }
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            var selectedItem = (NavigationViewItem)args.SelectedItem;
            switch (selectedItem.Tag)
            {
                case "home":
                    ContentFrame.Navigate(typeof(HomePage));
                    break;
                case "scalecal":
                    ContentFrame.Navigate(typeof(ScaleCalPage)); 
                    break;
                case "settings":
                    ContentFrame.Navigate(typeof(SettingsPage));
                    break;
            }
        }
    }
}
