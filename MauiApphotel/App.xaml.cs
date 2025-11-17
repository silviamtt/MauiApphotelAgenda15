using MauiApphotel.Models;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApphotel
{
    public partial class App : Application
    {
        public List<Quarto> lista_quartos = new List<Quarto>
        {
            new Quarto()
            {
                Descricao = "Quarto Standard",
                ValorDiariaAdulto = 100.0,
                ValorDiariaCrianca = 50.0
            },
            new Quarto()
            {
                Descricao = "Quarto Luxo",
                ValorDiariaAdulto = 200.0,
                ValorDiariaCrianca = 100.0
            },
            new Quarto()
            {
                Descricao = "Suíte Presidencial",
                ValorDiariaAdulto = 500.0,
                ValorDiariaCrianca = 250.0
            }
        };
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new NavigationPage(new Views.Contratacaodahospedagem()))
            {
                Width = 400,
                Height = 600,
            };

            return window;
        }
    }
}