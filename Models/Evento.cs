using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiAppEventos.Models
{
    // Esta é a classe Model principal, conforme Requisito 1.
    // Ela armazena os dados do formulário e calcula as propriedades
    // de Duracao e CustoTotal.

    public class Evento
    {
        // Propriedades básicas do formulário
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; }
        public double CustoPorParticipante { get; set; }

        // --- REQUISITO 2: Cálculo com DateTime e TimeSpan ---

        // Propriedade calculada (somente leitura) para a Duração
        // Ela usa TimeSpan para obter o número de dias.
        public TimeSpan Duracao
        {
            get
            {
                // A subtração de duas DataTimes resulta em um TimeSpan
                // Usamos .Date para garantir que estamos comparando apenas os dias, sem as horas.
                TimeSpan duracao = DataTermino.Date - DataInicio.Date;
                return duracao;
            }
        }

        // --- REQUISITO 1: Cálculo do Custo Total ---

        // Propriedade calculada (somente leitura) para o Custo Total
        public double CustoTotal
        {
            get
            {
                return CustoPorParticipante * NumeroParticipantes;
            }
        }
    }
}