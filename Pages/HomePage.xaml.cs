using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Diagnostics;
using System.IO;
using Windows.Storage;
using Windows.Storage.AccessCache;
using Windows.Storage.Pickers;

namespace CalCertWinUI
{
    public sealed partial class HomePage : Page
    {
        private readonly CsvService _csvService;

        public HomePage()
        {
            this.InitializeComponent();
            this.NavigationCacheMode = NavigationCacheMode.Required;
            _csvService = new CsvService();
            var clientFilePath = Path.Combine(AppContext.BaseDirectory, "data", "Clients.csv");
            Debug.WriteLine($"File path: {clientFilePath}");
            if (File.Exists(clientFilePath))
            {
                var clientData = _csvService.LoadCsvData(clientFilePath);
                CmbClients.ItemsSource = clientData;
            }
            else
            {
                Debug.WriteLine("Not Found");
            }
        }

        private async void PickFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var senderButton = sender as Button;
            senderButton.IsEnabled = false;

            PickFolderOutputTextBlock.Text = "";

            FolderPicker openPicker = new FolderPicker();
            var window = App.m_window;
            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
            WinRT.Interop.InitializeWithWindow.Initialize(openPicker, hWnd);

            openPicker.SuggestedStartLocation = PickerLocationId.Desktop;
            openPicker.FileTypeFilter.Add("*");

            StorageFolder folder = await openPicker.PickSingleFolderAsync();
            if (folder != null)
            {
                StorageApplicationPermissions.FutureAccessList.AddOrReplace("PickedFolderToken", folder);
                PickFolderOutputTextBlock.Text = "Picked folder: " + folder.Path;
                SharedFolderData.SelectedFolderPath = folder.Path;
                MainWindow.Instance.LoadFilesIntoNavigationView();
            }
            else
            {
                PickFolderOutputTextBlock.Text = "Operation cancelled.";
            }

            senderButton.IsEnabled = true;
        }

        private void CmbClients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbClients.SelectedItem is CsvData selectedData)
            {
                TbClientDetails.Text = $"{selectedData.Column2}  {selectedData.Column3}";
            }
        }

        private async void BtnAddClient_Click(object sender, RoutedEventArgs e)
        {
            await AddClientDialog.ShowAsync();
        }

        private void AddClientDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            var newClient = new CsvData
            {
                Column1 = TbNewClientName.Text,
                Column2 = TbNewClientAddress1.Text,
                Column3 = TbNewClientAddress2.Text
            };

            var clientFilePath = Path.Combine(AppContext.BaseDirectory, "data", "Clients.csv");
            _csvService.AddCsvData(clientFilePath, newClient);

            var clients = _csvService.LoadCsvData(clientFilePath);
            CmbClients.ItemsSource = clients;
        }
    }
}