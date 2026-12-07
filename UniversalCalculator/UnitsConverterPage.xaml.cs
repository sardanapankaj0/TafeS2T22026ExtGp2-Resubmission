using System;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Calculator
{
	/// <summary>
	/// Units Converter: converts Length, Weight and Temperature values.
	/// </summary>
	public sealed partial class UnitsConverterPage : Page
	{
		// How many metres are in one of each length unit
		private static readonly Dictionary<string, double> lengthToMetre = new Dictionary<string, double>
		{
			{ "Millimetre (mm)", 0.001 },
			{ "Centimetre (cm)", 0.01 },
			{ "Metre (m)", 1.0 },
			{ "Kilometre (km)", 1000.0 },
			{ "Inch (in)", 0.0254 },
			{ "Foot (ft)", 0.3048 },
			{ "Mile (mi)", 1609.344 }
		};

		// How many kilograms are in one of each weight unit
		private static readonly Dictionary<string, double> weightToKilogram = new Dictionary<string, double>
		{
			{ "Gram (g)", 0.001 },
			{ "Kilogram (kg)", 1.0 },
			{ "Tonne (t)", 1000.0 },
			{ "Ounce (oz)", 0.028349523125 },
			{ "Pound (lb)", 0.45359237 }
		};

		private static readonly string[] temperatureUnits =
		{
			"Celsius ( C)", "Fahrenheit ( F)", "Kelvin (K)"
		};

		public UnitsConverterPage()
		{
			this.InitializeComponent();

			categoryComboBox.Items.Add("Length");
			categoryComboBox.Items.Add("Weight");
			categoryComboBox.Items.Add("Temperature");
			categoryComboBox.SelectedIndex = 0;   // fills the unit lists
		}

		// Fill the From / To lists when the category changes
		private void categoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			fromComboBox.Items.Clear();
			toComboBox.Items.Clear();

			foreach (string unit in GetUnits(categoryComboBox.SelectedItem as string))
			{
				fromComboBox.Items.Add(unit);
				toComboBox.Items.Add(unit);
			}

			if (fromComboBox.Items.Count > 1)
			{
				fromComboBox.SelectedIndex = 0;
				toComboBox.SelectedIndex = 1;
			}
			resultTextBlock.Text = "";
		}

		private static IEnumerable<string> GetUnits(string category)
		{
			switch (category)
			{
				case "Length": return lengthToMetre.Keys;
				case "Weight": return weightToKilogram.Keys;
				case "Temperature": return temperatureUnits;
				default: return new string[0];
			}
		}

		private void convertButton_Click(object sender, RoutedEventArgs e)
		{
			double value;
			if (!double.TryParse(valueTextBox.Text, out value))
			{
				resultTextBlock.Text = "Please enter a valid number.";
				valueTextBox.Focus(FocusState.Programmatic);
				return;
			}

			string category = categoryComboBox.SelectedItem as string;
			string fromUnit = fromComboBox.SelectedItem as string;
			string toUnit = toComboBox.SelectedItem as string;

			double result = ConvertUnits(category, fromUnit, toUnit, value);

			resultTextBlock.Text = string.Format("{0} {1} = {2} {3}",
				value, fromUnit, Math.Round(result, 4), toUnit);
		}

		/// <summary>
		/// Converts a value from one unit to another and returns the result.
		/// Length and weight go through a base unit (metre / kilogram).
		/// Temperature goes through Celsius.
		/// </summary>
		public static double ConvertUnits(string category, string fromUnit, string toUnit, double value)
		{
			switch (category)
			{
				case "Length":
					return value * lengthToMetre[fromUnit] / lengthToMetre[toUnit];

				case "Weight":
					return value * weightToKilogram[fromUnit] / weightToKilogram[toUnit];

				case "Temperature":
					double celsius = ToCelsius(fromUnit, value);
					return FromCelsius(toUnit, celsius);

				default:
					throw new ArgumentException("Unknown category: " + category);
			}
		}

		private static double ToCelsius(string unit, double value)
		{
			if (unit.StartsWith("Fahrenheit")) return (value - 32) * 5.0 / 9.0;
			if (unit.StartsWith("Kelvin")) return value - 273.15;
			return value;   // already Celsius
		}

		private static double FromCelsius(string unit, double celsius)
		{
			if (unit.StartsWith("Fahrenheit")) return celsius * 9.0 / 5.0 + 32;
			if (unit.StartsWith("Kelvin")) return celsius + 273.15;
			return celsius;
		}

		private void clearButton_Click(object sender, RoutedEventArgs e)
		{
			valueTextBox.Text = "";
			resultTextBlock.Text = "";
		}

		// Go back to the main menu (if the app navigated here from it)
		private void backButton_Click(object sender, RoutedEventArgs e)
		{
			if (this.Frame != null && this.Frame.CanGoBack)
			{
				this.Frame.GoBack();
			}
		}
	}
}