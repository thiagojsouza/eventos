
// Projeto desenvolvido por Thiago Jesus — 2025

using ProjetoEventosMaui.Views;

namespace ProjetoEventosMaui;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new CadastroEventoPage());
    }
}
