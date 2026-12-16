using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;

namespace ECommerceRevenue.Mobile;

public partial class MainPage : ContentPage
{
    private const string ApiBase = "http://10.0.0.157:5088/api/analytics/";

    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(20)
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDashboard();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadDashboard();
    }

    private async Task LoadDashboard()
    {
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;
        StatusLabel.Text = "Loading data from server...";

        try
        {
            var summary = await Client.GetFromJsonAsync<Summary>(
                ApiBase + "summary", JsonOptions);

            if (summary is null)
                throw new Exception("The analytics API returned no summary data.");

            RevenueLabel.Text = Money(summary.TotalRevenue);
            ProfitLabel.Text = Money(summary.TotalProfit);
            SalesLabel.Text = summary.TotalSales.ToString("N0");
            UnitsLabel.Text = summary.TotalUnitsSold.ToString("N0");
            CustomersLabel.Text = summary.TotalCustomers.ToString("N0");
            ProductsLabel.Text = summary.TotalProducts.ToString("N0");
            StoresLabel.Text = summary.TotalStores.ToString("N0");

            var recentSales = await Client.GetFromJsonAsync<List<RecentSale>>(
                ApiBase + "recent-sales?count=10", JsonOptions);

            DisplayRecentSales(recentSales ?? new List<RecentSale>());

            StatusLabel.Text = "● Connected to E-Commerce API";
            StatusLabel.TextColor = Color.FromArgb("#176B45");
        }
        catch (Exception ex)
        {
            StatusLabel.Text = "Connection failed: " + ex.Message;
            StatusLabel.TextColor = Colors.Red;
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    private void DisplayRecentSales(List<RecentSale> sales)
    {
        RecentSalesList.Children.Clear();

        if (sales.Count == 0)
        {
            RecentSalesList.Children.Add(new Label
            {
                Text = "No sales transactions found.",
                TextColor = Color.FromArgb("#77877D")
            });
            return;
        }

        foreach (var sale in sales)
        {
            var details = new VerticalStackLayout
            {
                Spacing = 5,
                Children =
                {
                    new Label
                    {
                        Text = sale.ProductName ?? "Product",
                        FontSize = 15,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#173526")
                    },
                    new Label
                    {
                        Text = $"{sale.CustomerName}  •  {sale.Date}",
                        FontSize = 12,
                        TextColor = Color.FromArgb("#77877D")
                    },
                    new Label
                    {
                        Text = $"{sale.StoreName}  •  Quantity: {sale.QuantitySold}",
                        FontSize = 12,
                        TextColor = Color.FromArgb("#77877D")
                    },
                    new Grid
                    {
                        ColumnDefinitions =
                        {
                            new ColumnDefinition(GridLength.Star),
                            new ColumnDefinition(GridLength.Auto)
                        },
                        Children =
                        {
                            new Label
                            {
                                Text = $"Order #{sale.SalesKey}",
                                FontSize = 12,
                                TextColor = Color.FromArgb("#77877D")
                            },
                            new Label
                            {
                                Text = Money(sale.TotalRevenue),
                                FontSize = 14,
                                FontAttributes = FontAttributes.Bold,
                                TextColor = Color.FromArgb("#176B45"),
                                HorizontalOptions = LayoutOptions.End
                            }
                        }
                    }
                }
            };

            var card = new Border
            {
                Padding = 15,
                BackgroundColor = Colors.White,
                Stroke = Color.FromArgb("#E1EAE3"),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle
                {
                    CornerRadius = 13
                },
                Content = details
            };

            RecentSalesList.Children.Add(card);
        }
    }

    private static string Money(decimal amount)
    {
        return "₱" + amount.ToString("N2", CultureInfo.GetCultureInfo("en-PH"));
    }

    public class Summary
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalProfit { get; set; }
        public int TotalSales { get; set; }
        public int TotalUnitsSold { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalStores { get; set; }
        public decimal AvgOrderValue { get; set; }
    }

    public class RecentSale
    {
        public int SalesKey { get; set; }
        public string? Date { get; set; }
        public string? ProductName { get; set; }
        public string? CustomerName { get; set; }
        public string? StoreName { get; set; }
        public int QuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal Profit { get; set; }
    }
}