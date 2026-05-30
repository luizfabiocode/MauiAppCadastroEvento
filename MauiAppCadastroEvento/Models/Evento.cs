using System;

namespace MauiAppCadastroEvento.Models
{
    public class Evento
    {
        
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public int NumeroParticipantes { get; set; }
        public string LocalEvento { get; set; }
        public decimal CustoPorParticipante { get; set; }


        public int CalcularDuracaoEmDias()
        {
            TimeSpan duracao = DataFim - DataInicio;

            return duracao.Days > 0 ? duracao.Days : 0;
        }


        public decimal CalcularCustoTotal()
        {
            return NumeroParticipantes * CustoPorParticipante;
        }
    }
}
