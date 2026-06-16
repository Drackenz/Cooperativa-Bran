using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;

namespace Cooperativa_Bran;

public partial class MainWindow : Window
{
    Dictionary<string, string> socios =
        new Dictionary<string, string>();

    Random rnd = new Random();

    bool actualizando = false;

    public MainWindow()
    {
        InitializeComponent();

        socios.Add("1001", "Juan Pérez");
        socios.Add("1002", "María López");
        socios.Add("1003", "Carlos Ramos");

        cbPlazo.SelectedIndex = 1;

        txtCodigo.LostFocus += BuscarSocio;

        slMonto.PropertyChanged += (_, __) =>
        {
            if (actualizando) return;

            actualizando = true;

            decimal monto =
                Redondear(
                (decimal)slMonto.Value);

            txtMonto.Text =
                monto.ToString();

            actualizando = false;

            Calcular();
        };

        txtMonto.LostFocus += CambiarMonto;

        cbPlazo.SelectionChanged += (_, __) =>
        {
            Calcular();
        };

        chkOtro.PropertyChanged += (_, e) =>
        {
            if (e.Property.Name == "IsChecked")
            {
                txtOtro.IsVisible =
                    chkOtro.IsChecked == true;
            }
        };

        btnEnviar.Click += Enviar;

        Calcular();
    }

    private void BuscarSocio(
        object sender,
        RoutedEventArgs e)
    {
        if (socios.ContainsKey(txtCodigo.Text))
        {
            txtNombre.Text =
                socios[txtCodigo.Text];
        }
        else
        {
            txtNombre.Text = "";
        }
    }

    private void CambiarMonto(
        object sender,
        RoutedEventArgs e)
    {
        if (actualizando)
            return;

        decimal monto;

        if (decimal.TryParse(
            txtMonto.Text,
            out monto))
        {
            monto = Redondear(monto);

            if (monto < 200)
                monto = 200;

            if (monto > 5000)
                monto = 5000;

            actualizando = true;

            txtMonto.Text =
                monto.ToString();

            slMonto.Value =
                (double)monto;

            actualizando = false;

            Calcular();
        }
    }

    private decimal Redondear(
        decimal monto)
    {
        return
        Math.Round(monto / 50) * 50;
    }

    private void Calcular()
    {
        decimal monto;

        if (!decimal.TryParse(
            txtMonto.Text,
            out monto))
            return;

        if (cbPlazo.SelectedItem == null)
            return;

        int meses =
            Convert.ToInt32(
            ((ComboBoxItem)
            cbPlazo.SelectedItem)
            .Content);

        double i = 0.12 / 12;

        double cuota =
        (double)monto *
        (
        i * Math.Pow(1 + i, meses)
        )
        /
        (
        Math.Pow(1 + i, meses) - 1
        );

        double total =
            cuota * meses;

        double interes =
            total - (double)monto;

        txtCuota.Text =
            "Cuota mensual: $" +
            cuota.ToString("N2");

        txtTotal.Text =
            "Total a pagar: $" +
            total.ToString("N2");

        txtIntereses.Text =
            "Intereses: $" +
            interes.ToString("N2");
    }

    private async void Enviar(
        object sender,
        RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(
            txtNombre.Text))
        {
            await Mensaje(
                "Socio inválido");
            return;
        }

        bool destino =
            chkInsumos.IsChecked == true ||
            chkGanado.IsChecked == true ||
            chkEquipo.IsChecked == true ||
            chkOtro.IsChecked == true;

        if (!destino)
        {
            await Mensaje(
                "Seleccione destino");
            return;
        }

        if (string.IsNullOrWhiteSpace(
            txtJustificacion.Text) ||
            txtJustificacion.Text.Length < 30)
        {
            await Mensaje(
                "La justificación debe tener al menos 30 caracteres");
            return;
        }

        if (swReglamento.IsChecked == false)
        {
            await Mensaje(
                "Debe aceptar el reglamento");
            return;
        }

        int numero =
            rnd.Next(100, 999);

        await Mensaje(
        $"Solicitud #SC-{numero} enviada para revisión");
    }

    private async System.Threading.Tasks.Task
        Mensaje(string texto)
    {
        Window w = new Window();

        w.Width = 320;
        w.Height = 180;

        w.Content =
            new TextBlock
            {
                Text = texto,
                Margin =
                new Avalonia.Thickness(20)
            };

        await w.ShowDialog(this);
    }
}