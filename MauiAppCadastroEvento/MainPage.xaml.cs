using System;
using System.Globalization;
using MauiAppCadastroEvento.Models;

namespace MauiAppCadastroEvento
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            CalcularEventoButton.Clicked += CalcularEventoButton_Clicked;
        }

        private async void CalcularEventoButton_Clicked(object? sender, EventArgs e)
        {
            // Captura os dados da tela
            string nome = NomeEntry.Text?.Trim() ?? "";
            string local = LocalEntry.Text?.Trim() ?? "";
            string participantesTexto = ParticipantesEntry.Text?.Trim() ?? "";
            string custoTexto = CustoEntry.Text?.Trim() ?? "";

            DateTime dataInicio = DataInicioPicker.Date ?? DateTime.Now;
            DateTime dataFim = DataFimPicker.Date ?? DateTime.Now;

            // Validação dos campos
            if (string.IsNullOrWhiteSpace(nome))
            {
                await DisplayAlert("Atenção", "Informe o nome do evento.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(local))
            {
                await DisplayAlert("Atenção", "Informe o local do evento.", "OK");
                return;
            }

            if (dataFim < dataInicio)
            {
                await DisplayAlert("Atenção", "A data final não pode ser menor que a data inicial.", "OK");
                return;
            }

            // Validação participantes
            if (!int.TryParse(participantesTexto, out int participantes) || participantes <= 0)
            {
                await DisplayAlert("Atenção", "Informe um número válido de participantes.", "OK");
                return;
            }

            // Validação custo
            if (!decimal.TryParse(custoTexto, NumberStyles.Any, new CultureInfo("pt-BR"), out decimal custo))
            {
                await DisplayAlert("Atenção", "Informe um custo válido.", "OK");
                return;
            }

            // Cria objeto Evento
            Evento evento = new Evento
            {
                Nome = nome,
                LocalEvento = local,
                DataInicio = dataInicio,
                DataFim = dataFim,
                NumeroParticipantes = participantes,
                CustoPorParticipante = custo
            };

            // Calcula valores
            int duracao = evento.CalcularDuracaoEmDias();
            decimal custoTotal = evento.CalcularCustoTotal();

            // Formatação em moeda brasileira
            string custoFormatado = custoTotal.ToString("C", new CultureInfo("pt-BR"));

            // Exibe resultado
            ResumoLabel.Text =
                $"Evento: {evento.Nome}\n" +
                $"Local: {evento.LocalEvento}\n" +
                $"Duração: {duracao} dias\n" +
                $"Participantes: {evento.NumeroParticipantes}\n" +
                $"Custo Total: {custoFormatado}";
        }
    }
}
