using System.Text;
using System.Windows;
using System.Windows.Controls;
using System;
using System.Collections.ObjectModel;
using SummerExam.Models;
//author dylan glynn s00254978
//date 19/08/2025
//Wpf appplication for summer exam
namespace SummerExam
{
    public partial class MainWindow : Window
    {
        // All bikes and filtered bikes collections
        private ObservableCollection<Bike> allBikes = new ObservableCollection<Bike>();
        private ObservableCollection<Bike> filteredBikes = new ObservableCollection<Bike>();

        public MainWindow()
        {
            InitializeComponent(); 
            LoadBikes();
            lstbxBike.ItemsSource = filteredBikes;
            FilterBikes(); 
        }

        // Load all bike objects
        private void LoadBikes()
        {
            allBikes.Add(new MotorBike("Yamaha", "FZ", new DateTime(2020, 5, 10), new Engine(FuelType.Petrol, 150), 15, 180));
            allBikes.Add(new MotorBike("Harley-Davidson", "Iron 883", new DateTime(2021, 7, 15), new Engine(FuelType.Petrol, 100), 12, 160));
            allBikes.Add(new ElectricBike("Tesla", "Model S Electric Bike", new DateTime(2022, 3, 20), new Engine(FuelType.Electric, 50), 3, 80));
            allBikes.Add(new ElectricBike("Rad Power Bikes", "RadRover 6 Plus", new DateTime(2023, 2, 5), new Engine(FuelType.Electric, 60), 4, 90));
            allBikes.Add(new TraditionalBike("Schwinn", "Classic Cruiser", new DateTime(2019, 8, 12), new Engine(FuelType.Human, 0), true, true));
            allBikes.Add(new TraditionalBike("Trek", "Marlin 7", new DateTime(2020, 4, 10), new Engine(FuelType.Human, 0), false, true));
        }

       
        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            FilterBikes();
        }

        // Filter bikes 
        private void FilterBikes()
        {
            filteredBikes.Clear();
            if (BtnAll?.IsChecked == true)
            {
                foreach (var b in allBikes) filteredBikes.Add(b);
                ShowImage("All");
            }
            else if (BtnBike?.IsChecked == true)
            {
                foreach (var b in allBikes) if (b is MotorBike) filteredBikes.Add(b);
                ShowImage("MotorBike");
            }
            else if (BtnEbike?.IsChecked == true)
            {
                foreach (var b in allBikes) if (b is ElectricBike) filteredBikes.Add(b);
                ShowImage("EBike");
            }
            else if (btnTBike?.IsChecked == true)
            {
                foreach (var b in allBikes) if (b is TraditionalBike) filteredBikes.Add(b);
                ShowImage("TBike");
            }
            
            if (lstbxBike != null)
                lstbxBike.SelectedIndex = filteredBikes.Count > 0 ? 0 : -1;
        }

       
        private void lstbxBike_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstbxBike?.SelectedItem is Bike bike)
            {
                StckModel.Children.Clear();
                StckModel.Children.Add(new TextBlock { Text = $"Make: {bike.Make}", Margin = new Thickness(0, 0, 0, 5) });
                StckModel.Children.Add(new TextBlock { Text = $"Model: {bike.Model}", Margin = new Thickness(0, 0, 0, 5) });
                StckModel.Children.Add(new TextBlock { Text = $"Year: {bike.DateOfManufacture.Year}", Margin = new Thickness(0, 0, 0, 5) });
                StckModel.Children.Add(new TextBlock { Text = $"Fuel: {bike.Engine.Fuel}", Margin = new Thickness(0, 0, 0, 5) });
                StckModel.Children.Add(new TextBlock { Text = $"Horsepower: {bike.Engine.HorsePower}", Margin = new Thickness(0, 0, 0, 5) });

                if (bike is MotorBike mb)
                {
                    StckModel.Children.Add(new TextBlock { Text = $"Tank Capacity: {mb.TankCapacity} litres", Margin = new Thickness(0, 0, 0, 5) });
                    StckModel.Children.Add(new TextBlock { Text = $"Max Speed: {mb.MaxSpeed} kph", Margin = new Thickness(0, 0, 0, 5) });
                }
                else if (bike is ElectricBike eb)
                {
                    StckModel.Children.Add(new TextBlock { Text = $"Charge Time: {eb.ChargeTime} hours", Margin = new Thickness(0, 0, 0, 5) });
                    StckModel.Children.Add(new TextBlock { Text = $"Current Charge: {eb.CurrentCharge}%", Margin = new Thickness(0, 0, 0, 5) });
                }
                else if (bike is TraditionalBike tb)
                {
                    StckModel.Children.Add(new TextBlock { Text = $"Has Carrier: {(tb.HasCarrier ? "Yes" : "No")}", Margin = new Thickness(0, 0, 0, 5) });
                    StckModel.Children.Add(new TextBlock { Text = $"Has Bell: {(tb.HasBell ? "Yes" : "No")}", Margin = new Thickness(0, 0, 0, 5) }); 
                }
            }
            else
            {
                StckModel?.Children.Clear();
            }
        }

        // Show only the selected image
        private void ShowImage(string type)
        {
            try
            {
                if (ImgAll != null) ImgAll.Visibility = type == "All" ? Visibility.Visible : Visibility.Collapsed;
                if (ImgMotorBike != null) ImgMotorBike.Visibility = type == "MotorBike" ? Visibility.Visible : Visibility.Collapsed;
                if (ImgEBike != null) ImgEBike.Visibility = type == "EBike" ? Visibility.Visible : Visibility.Collapsed;
                if (ImgTBike != null) ImgTBike.Visibility = type == "TBike" ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error showing image: {ex.Message}");
            }
        }
    }
}