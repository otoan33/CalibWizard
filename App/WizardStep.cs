using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CalibWizard
{
    public class WizardStep : INotifyPropertyChanged
    {
        public int Number { get; init; }
        public string Title { get; init; } = "";
        public string Subtitle { get; init; } = "";
        public string Heading { get; init; } = "";
        public string Description { get; init; } = "";
        public bool IsLast { get; init; }

        private string _state = "Pending";
        /// <summary>Pending / Current / Done</summary>
        public string State
        {
            get => _state;
            set { _state = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
