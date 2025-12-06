using System;
using System.Windows.Input;

namespace GroupHPixelCrypt.ViewModel.Commands
{
    public class OptionCommand : ICommand
    {
        #region Data members

        private readonly Action execute;

        #endregion

        #region Properties

        public bool EmbedShouldBeVisible { get; private set; }

        #endregion

        #region Constructors

        public OptionCommand(Action toExecute)
        {
            this.execute = toExecute;
        }

        #endregion

        #region Methods

        public event EventHandler CanExecuteChanged;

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

        #endregion
    }
}