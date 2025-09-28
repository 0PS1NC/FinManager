using Microcharts;
using Microcharts.Maui;
using Microsoft.Maui.Controls;
using SkiaSharp;
using System.Collections.ObjectModel;
using System.Linq;

namespace CircleChartApp;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Item> Items { get; } = new ObservableCollection<Item>();

    private readonly SKColor[] _chartColors =
    {
        SKColors.Purple, SKColors.Blue, SKColors.Green, SKColors.Orange,
        SKColors.Red, SKColors.Teal, SKColors.Pink, SKColors.Brown
    };

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
        UpdateChart();
    }

    private void OnAdd(object sender, EventArgs e)
    {
        var category = CategoryEntry?.Text?.Trim();
        var numberText = NumberEntry?.Text?.Trim();

        if (string.IsNullOrEmpty(category) ||
            !double.TryParse(numberText, out var number) ||
            number <= 0)
        {
            DisplayAlert("Error", "Please enter valid category and positive number", "OK");
            return;
        }

        Items.Add(new Item { Category = category, Number = number });

        if (CategoryEntry != null) CategoryEntry.Text = string.Empty;
        if (NumberEntry != null) NumberEntry.Text = string.Empty;

        CategoryEntry?.Focus();
        UpdateChart();
    }

    private async void OnClear(object sender, EventArgs e)
    {
        if (Items.Count == 0) return;

        if (await DisplayAlert("Confirm", "Clear all items?", "Yes", "No"))
        {
            Items.Clear();
            UpdateChart();
        }
    }

    private void UpdateChart()
    {
        if (ChartView == null) return;

        if (Items.Count == 0)
        {
            ChartView.Content = new Label
            {
                Text = "No data to display\nAdd items above",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                HorizontalTextAlignment = TextAlignment.Center
            };
            return;
        }

        var entries = Items.Select((item, index) => new ChartEntry((float)item.Number)
        {
            Label = item.Category,
            ValueLabel = item.Number.ToString("N2"),
            Color = _chartColors[index % _chartColors.Length],
            TextColor = SKColors.White,
            ValueLabelColor = SKColors.White
        }).ToList();

        var chart = new DonutChart
        {
            Entries = entries,
            HoleRadius = 0.6f,
            BackgroundColor = SKColors.Transparent
        };

        ChartView.Content = new ChartView { Chart = chart };
    }
}

public class Item
{
    public string Category { get; set; }
    public double Number { get; set; }
}