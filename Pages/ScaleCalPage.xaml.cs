using CalCertWinUI.Models;
using CalCertWinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel.VoiceCommands;
using Windows.Foundation;
using Windows.Foundation.Collections;

namespace CalCertWinUI
{
    public class ScaleCalViewModel
    {
        public ScaleDeviceType ScaleDeviceType { get; set; }
        public WeightUnits WeightUnits { get; set; }
        public NistClass NistClass { get; set; }
        public ObservableCollection<ScaleTestEntry> ScaleTestEntries { get; set; }

        public ScaleCalViewModel()
        {
            ScaleDeviceType = new ScaleDeviceType();
            WeightUnits = new WeightUnits();
            NistClass = new NistClass();
            ScaleTestEntries = new ObservableCollection<ScaleTestEntry>();

            // Initialize with 8 entries with null values
            for (int i = 0; i < 8; i++)
            {
                ScaleTestEntries.Add(new ScaleTestEntry { TestWeight = null, DeviceReading = null, Tolerance = null, Error = null, PassFail = null });
            }
        }
    }

    public sealed partial class ScaleCalPage : Page
    {
        private readonly NumberBoxService _numberBoxService;
        public string sClassID;

        public ScaleCalPage()
        {
            this.InitializeComponent();
            this.NavigationCacheMode = NavigationCacheMode.Required; 
            DataContext = new ScaleCalViewModel();
            _numberBoxService = new NumberBoxService();
            scaleTestTableView.ItemsSource = ((ScaleCalViewModel)DataContext).ScaleTestEntries;

            // Subscribe to PropertyChanged for existing entries
            foreach (var entry in ((ScaleCalViewModel)DataContext).ScaleTestEntries)
            {
                entry.PropertyChanged += Entry_PropertyChanged;
            }
        }

        private void testButton_Click(object sender, RoutedEventArgs e)
        {
            SetClass();
        }

        private void tbCapacity_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
            SetClass();
        }

        private void tbResolution_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
            SetClass();
            SetNumberBoxFormats(GetDecimalPlaces(tbResolution));
        }

        private int GetDecimalPlaces(NumberBox numberBox)
        {
            string valueString = numberBox.Value.ToString();
            int decimalPointIndex = valueString.IndexOf('.');

            if (decimalPointIndex == -1)
            {
                return 0;
            }

            return valueString.Length - decimalPointIndex - 1;
        }

        private void SetNumberBoxFormats(int fractionDigits)
        {
            _numberBoxService.SetNumberBoxFormat(fractionDigits, TbAfCenterWeight, TbAfC1Weight, TbAfC2Weight, TbAfC3Weight, TbAfC4Weight);
        }

        private void cbUnits_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SetClass();
        }

        private void SetClass()
        {
            if (tbCapacity.Value > 0 && tbResolution.Value > 0)
            {
                int counts = Convert.ToInt32(tbCapacity.Value / tbResolution.Value);
                double resolution = tbResolution.Value;
                if (cbUnits.Text == "kg" || cbUnits.Text == "g" || cbUnits.Text == "mg")
                {
                    resolution = ClassificationHelper.ConvertResolutionMetric(cbUnits.Text, tbResolution.Value);
                }
                else if (cbUnits.Text == "lb" || cbUnits.Text == "oz" || cbUnits.Text == "T")
                {
                    resolution = ClassificationHelper.ConvertResolutionUS(cbUnits.Text, tbResolution.Value);
                }
                bool isClass1 = ClassificationHelper.IsClass1(counts, resolution, cbUnits.Text);
                bool isClass2 = ClassificationHelper.IsClass2(counts, resolution, cbUnits.Text);
                bool isClass3 = ClassificationHelper.IsClass3(counts, resolution, cbUnits.Text);
                bool isClass3L = ClassificationHelper.IsClass3L(counts, resolution, cbUnits.Text);

                sClassID = ClassificationHelper.DetermineClassID(isClass1, isClass2, isClass3, isClass3L);
                cbNistClass.Text = sClassID;
            }
        }

        private void BtnDuplicateShiftTest_Click(object sender, RoutedEventArgs e)
        {
            // Add your logic here
        }

        private void Entry_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ScaleTestEntry.TestWeight) || e.PropertyName == nameof(ScaleTestEntry.DeviceReading))
            {
                var entry = sender as ScaleTestEntry;
                entry?.CalculateToleranceAndPassFail(cbNistClass.Text);
            }
        }

        private void AddRowButton_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = (ScaleCalViewModel)DataContext;
            var newEntry = new ScaleTestEntry();
            newEntry.PropertyChanged += Entry_PropertyChanged;
            viewModel.ScaleTestEntries.Add(newEntry);
        }

        private void scaleTestTableView_LostFocus(object sender, RoutedEventArgs e)
        {
            // Handle focus transition here
            var focusedElement = FocusManager.GetFocusedElement();
            if (focusedElement == null || focusedElement == sender)
            {
                // Set focus to another element if necessary
                tbIndMake.Focus(FocusState.Programmatic);
            }
        }

        private void ScrollViewer_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            // Check if the click is outside the TableView
            if (!(e.OriginalSource is FrameworkElement element && element.DataContext is ScaleTestEntry))
            {
                // Move focus to another element
                tbIndMake.Focus(FocusState.Programmatic);
            }
        }
    }
}
