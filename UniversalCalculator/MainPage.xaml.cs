using System;
using Windows.ApplicationModel.Core;
using Windows.Foundation;
using Windows.UI.Core;
using Windows.UI.Popups;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Calculator
{
	public sealed partial class MainPage : Page
	{
		// default var
		public static MainPage mainPage { get; set; }

		// default functions
		public MainPage()
		{
			InitializeComponent();

			mainPage = this;

			Window.Current.CoreWindow.CharacterReceived += keyPress;
		}

		// page functions
		private void pageLoaded(object sender, RoutedEventArgs e)
		{
			// window minimum size
			ApplicationView.GetForCurrentView().SetPreferredMinSize(new Size(256, 384));

			// enable title bar full customiztion
			CoreApplication.GetCurrentView().TitleBar.ExtendViewIntoTitleBar = true;
			// title bar customization
			ApplicationViewTitleBar titleBar = ApplicationView.GetForCurrentView().TitleBar;

			titleBar.ButtonBackgroundColor = Windows.UI.Colors.Transparent;
			titleBar.ButtonInactiveBackgroundColor = Windows.UI.Colors.Transparent;
			titleBar.ButtonInactiveForegroundColor = Windows.UI.Colors.White;
		}

		private void handleClearButtonClick(object sender, RoutedEventArgs e)
		{
			Utils.Utils.handleClearButtonClick();
		}

		private void handleEqualButtonClick(object sender, RoutedEventArgs e)
		{
			Utils.Utils.handleEqualButtonClick();
		}
		private void ExitButton_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Exit();
		}

		private async void keyPress(CoreWindow sender, CharacterReceivedEventArgs args)
		{
			// Process keyboard input only for Math Calculator
			if (MathCalculatorGrid.Visibility != Visibility.Visible)
			{
				return;
			}
			if ((args.KeyCode >= 48 && args.KeyCode <= 57) || (args.KeyCode >= 96 && args.KeyCode <= 105))
			{
				uint number;

				if (args.KeyCode >= 48 && args.KeyCode <= 57)
					number = args.KeyCode - 48;
				else
					number = args.KeyCode - 96;

				Utils.Utils.handleClick(number.ToString());
			}
			else if (args.KeyCode == 27)
			{
				Utils.Utils.handleClearButtonClick();
			}
			else if (args.KeyCode == 13)
			{
				Utils.Utils.handleEqualButtonClick();
			}
			else if (args.KeyCode == '/')
			{
				Utils.Utils.handleOperationClick("/");
			}
			else if (args.KeyCode == '*')
			{
				Utils.Utils.handleOperationClick("*");
			}
			else if (args.KeyCode == '+')
			{
				Utils.Utils.handleOperationClick("+");
			}
			else if (args.KeyCode == '-')
			{
				Utils.Utils.handleOperationClick("-");
			}
			else if (args.KeyCode == 8)
			{
				Utils.Utils.handleBackspace();
			}
		}

		// Open Mortgage Calculator
		private void OpenMortgageCalculator_Click(
			object sender, RoutedEventArgs e)
		{
			MainMenuGrid.Visibility = Visibility.Collapsed;
			MortgageCalculatorGrid.Visibility = Visibility.Visible;
		}

		// Calculate monthly mortgage repayment
		private void CalculateMortgage_Click(
			object sender, RoutedEventArgs e)
		{
			double loanAmount;
			double annualInterest;
			int loanYears;

			if (!double.TryParse(LoanAmountTextBox.Text,
				out loanAmount) ||
				double.IsNaN(loanAmount) ||
				double.IsInfinity(loanAmount) ||
				loanAmount <= 0)
			{
				MortgageResultTextBlock.Text =
					"Enter a valid loan amount.";
				return;
			}

			if (!double.TryParse(InterestRateTextBox.Text,
				out annualInterest) ||
				double.IsNaN(annualInterest) ||
				double.IsInfinity(annualInterest) ||
				annualInterest < 0 || annualInterest > 100)
			{
				MortgageResultTextBlock.Text =
					"Enter a valid interest rate.";
				return;
			}

			if (!int.TryParse(LoanTermTextBox.Text,
				out loanYears) ||
				loanYears <= 0 || loanYears > 50)
			{
				MortgageResultTextBlock.Text =
					"Enter a loan term from 1 to 50 years.";
				return;
			}

			double monthlyRate = annualInterest / 100 / 12;
			int numberOfPayments = loanYears * 12;
			double monthlyRepayment;

			if (monthlyRate == 0)
			{
				monthlyRepayment = loanAmount / numberOfPayments;
			}
			else
			{
				double factor = System.Math.Pow(
					1 + monthlyRate, numberOfPayments);

				monthlyRepayment =
					loanAmount * monthlyRate * factor /
					(factor - 1);
			}

			MortgageResultTextBlock.Text =
				monthlyRepayment.ToString("C2");
		}

		// Reset Mortgage Calculator
		private void ResetMortgage_Click(
			object sender, RoutedEventArgs e)
		{
			LoanAmountTextBox.Text = "";
			InterestRateTextBox.Text = "";
			LoanTermTextBox.Text = "";
			MortgageResultTextBlock.Text = "$0.00";
		}

		// Return to Main Menu
		private void BackToMenu_Click(
			object sender, RoutedEventArgs e)
		{
			MortgageCalculatorGrid.Visibility =
				Visibility.Collapsed;

			MainMenuGrid.Visibility =
				Visibility.Visible;
		}
		private void CurrencyCalculatorButton_Click(object sender, RoutedEventArgs e)
		{
			this.Frame.Navigate(typeof(CurrencyConverter));
		}

		// Open Units Converter
		private void UnitsConverterButton_Click(object sender, RoutedEventArgs e)
		{
			this.Frame.Navigate(typeof(UnitsConverterPage));
		}

		private async void TripCalculatorButton_Click(object sender, RoutedEventArgs e)
		{
			var dialog = new MessageDialog("Trip calculator C# code will be developed later.");
			await dialog.ShowAsync();
		}
	}
}
