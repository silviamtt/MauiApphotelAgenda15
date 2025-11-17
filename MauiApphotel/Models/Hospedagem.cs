using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApphotel.Models
{
    public class Hospedagem
    {
        public required Quarto QuartoSelecionado { get; set; }   
        public int QntAdultos { get; set; }
        public int QntCriancas { get; set; }
        public DateTime DataCheckIn { get; set; }
        public DateTime DataCheckOut { get; set; }

        public int Estadia
        {
            get => DataCheckOut.Subtract(DataCheckIn).Days;
        }

        public double CalcularValorTotal
        {
            get
            {
                double valorAdultos = QntAdultos * QuartoSelecionado.ValorDiariaAdulto * Estadia;
                double valorCriancas = QntCriancas * QuartoSelecionado.ValorDiariaCrianca * Estadia;

                double total = (valorAdultos + valorCriancas);
                return total;

            }
        }
    }
}
