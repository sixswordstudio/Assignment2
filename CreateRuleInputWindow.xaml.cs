// Assignment 3 - COSC 2100
// Amy Park
// Nov 28th 2026
// This class file supports the user-inputtable rule window.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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

            // Offer intensity levels 1-10 and start at 5.
            List<int> intensityLevels = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            IntensityInput.ItemsSource = intensityLevels;
            IntensityInput.SelectedIndex = 4;
        }
        // Once the window has loaded, place focus on the element with xname TimeInput.
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            TimeInput.Focus();
            TimeInput.SelectAll();
        }

        // Holds the finished rule for the main window to collect.
        // I need to review the exact syntax specifics of ? and "private set", but for now I am leaving it in because it's within my thin margin of slop tolerance. 
        public Rule? CreatedRule { get; private set; }

        // The event handler for submit button.
        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            try
            {   // Needs to try and parse the input as an int so that it rejects non-ints gracefully.
                if (!int.TryParse(TimeInput.Text, out int time))
                {
                    throw new InvalidRuleException("Enter a whole number for time.");
                }

                // Takes the Text from the form control with xname ActionInput
                string action = ActionInput.Text;
                // Takes the Text from the form control with xname ConsequenceInput
                string consequence = ConsequenceInput.Text;

                // Pass the selected intensity straight into the custom rule.
                if (IntensityInput.SelectedItem is not int intensity)
                {
                    throw new InvalidRuleException("Choose an intensity from 1 to 10.");
                }

                CreatedRule = new CreateRule(time, action, consequence, intensity);
                // Reports successful submission and closes the popup.
                DialogResult = true;
            }
            catch (InvalidRuleException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        // Handle the event of an input field getting keyboard focus
        private void Input_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is TextBox input)
            {
                // Select all the contents by default so the default text may be replaced.
                input.SelectAll();
            }
        }
    }
}
