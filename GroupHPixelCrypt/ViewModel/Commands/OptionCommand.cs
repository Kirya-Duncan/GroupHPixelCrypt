using System;
using System.Windows.Input;

namespace GroupHPixelCrypt.ViewModel.Commands
{
    /// <summary>
    ///     option command for handling option selections
    /// </summary>
    public class OptionCommand : ICommand
    {
        #region Data members

        private readonly Action execute;

        #endregion

        #region Properties

        /// <summary>
        ///     property indicating if the embed option should be visible
        /// </summary>
        public bool EmbedShouldBeVisible { get; private set; }

        #endregion

        #region Constructors

        /// <summary>
        ///     option command to you when an option is selected
        /// </summary>
        /// <param name="toExecute">command on weather it executes</param>
        public OptionCommand(Action toExecute)
        {
            this.execute = toExecute;
        }

        #endregion

        #region Methods

        /// <summary>
        ///     the event for when the can execute changes
        /// </summary>
        public event EventHandler CanExecuteChanged;

        /// <summary>
        ///     if the command can execute
        /// </summary>
        /// <param name="parameter"> object to execute</param>
        /// <returns></returns>
        public bool CanExecute(object parameter)
        {
            return true;
        }

        /// <summary>
        ///     the object to execute
        /// </summary>
        /// <param name="parameter">the command to execute</param>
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