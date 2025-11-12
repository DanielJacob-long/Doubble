using Doubble.ViewModels;

namespace Doubble.Views;

public partial class RegisterPage : ContentPage
{
	public RegisterPage()
	{
		InitializeComponent();
        BindingContext = new RegisterVM();
    }
}