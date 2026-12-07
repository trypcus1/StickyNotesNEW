using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace StickyNotes
{
    public class Note : INotifyPropertyChanged
    {
        private string _text = "";
        public string Text
        {
            get { return _text; }
            set { _text = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(name));
        }
    }
}