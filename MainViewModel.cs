using System.Collections.ObjectModel;
using System.Windows.Input;

namespace StickyNotes
{
    public class MainViewModel
    {
        public ObservableCollection<Note> Notes { get; set; }

        private string _newNoteText = "";
        public string NewNoteText
        {
            get { return _newNoteText; }
            set { _newNoteText = value; }
        }

        public Note SelectedNote { get; set; }

        public ICommand AddCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public MainViewModel()
        {
            // В C# 7.3 нужно явно указывать тип коллекции
            Notes = new ObservableCollection<Note>();

            AddCommand = new RelayCommand(AddNote, () => !string.IsNullOrWhiteSpace(NewNoteText));
            DeleteCommand = new RelayCommand(DeleteNote, () => SelectedNote != null);
        }

        private void AddNote()
        {
            Notes.Add(new Note { Text = NewNoteText });
            NewNoteText = "";
        }

        private void DeleteNote()
        {
            if (SelectedNote != null)
                Notes.Remove(SelectedNote);
        }
    }
}