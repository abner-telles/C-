using System;
using System.Windows;

namespace WpfApp1
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			int n = input.LineCount;

			double somatoria_x = 0;
			double somatoria_quadrado_x = 0;

			double max = double.Parse(input.GetLineText(0));
			double min = double.Parse(input.GetLineText(0));

			for (int i = 0; i < n; i++)
			{
				double valor = double.Parse(input.GetLineText(i));

				somatoria_x += valor;
				somatoria_quadrado_x += valor * valor;

				if (valor > max)
					max = valor;

				if (valor < min)
					min = valor;
			}

			double media = somatoria_x / n;

			double varianca_amostral =
				(somatoria_quadrado_x - (somatoria_x * somatoria_x) / n) / (n - 1);

			double desvio_padrao = Math.Sqrt(varianca_amostral);

			resultados1.Content =
				"Quantidade de elementos: " + n.ToString();
			resultados2.Content =
				"Valor Mínimo: " + min.ToString("0.00");
			resultados3.Content =
				"Valor Máximo: " + max.ToString("0.00");
			resultados4.Content =
				"Média Aritmética: " + media.ToString("0.00");
			resultados5.Content =
				"Variância Amostral: " + varianca_amostral.ToString("0.00");
			resultados6.Content =
				"Desvio Padrão Amostral: " + desvio_padrao.ToString("0.00");
		}
	}
} 