using Doubble.ViewModels;

namespace Doubble.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
        BindingContext = new LoginVM();
    }
}