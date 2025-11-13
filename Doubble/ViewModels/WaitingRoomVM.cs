using Doubble.Models;
using Doubble.ViewModels;
using Doubble.Views;
using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;


namespace Doubble.ViewModels
{
    public partial class WaitingRoomVM: ObservableObject
    {
        //private readonly Games games = new();
        //public ICommand AddGameCommand => new Command(AddGame);
        //public bool IsBusy => games.IsBusy;
        //public ObservableCollection<GameSize>? GameSizes { get => games.GameSizes; set => games.GameSizes = value; }
        //public GameSize SelectedGameSize { get => games.SelectedGameSize; set => games.SelectedGameSize = value; }
        //public ObservableCollection<Game>? GamesList => games.GamesList;
        //public Game? SelectedItem
        //{
        //    get => games.CurrentGame;

        //    set
        //    {
        //        if (value != null)
        //        {
        //            games.CurrentGame = value;
        //            MainThread.InvokeOnMainThreadAsync(() =>
        //            {
        //                Shell.Current.Navigation.PushAsync(new GamePage(value), true);
        //            });
        //        }
        //    }
        //}

        //private void AddGame()
        //{
        //    games.AddGame();
        //    OnPropertyChanged(nameof(IsBusy));
        //}

        ////public MainPageVM()
        ////{
        ////    games.OnGameAdded += OnGameAdded;
        ////    games.OnGamesChanged += OnGamesChanged;
        ////}

        //private void OnGamesChanged(object? sender, EventArgs e)
        //{
        //    OnPropertyChanged(nameof(GamesList));
        //}
    }
}
