using Doubble.ModelsLogic;

namespace Doubble.Models
{
    public abstract class UserModel
    {

        protected FbData fbd = new();
        public EventHandler? OnAuthComplete;
        public abstract string ReasonMsg(string msg);
        public bool IsRegistered => !string.IsNullOrWhiteSpace(Name);
        public string Name { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public abstract void Login();
        public abstract void Register();
        public abstract bool IsValid();
    }
}
