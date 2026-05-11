using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CurrencyConverter.Models;

namespace CurrencyConverter.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly HttpClient _httpClient = new();

        [ObservableProperty]
        private ObservableCollection<string> _availableCurrencies = new();

        [ObservableProperty]
        private string _baseCurrency = "USD";

        [ObservableProperty]
        private string _targetCurrency = "EUR";

        [ObservableProperty]
        private decimal _amount = 100;

        [ObservableProperty]
        private decimal _convertedAmount;

        [ObservableProperty]
        private string _resultText = string.Empty;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public MainViewModel()
        {
            // Set some popular default currencies
            AvailableCurrencies = new ObservableCollection<string>
            {
                "USD", "EUR", "RUB", "GBP", "JPY", "CNY", "CHF", "AUD", "CAD", "KZT"
            };
            
            // Execute the initial conversion
            ConvertCommand.Execute(null);
        }

        [RelayCommand]
        private async Task ConvertAsync()
        {
            if (string.IsNullOrWhiteSpace(BaseCurrency) || string.IsNullOrWhiteSpace(TargetCurrency))
                return;

            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var response = await _httpClient.GetAsync($"https://api.exchangerate-api.com/v4/latest/{BaseCurrency}");
                response.EnsureSuccessStatusCode();

                string responseBody = await response.Content.ReadAsStringAsync();
                
                var exchangeRates = Newtonsoft.Json.JsonConvert.DeserializeObject<ExchangeRates>(responseBody);
                
                if (exchangeRates != null && exchangeRates.Rates.TryGetValue(TargetCurrency, out decimal rate))
                {
                    ConvertedAmount = Math.Round(Amount * rate, 2);
                    ResultText = $"{Amount} {BaseCurrency} = {ConvertedAmount} {TargetCurrency}";
                    
                    // Update available currencies if the API returned more
                    var updatedCurrencies = exchangeRates.Rates.Keys.ToList();
                    foreach (var c in updatedCurrencies)
                    {
                        if (!AvailableCurrencies.Contains(c))
                        {
                            AvailableCurrencies.Add(c);
                        }
                    }
                }
                else
                {
                    ErrorMessage = $"Курс для валюты {TargetCurrency} не найден.";
                    ResultText = string.Empty;
                }
            }
            catch (HttpRequestException e)
            {
                ErrorMessage = $"Ошибка сети: {e.Message}";
                ResultText = string.Empty;
            }
            catch (Exception e)
            {
                ErrorMessage = $"Произошла ошибка: {e.Message}";
                ResultText = string.Empty;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
