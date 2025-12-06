using System;
using System.Windows.Input;

namespace GroupHPixelCrypt.ViewModel.Commands
{
    public class OptionCommand : ICommand
    {
        public bool EmbedShouldBeVisible { get; private set; }

        private readonly Action execute;

        public event EventHandler CanExecuteChanged;

        public OptionCommand(Action toExecute)
        {
            this.execute = toExecute;
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            if (parameter is string strParameter)
            {
                this.EmbedShouldBeVisible = strParameter == "Embed";
            }

            this.execute();
        }
    }
}