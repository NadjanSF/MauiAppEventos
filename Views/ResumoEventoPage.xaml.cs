namespace MauiAppEventos.Views;

public partial class ResumoEventoPage : ContentPage
{
	public ResumoEventoPage()
	{
		InitializeComponent();

        // O BindingContext desta página é definido na página anterior
        // (CadastroEventoPage.xaml.cs) no momento da navegação.
        // O XAML desta página (ResumoEventoPage.xaml) vai
        // automaticamente ler os dados desse contexto.
    }

    // Evento do clique do botão "Voltar"
    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        // 'PopAsync' é o oposto de 'PushAsync'.
        // Ele remove a página atual da pilha e "volta"
        // para a página anterior (o formulário de cadastro).
        await Navigation.PopAsync();
    }
}