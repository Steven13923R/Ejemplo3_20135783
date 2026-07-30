namespace Ejemplo3video032430744;

public partial class Ejemplo3 : ContentPage
{
	public Ejemplo3()
	{
		InitializeComponent();
	}

    private void Entry_TextChanged(object sender, TextChangedEventArgs e)
    {
        string pasado = e.OldTextValue;
        string nuevo = e.NewTextValue;
    }

    private void Entry_Completed(object sender, EventArgs e)
    {
        string text = ((Entry)sender).Text;
    }
}