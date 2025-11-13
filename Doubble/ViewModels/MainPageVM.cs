using Doubble.Views;
using Doubble.Models;
using System.Windows.Input;

namespace Doubble.ViewModels
{
    public partial class MainPageVM
    {
        public ICommand NevToWaitingRoomCommand => new Command(NavToWaitingRoom);

        private void NavToWaitingRoom()
        {
            if (Application.Current != null)
                Application.Current.MainPage = new WaitingRoomPage();
        }
    }
}
