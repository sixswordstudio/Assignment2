// Assignment 3 - COSC 2100
// Amy Park
// Nov 28th 2026
// This class file supports the user-inputtable rule window.

using System;
using System.Collections.Generic;
using System.Data;
using System.Formats.Asn1;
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

                CreatedRule = new CreateRule(time, action, consequence);
                // Closes the popup and reports successful submission.
                DialogResult = true;
                Close();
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
