using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Assignment3
{
    /// <summary>
    /// Interaction logic for CreateRuleInputWindow.xaml
    /// </summary>
    public partial class CreateRuleInputWindow : Window
    {
        public CreateRuleInputWindow()
        {
            InitializeComponent();
        }

        // Holds the finished rule for the main window to collect.
        public Rule? CreatedRule { get; private set; }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            try
            {   // Needs to try and parse the input as an int so that it rejects non-ints gracefully.
                if (!int.TryParse(TimeInput.Text, out int time))
                {
                    throw new InvalidRuleException("Enter a whole number for time.");
                }

                string action = ActionInput.Text;
                string consequence = ConsequenceInput.Text;

                CreatedRule = new CreateRule(time, action, consequence);

                // Closes the popup and reports successful submission.
                DialogResult = true;
            }
            catch (InvalidRuleException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
