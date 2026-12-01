// This is assignment 3 now
// Assignment 3 - COSC 2100
// Amy Park
// Nov 28th 2026
// This is about inheritance and exception handling and collections.
// "fulfilling a new set of requirements emphasizing use of collec ons (e.g. Lists), inheritance, and excep on handling. This is mostly re-organizing code using new ideas rather than adding a lot of new func onality."

// Several hours later, this has turned into like... "Auntie Amy's Deranged House Rules" kind of game night challenge tracker for couch co-op playing families.
// ** untested on any real children
using System.Data;
using System.Drawing;
using System.Text;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Assignment3
{
    public partial class Challenges : Window
    {
        private readonly Random random = new Random();

        // `times` contains available durations. Each rule receives one number from this list. 
        // When the window creates a rule, it passes one of these values into the constructor to represent time remaining to complete the challenge.
        private readonly List<int> times = new List<int> { 5, 10, 15 };

        // holds the challenges created as rule objects
        private readonly List<Rule> rules = new List<Rule>();
        private readonly List<string> actions = new List<string>
        {
            "You took back a move after realizing it was a bad one... ",
            "You challenged the rules of a game... ",
            "You start thinking about losing (everyone can tell)... ",
            "You took an unnecessarily long turn.... ",
            "Phone crimes committed... "
        };
        private readonly List<string> consequences = new List<string>
        {
            "do a forward roll onto upper back WITHOUT the top of head touching the ground. (Or, describe yourself in the third person doing the frontroll... in a british accent.)",
            "do a crab walk around the living room. Bonus points for style. (Or, sing the crab people song. I'm willing to bet that there is very little overlap in the venn diagram between [people who still have the knees to do a crab person walk] & [people who know the crab people song].)",
            "explain to an adult (without looking it up) what THE MINISTRY OF SILLY WALKS means to you. Explainations can be delivered with words, songs, or interpretive dance. Be free. (Or, listen to an adult explain it to you. Hey, this is a consequence after all!)",
            "You are now a lightning bolt... but remember... Lightning never strikes twice!!", // yes, this is a consequence, no, i will not be elaborating :) 
            "Ask your favourite AI assistant for a succinct retelling of Kafka's The Metamorphosis in the form of a teletubbies episode. Put the answer on speaker without pre-reading it."
            
        };

        public Challenges()
        {
            InitializeComponent();

            // Set the timer interval
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick; // Connects the timer’s event to the method
            timer.Start(); // Starting the timer once means your buttons can continue simply adding rules.

            // Refresh to show the initial count
            RefreshRules();
        }

        // Runs when the Roll button is clicked.
        private void RollRule_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Spin up an int variable called time,
                // assign it to the value of:
                // Selected random time from the list of times
                // (repeat for action and consequences)
                int time = times[random.Next(times.Count)];
                string action = actions[random.Next(actions.Count)];
                string consequence = consequences[random.Next(consequences.Count)];

                // Create one rule.
                DefaultRule rule = new DefaultRule(time, action, consequence);

                // Store that rule in the rules list then refresh the rules list.
                rules.Add(rule);
                RefreshRules();

            }
            catch (InvalidRuleException ex)

            {
                // Message handling is inherited from the base class, Exception :D 
                MessageBox.Show(ex.Message);
            }


        }

        // Runs when the Create button is clicked
        private void CreateRule_Click(object sender, RoutedEventArgs e)
        {
            // Creates the popup window for user input , sets the main window as the owner, and shows the dialog. 
            CreateRuleInputWindow inputWindow = new CreateRuleInputWindow();
            inputWindow.Owner = this;
            inputWindow.ShowDialog();

            // Continues here after the dialog closes.
            // True means Submit successfully created a Rule.
            {
                // If the user submitted a rule, add it to the list of rules.
                if (inputWindow.DialogResult == true && inputWindow.CreatedRule != null)
                {
                    rules.Add(inputWindow.CreatedRule);
                    RefreshRules();
                }

            }
        }

        // Rebuild the visible list from the stored rule objects.
        private void RefreshRules()
        {
            LiveChallenges.Items.Clear();

            foreach (Rule rule in rules)
            {
                LiveChallenges.Items.Add(rule);
            }

            SummaryTextBlock.Text = $"Active: {rules.Count} | Completed: {completedRules}";
        }

        // Timers

        // Advances only the first rule in the list.
        private void Timer_Tick(object? sender, EventArgs e)
        {
            // An empty list has no first rule to count down.
            if (rules.Count == 0)
            {
                return;
            }

            // Index zero is the first item in the list.
            Rule currentRule = rules[0];

            // A disabled first rule pauses the queue.
            if (currentRule.IsDisabled)
            {
                return;
            }

            // Decrease the remaining time by 1 second on refresh. This is the countdown.
            currentRule.TimeRemaining--;

            // Remove the finished rule and record its completion.
            if (currentRule.TimeRemaining <= 0)
            {
                rules.RemoveAt(0); // Clears the finished rule from the list. 
                completedRules++; // Increase the count of completed rules by 1. This tracks completed challenges.
            }

            RefreshRules();
        }

        // A DispatcherTimer is a WPF timer that raises a Tick event at a configured interval.
        // creates a timer object and stores a reference to it in a field named timer.
        private readonly DispatcherTimer timer = new DispatcherTimer();

        // Counts rules whose countdown has finished.
        private int completedRules = 0;


    }
}

