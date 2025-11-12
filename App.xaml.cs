namespace MauiAppEventos;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

        // Esta é a alteração principal para a Agenda 15.
        // Em vez de carregar a 'MainPage' ou 'AppShell' padrão,
        // estamos a definir a nossa 'CadastroEventoPage' como a página inicial.
        //
        // Estamos a envolvê-la numa 'NavigationPage' para que a navegação
        // (Navigation.PushAsync e Navigation.PopAsync) funcione
        // entre a página de Cadastro e a de Resumo.
        MainPage = new NavigationPage(new Views.CadastroEventoPage());
	}
}