using System;

namespace Warehouse.ViewModels
{
    public class InputViewModel : ViewModelBase
    {
        string _text;

        public InputViewModel(string prompt, string def = "")
        {
            Prompt = prompt;
            Text = def ?? "";
            OkCmd = new RelayCommand(() => { if (RequestClose != null) RequestClose(true); });
            CancelCmd = new RelayCommand(() => { if (RequestClose != null) RequestClose(false); });
        }

        public string Prompt { get; private set; }
        public string Text
        {
            get { return _text; }
            set { _text = value; OnProp(); }
        }

        public RelayCommand OkCmd { get; private set; }
        public RelayCommand CancelCmd { get; private set; }
        public event Action<bool> RequestClose;
    }
}
