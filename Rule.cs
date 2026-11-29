using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    // Abstract class that contains the properties that define all the rules that can be generated
    // Because Rule is an abstract class, the objects get created through its child class (DefaultRule)
    public abstract class Rule
    {
        // Properties

        // Seconds left
        public int TimeRemaining { get; set; }

        // The triggering condition
        public string Action { get; }
        
        // What the player has to do
        public string Consequence { get; }

        // Whether the rule is paused or not (default false)
        public bool IsDisabled { get; set; }

        // 'Protected' allows the child class DefaultRule to call the abstract constructor
        protected Rule(int seconds, string action, string consequence)
        {
            // Error handling for each property - because I feel like matching each message to each property is thorough and considerate for the user's experience.

            // Property 1: Time
            if (seconds <= 0)
            {
                throw new InvalidRuleException("Time must be greater than zero.");
            }

            // Property 2: Action

            if (string.IsNullOrWhiteSpace(action))
            {
                throw new InvalidRuleException("Enter an action.");
            }


            // Property 3: Consequences

            if (string.IsNullOrWhiteSpace(consequence))
            {
                throw new InvalidRuleException("Enter a consequence.");
            }

            // This step is like plugging three cables between two machines (this class and MainWindoe.xaml.cs).
            // 'seconds' is the name of the slot in the rule parameter.
            // TimeRemaining is this code file's variable name for whatever int has been selected from the MainWindow.xaml.cs `times` array.
            // The fact that the data (the value of the reference variable) passes between these classes makes me think of this block as 'cables', as this isa port of connection for the transfer of data between "machines". Overexplaining in case it wasn't clear why my initial comment says this is like cables. 

            TimeRemaining = seconds;
            Action = action;
            Consequence = consequence;

        }

    }
}
