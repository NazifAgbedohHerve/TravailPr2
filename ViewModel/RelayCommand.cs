using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace TravailPr2.ViewModel
{
    public class RelayCommand : ICommand
    {
        // Déclarations des champs
        private readonly Action<Object> _executeAction;
        private readonly Predicate<Object> _canexecuteAction;

        // Constructeurs
        public RelayCommand(Action<Object> executeAction)
        {
            _executeAction = executeAction;
            _canexecuteAction = null;
        }

        public RelayCommand(Action<Object> executeAction, Predicate<Object> canExecuteAction)
        {
            _executeAction = executeAction;
            _canexecuteAction = canExecuteAction;

        }
        // Evenements
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        // Méthodes
        public bool CanExecute(object parameter)
        {
            return _canexecuteAction == null ? true : _canexecuteAction(parameter);

        }

        public void Execute(object parameter)
        {
            _executeAction(parameter);

        }


    }
}
