using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Egyszeru_Penzvalto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

		private const double EUR_HUF = 389.9;
		private const double USD_HUF = 330.9;
		private const double GBP_HUF = 446.3;
		public MainWindow()
        {
            InitializeComponent();
		}
		private void ValtasButton_Click(object sender, RoutedEventArgs e)
		{
			double osszeg = double.Parse(OsszegTextBox.Text);

			if (string.IsNullOrWhiteSpace(OsszegTextBox.Text))
			{
				MessageBox.Show("Kérem, adjon meg egy összeget!");
				return;
			}

			if (osszeg <= 0)
			{
				MessageBox.Show("Kérem, adjon meg egy pozitív összeget!");
				return;
			}

			if (ValutaComboBox.SelectedItem == null)
			{
				MessageBox.Show("Kérem, válasszon egy valutát!");
				return;
			}

			double eredmeny = 0;
			ComboBoxItem selectedItem = (ComboBoxItem)ValutaComboBox.SelectedItem;
			string valuta = selectedItem.Content.ToString();


			if (AtvaltasForditva.IsChecked == true)
			{


				switch(valuta)
				{
					case "EUR":
						eredmeny = osszeg * EUR_HUF;
						break;
					case "USD":
						eredmeny = osszeg * USD_HUF;
						break;
					case "GBP":
						eredmeny = osszeg * GBP_HUF;
						break;
				}
				EredmenyTextBlock.Text = $"{osszeg} {valuta} = {eredmeny:F2} HUF";
			}
			else
			{
				switch(valuta)
				{
					case "EUR":
						eredmeny = osszeg / EUR_HUF;
						break;
					case "USD":
						eredmeny = osszeg / USD_HUF;
						break;
					case "GBP":
						eredmeny = osszeg / GBP_HUF;
						break;
				}
				EredmenyTextBlock.Text = $"{osszeg} HUF = {eredmeny:F2} {valuta}";
			}
		}

		private void TorlesButton_Click(object sender, RoutedEventArgs e)
		{
			OsszegTextBox.Clear();
			EredmenyTextBlock.Text = "";
			ValutaComboBox.SelectedIndex = -1;
			AtvaltasForditva.IsChecked = false;
		}
	}
}