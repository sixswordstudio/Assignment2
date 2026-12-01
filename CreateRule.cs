// Assignment 3 - COSC 2100
// Amy Park
// Nov 28th 2026
// This class inherits from Rule the same way that DefaultRule does, but the way the parameter values are passed in is different. In this class, the values are user-input through the added CreateRuleInputWindow.xaml and cs. 

namespace Assignment3
{
    // I'm excited to announce that this new class is another child of Rule, and therefore the parameters are verified through the exception handling in the Rule base class.
    // That is actually more useful for the CreateRule class because this one aims to allow the user to enter their own values rather than drawing from a list. 
    // It is supposed to look elegant (sparse) because the window is where we add the input control and read the user input. This is the logic core of the machine not the user interface.
    internal class CreateRule : Rule
    {
        public int SeverityLevel { get; }

        // Display exactly the intensity selected in the input window.
        public override string IntensityText
        {
            get { return $"Intensity: {SeverityLevel}/10"; }
        }

        public CreateRule(
            int seconds,
            string action,
            string consequence,
            int severityLevel)
            : base(seconds, action, consequence)
        {
            if (severityLevel < 1 || severityLevel > 10)
            {
                throw new InvalidRuleException("Intensity must be between 1 and 10.");
            }

            SeverityLevel = severityLevel;
        }
    }
}
