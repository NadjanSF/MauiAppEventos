using MauiAppEventos.Models; // Importa a nossa Model "Evento"

namespace MauiAppEventos.Views;

public partial class CadastroEventoPage : ContentPage
{
	public CadastroEventoPage()
	{
		InitializeComponent();

        // Definimos as datas mínimas para evitar que o utilizador
        // selecione um evento no passado ou uma data de término
        // anterior à data de início.
        dpInicio.MinimumDate = DateTime.Now;
        dpTermino.MinimumDate = dpInicio.Date;
    }

    // Evento que é disparado quando o utilizador muda a Data de Início
    private void OnDpInicioDateSelected(object sender, DateChangedEventArgs e)
    {
        // Atualiza a data mínima de término para ser igual ou maior que a de início
        dpTermino.MinimumDate = e.NewDate;
    }


    // Evento do clique do botão "Cadastrar Evento"
    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        try
        {
            // --- Validação dos Campos (como fizemos no AppHotel) ---

            if (string.IsNullOrWhiteSpace(entryNome.Text) ||
                string.IsNullOrWhiteSpace(entryLocal.Text) ||
                string.IsNullOrWhiteSpace(entryParticipantes.Text) ||
                string.IsNullOrWhiteSpace(entryCusto.Text))
            {
                await DisplayAlert("Erro", "Por favor, preencha todos os campos.", "OK");
                return;
            }

            if (dpTermino.Date < dpInicio.Date)
            {
                await DisplayAlert("Erro", "A data de término não pode ser anterior à data de início.", "OK");
                return;
            }

            // --- Criação do Objeto Evento (Requisito 1) ---

            // Aqui cria a instância da classe Evento e preenchemos
            // as suas propriedades com os valores lidos dos campos da tela.
            Evento novoEvento = new Evento
            {
                Nome = entryNome.Text,
                Local = entryLocal.Text,
                DataInicio = dpInicio.Date,
                DataTermino = dpTermino.Date,
                NumeroParticipantes = Convert.ToInt32(entryParticipantes.Text),
                CustoPorParticipante = Convert.ToDouble(entryCusto.Text)
            };


            // --- Navegação com BindingContext (Requisito 3) ---

            // Aqui navegamos para a página de Resumo.
            // O mais importante: estamos a passar o objeto 'novoEvento'
            // para o BindingContext da nova página.
            await Navigation.PushAsync(new ResumoEventoPage
            {
                BindingContext = novoEvento
            });
        }
        catch (Exception ex)
        {
            // Captura erros (ex: se o utilizador digitar "ABC" no campo de número)
            await DisplayAlert("Erro de Dados", $"Ocorreu um erro: {ex.Message}", "OK");
        }
    }
}