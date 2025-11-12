using Doubble.ViewModels;
namespace Doubble.Views;

public partial class AuthPage : ContentPage
{
	public AuthPage()
	{
		InitializeComponent(); 
		BindingContext = new AuthVM();

    }
}