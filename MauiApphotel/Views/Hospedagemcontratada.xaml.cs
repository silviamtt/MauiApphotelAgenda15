using System.Threading.Tasks;

namespace MauiApphotel.Views;

public partial class Hospedagemcontratada : ContentPage
{
	public Hospedagemcontratada()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

}