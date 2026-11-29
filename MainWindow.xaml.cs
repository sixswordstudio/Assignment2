// This is assignment 3 now
// Assignment 3 - COSC 2100
// Amy Park
// Nov 28th 2026
// This is about inheritance and exception handling and collections.
// "fulfilling a new set of requirements emphasizing use of collec ons (e.g. Lists), inheritance, and excep on handling. This is mostly re-organizing code using new ideas rather than adding a lot of new func onality."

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
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private readonly List<string> actions = new List<string>
        {
            "If the Leafs give up the first goal",
            "If the Leafs take a penalty",
            "If the Leafs score on the power play",
            "If the Leafs blow a 2 goal lead",
            "If the Leafs blow a 3 goal lead",
            "If the Leafs win in overtime"
        };
        private readonly List<string> consequences = new List<string>
        {
            "say 'this is our year' with a straight face",
            "wear your Leafs jersey inside out on the Go Train back to Oshawa",
            "do jumping jacks during the American National Anthem",
            "text a habs fan 'I still belief'",
            "you are now the goal horn. sing us the song of your people",
            "you must become a true believer in the power of the amulet.",
            "write a letter of apology to Mats Sundin"
        };

        public Challenges()
        {
            InitializeComponent();

        }

    }
}

