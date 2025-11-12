using Doubble.Models;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Plugin.CloudFirestore;

namespace Doubble.ModelsLogic
{
    partial class FbData : FbDataModel
    {
        
        public override async void CreateUserWithEmailAndPasswordAsync(string email, string password, string name, Action<System.Threading.Tasks.Task> OnComplete)
        {
            await facl.CreateUserWithEmailAndPasswordAsync(email, password, name).ContinueWith(OnComplete);
        }
        public override async void SignInWithEmailAndPasswordAsync(string email, string password, Action<System.Threading.Tasks.Task> OnComplete)
        {
            await facl.SignInWithEmailAndPasswordAsync(email, password).ContinueWith(OnComplete);
        }
        //public async void GetDocumentsWhereEqualTo(string collectonName, string fName, object fValue, Action<IQuerySnapshot> OnComplete)
        //{
        //    ICollectionReference cr = fdb.Collection(collectonName);
        //    IQuerySnapshot qs = await cr.WhereEqualsTo(fName, fValue).GetAsync();
        //    OnComplete(qs);
        //}
        public override string IdentifyFireBaseError(Task task)
        {
            string message = task!.Exception!.InnerException!.Message!;
            int reasonIndex = message.LastIndexOf("Reason:");
            if (reasonIndex >= 0)
            {
                message = message[(reasonIndex + "Reason: ".Length)..];
            }
            return message;
        }

    }
}