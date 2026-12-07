using System;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Calculator
{
	public sealed partial class CurrencyConverter : Page
	{
		// Exact conversion rates from Assignment Appendix
		private readonly Dictionary<string, double> conversionRates = new Dictionary<string, double>
		{
			{ "US Dollar->Euro", 0.85189982 },
			{ "US Dollar->British Pound", 0.72872436 },
			{ "US Dollar->Indian Rupee", 74.257327 },

			{ "Euro->US Dollar", 1.1739732 },
			{ "Euro->British Pound", 0.8556672 },
			{ "Euro->Indian Rupee", 87.00755 },

			{ "British Pound->US Dollar", 1.371907 },
			{ "British Pound->Euro", 1.1686692 },
			{ "British Pound->Indian Rupee", 101.68635 },

			{ "Indian Rupee->US Dollar", 0.011492628 },
			{ "Indian Rupee->Euro", 0.013492774 },
			{ "Indian Rupee->British Pound", 0.0098339397 }
		};

		public CurrencyConverter()
		{
			this.InitializeComponent();
		}

		private void ConvertButton_Click(object sender, RoutedEventArgs e)
		{
			if (double.TryParse(AmountTextBox.Text, out double amount) && amount >= 0)
			{
				string fromCurrency = (FromCurrencyComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
				string toCurrency = (ToCurrencyComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

				if (!string.IsNullOrEmpty(fromCurrency) && !string.IsNullOrEmpty(toCurrency))
				{
					if (fromCurrency == toCurrency)
					{
						ResultTextBlock.Text = $"{amount:F2} {fromCurrency} = {amount:F2} {toCurrency}";
						return;
					}

					string key = $"{fromCurrency}->{toCurrency}";
					if (conversionRates.TryGetValue(key, out double rate))
					{
						double convertedAmount = amount * rate;
						ResultTextBlock.Text = $"{amount:F2} {fromCurrency} = {convertedAmount:F2} {toCurrency}";
					}
				}
			}
			else
			{
				ResultTextBlock.Text = "Please enter a valid positive number.";
			}
		}

		private void ExitButton_Click(object sender, RoutedEventArgs e)
		{
			this.Frame.Navigate(typeof(MainPage));
		}
	}
}