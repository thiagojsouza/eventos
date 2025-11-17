
// Projeto desenvolvido por Thiago Jesus — 2025

using ProjetoEventosMaui.Models;

namespace ProjetoEventosMaui.Views;

public partial class CadastroEventoPage : ContentPage
{
    public CadastroEventoPage()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Evento evento = new Evento
            {
                Nome = txtNome.Text,
                DataInicio = dtInicio.Date,
                DataFim = dtFim.Date,
                NumeroParticipantes = int.Parse(txtParticipantes.Text),
                Local = txtLocal.Text,
                CustoPorParticipante = double.Parse(txtCusto.Text)
            };

            await Navigation.PushAsync(new ResumoEventoPage
            {
                BindingContext = evento
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}
