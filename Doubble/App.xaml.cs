using Doubble.ModelsLogic;
using Doubble.Views;

namespace Doubble
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            //MainPage = new AppShell();
            //User user = new ();
            //Page page = user.IsRegistered ? new LoginPage() : new RegisterPage();
            Page page = new AuthPage();
            MainPage = page;
        }
    }
}
