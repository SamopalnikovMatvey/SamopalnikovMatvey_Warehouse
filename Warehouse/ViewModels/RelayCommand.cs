using System;
using System.Windows.Input;

namespace Warehouse.ViewModels
{
    public class RelayCommand : ICommand
    {
        readonly Action _exec;
        readonly Func<bool> _can;

        public RelayCommand(Action exec, Func<bool> can = null)
        {
            _exec = exec;
            _can = can;
        }

        public bool CanExecute(object parameter) { return _can == null || _can(); }

        public void Execute(object parameter) { _exec(); }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
