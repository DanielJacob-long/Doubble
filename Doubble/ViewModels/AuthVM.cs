using Doubble.Models;
using Doubble.Views;
using System.Windows.Input;

namespace Doubble.ViewModels
{
    public partial class AuthVM : ObservableObject
    {
        public ICommand NevToLoginCommand => new Command(NavToLogin);

        public ICommand NevToRegisterCommand => new Command(NavToRegister);

        private void NavToRegister()
        {
            if (Application.Current != null)
                Application.Current.MainPage = new RegisterPage();
        }

        private void NavToLogin()
        {
            if (Application.Current != null)
                Application.Current.MainPage = new LoginPage();
        }
    }
}
