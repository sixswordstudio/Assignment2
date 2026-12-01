// Assignment 3 - COSC 2100
// Amy Park
// Nov 28th 2026
// This is the parent class for CreateRule and DefaultRule.

namespace Assignment3
{
    // Abstract class that contains the properties that define all the rules that can be generated
    // Because Rule is an abstract class, the objects get created through its child class (DefaultRule)
    public abstract class Rule
    {
        // Properties that comprise a Rule

        // Seconds left
        public int TimeRemaining { get; set; }

        // The triggering condition
        public string Action { get; }
        
        // What the player has to do
        public string Consequence { get; }

        // Whether the rule is paused or not (default false)
        public bool IsDisabled { get; set; }

        // Default rules have no rating. CreateRule overrides this display text.
        public virtual string IntensityText
        {
            get { return "Intensity: unrated"; }
        }

        // 'Protected' allows the child class DefaultRule to call the abstract constructor
        protected Rule(int seconds, string action, string consequence)
        {
            // Error handling for each property - Because meow, and also because a child class allows users to input their own property values. Those will need validation.

            // Property 1: Time
            // A starting duration must be positive. A countdown reaching zero later is normal.
            if (seconds <= 0)
            {
                throw new InvalidRuleException("Time must be greater than zero.");
            }

            // Property 2: Action
            // If I were a fancy wizard I'd hold them to a style standard of some kind here. 

            if (string.IsNullOrWhiteSpace(action))
            {
                throw new InvalidRuleException("Enter an action.");
            }

            // Property 3: Consequences
            // TODO: Make it so that if user enters nothing, it takes from the default list.
            // It would also be nice if any user added consequences were appended to their lists for reuse.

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

        // ToString() is inherited from object. Overriding it lets me choose readable rule text
        // instead of the default type name; Rule does not need to be abstract to do this.
        // The main window's ListBox uses this text when displaying a rule object.
        // Putting the override in Rule lets DefaultRule and CreateRule inherit the same format.
        public override string ToString()
        {
            return $"{TimeRemaining}s: {Action} {Consequence}";
        }
    }
}
