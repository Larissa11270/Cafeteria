namespace cafeteria.Views;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

	private async void OnCardCafesTapped (object sander,TappedEventArgs e)
	{
		await Shell.Current.GoToAsync("//CafesQuentesPage");
	}

	private async void OnCardPromocoesTapped(object sander,TappedEventArgs e)
	{
		await Shell.Current.GoToAsync("//PromocoesPage");
	}

	private async void OnCardSobreTapped(object sander,TappedEventArgs e)
	{
		await Shell.Current.GoToAsync("//SobrePage");
	}
}