using Doubble.ViewModels;
namespace Doubble
{
    public partial class MainPage : ContentPage
    {
        private readonly MainPageVM mpVM = new();
        public MainPage()
        {
            InitializeComponent();
            BindingContext = mpVM;

        }
    }

}
