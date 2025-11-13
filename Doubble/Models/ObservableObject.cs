using System.ComponentModel;
using System.Runtime.CompilerServices;
using Doubble.ViewModels;

namespace Doubble.Models
{
    public partial class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
