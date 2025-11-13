using Doubble.Models;
using Doubble.ModelsLogic;
using System.Windows.Input;

namespace Doubble.ViewModels
{
    public partial class RegisterVM : ObservableObject
    {
        private readonly User user = new();
        public ICommand RegisterCommand { get; }
        public ICommand ToggleIsPasswordCommand { get; }
        public bool IsBusy { get; set; } = false;
        public string Name
        {
            get => user.Name;
            set
            {
                if (user.Name != value)
                {
                    user.Name = value;
                    (RegisterCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        public string UserName
        {
            get => user.UserName;
            set
            {
                if (user.UserName != value)
                {
                    user.UserName = value;
                    (RegisterCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        public string Email
        {
            get => user.Email;
            set
            {
                if (user.Email != value)
                {
                    user.Email = value;
                    (RegisterCommand as Command)?.ChangeCanExecute();
                }
            }
        }

        public string Password
        {
            get => user.Password;
            set
            {
                if (user.Password != value)
                {
                    user.Password = value;
                    OnPropertyChanged(nameof(Password));
                    (RegisterCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        private bool isPassword = true;
        public bool IsPassword
        {
            get => isPassword;
            set
            {
                if (isPassword == value) return;
                isPassword = value;
                OnPropertyChanged(nameof(IsPassword));
                OnPropertyChanged(nameof(EyeIconGlyph));
            }
        }

        public string EyeIconGlyph => IsPassword ? "\ue8f4" : "\ue8f5"; // 👁️ glyphs של visibility / visibility_off

        public RegisterVM()
        {
            RegisterCommand = new Command(Register, CanRegister);
            ToggleIsPasswordCommand = new Command(() => IsPassword = !IsPassword);
            user.OnAuthComplete += OnAuthComplete;
        }
        //public RegisterVM()
        //{
        //    ToggleIsPasswordCommand = new Command(() => IsPassword = !IsPassword);
        //}

        //public RegisterVM()
        //{
        //    RegisterCommand = new Command(Register, CanRegister);
        //    ToggleIsPasswordCommand = new Command(ToggleIsPassword);
        //    user.OnAuthComplete += OnAuthComplete;
        //}

        private bool CanRegister(object arg)
        {
            return user.IsValid();
        }

        private void Register(object obj)
        {
            user.Register();
        }

        private void OnAuthComplete(object? sender, EventArgs e)
        {
            if (Application.Current != null)
            {
                MainThread.InvokeOnMainThreadAsync(() =>
                {
                    Application.Current.MainPage = new AppShell();
                });
            }
        }

        private void ToggleIsPassword()
        {
            IsPassword = !IsPassword;
            OnPropertyChanged(nameof(IsPassword));
        }

    }
}
