using Doubble.Models;
using Plugin.CloudFirestore;
namespace Doubble.ModelsLogic
{
    public class Games : GamesModel
    {
        public void AddGame()
        {
            IsBusy = true;
            currentGame = new(SelectedGameSize)
            {
                IsHostUser = true
            };
            currentGame.OnGameDeleted += OnGameDeleted;
            currentGame.SetDocument(OnComplete);
        }

        private void OnGameDeleted(object? sender, EventArgs e)
        {
            MainThread.InvokeOnMainThreadAsync(() =>
            {
                Toast.Make(Strings.GameDeleted, CommunityToolkit.Maui.Core.ToastDuration.Long, 14).Show();
            });
        }

        private void OnComplete(Task task)
        {
            IsBusy = false;
            OnGameAdded?.Invoke(this, currentGame!);
        }
        public Games()
        {

        }
        public override void AddSnapshotListener()
        {
            ilr = fbd.AddSnapshotListener(Keys.GamesCollection, OnChange!);
        }
        public override void RemoveSnapshotListener()
        {
            ilr?.Remove();
        }
        private void OnChange(IQuerySnapshot snapshot, Exception error)
        {
            fbd.GetDocumentsWhereEqualTo(Keys.GamesCollection, nameof(GameModel.IsFull), false, OnComplete);
        }

        private void OnComplete(IQuerySnapshot qs)
        {
            if (qs.Documents.Count() > 0)
            {
                IDocumentSnapshot ds = qs.Documents.FirstOrDefault()!;
                Game? game = ds.ToObject<Game>();
            }
            else
            {
                Game? game = ds.ToObject<Game>();
                GamesList.Add(game);
            }
            OnGamesChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
