using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using Microcharts;
using SkiaSharp;

namespace CircleChartApp;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Item> Items { get; set; } = new();

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
        UpdateChart();
    }

    private void OnAdd(object sender, EventArgs e)
    {
        // Получение введенных данных
        string category = CategoryEntry.Text;
        string numberText = NumberEntry.Text;

        if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(numberText))
            return; // Игнорировать пустые значения

        if (double.TryParse(numberText, out double number))
        {
            // Добавление нового элемента
            Items.Add(new Item { Category = category, Number = number });
            // Очистка полей ввода
            CategoryEntry.Text = string.Empty;
            NumberEntry.Text = string.Empty;

            // Обновление диаграммы
            UpdateChart();
        }
    }

    private void UpdateChart()
    {
        // Создаем список сегментов для диаграммы
        var entries = new List<Microcharts.ChartEntry>();
        foreach (var item in Items)
        {
            entries.Add(new Microcharts.ChartEntry((float)item.Number)
            {
                Label = item.Category,
                ValueLabel = item.Number.ToString(),
                Color = SKColors.Purple // Можно выбрать разные цвета
            });
        }

        // Создаем круговую диаграмму
        var chart = new DonutChart { Entries = entries, HoleRadius = 0.6f };

        // Отображение диаграммы
        var chartView = new Microcharts.MicrochartsView { Chart = chart };
        ChartView.Content = chartView;
    }
}

public class Item
{
    public string Category { get; set; }
    public double Number { get; set; }
}


