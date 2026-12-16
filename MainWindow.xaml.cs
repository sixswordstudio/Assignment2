// This is assignment 3 now
// Assignment 3 - COSC 2100
// Amy Park
// Nov 28th 2026
// This is about inheritance and exception handling and collections.
// "fulfilling a new set of requirements emphasizing use of collec ons (e.g. Lists), inheritance, and excep on handling. This is mostly re-organizing code using new ideas rather than adding a lot of new func onality."

// "Auntie Amy's Deranged House Rules": a Twilight movie-night challenge tracker.
using Microsoft.Win32;
using System.IO;
using System.Text.Json;
using System.Windows;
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
            "If Bella brushes her hair out of her face,",
            "If Edward stares intensely across a room,",
            "If Edward looks like he is holding his breath,",
            "If Bella bites her lip,",
            "If the camera lingers on a misty forest,",
            "If someone comments on the weather in Forks,",
            "If Charlie attempts an awkward parenting conversation,",
            "If Bella insists she is fine when she clearly is not,",
            "If Bella and Edward stare instead of finishing a conversation,",
            "If Edward appears somewhere without warning,",
            "If Bella investigates vampire lore,",
            "If Edward warns Bella that he is dangerous,",
            "If someone discusses the Cullen family's unusual diet,",
            "If the Cullens make an entrance like it is a fashion show,",
            "If Carlisle makes being a doctor look suspiciously effortless,",
            "If Alice seems to know what will happen before everyone else,",
            "If Jasper looks visibly uncomfortable,",
            "If Rosalie looks deeply unimpressed,",
            "If a baseball game becomes unnecessarily dramatic,",
            "If sunlight makes Edward sparkle,"
        };
        private readonly List<string> consequences = new List<string>
        {
            "take a small sip of your drink with your most mysterious expression.",
            "take a small sip, then announce whether you are Team Edward or Team Jacob.",
            "take a small sip as though your beverage is a closely guarded vampire secret.",
            "take a small sip, then give the room a deeply meaningful stare.",
            "take a small sip and review your drink like a very pretentious vampire.",
            "raise your glass in a solemn toast to Charlie's patience.",
            "raise your glass to the hardest-working blue filter in cinema.",
            "invent a vampire name for your drink and introduce it formally.",
            "hold your drink like a priceless family heirloom for the next scene.",
            "deliver a dramatic toast to the emotional support forests of Forks.",
            "take a small sip, then explain why your drink belongs on Team Alice.",
            "take a small sip while maintaining the expression of an unimpressed Rosalie.",
            "take a small sip, then describe the beverage using only weather metaphors.",
            "propose a ridiculous signature mocktail for the Cullen family.",
            "give your drink a tragic backstory in one sentence.",
            "pose with your drink as though you are on a Twilight movie poster.",
            "announce which character you would trust to choose the next movie-night snacks.",
            "make a very serious vampire baseball commentary about someone reaching for a drink.",
            "explain how you would hide your vampire identity at a family barbecue.",
            "offer an Oscar-worthy toast to everyone surviving another intensely awkward conversation."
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
            // If the user submitted a rule, add it to the list of rules.
            if (inputWindow.DialogResult == true && inputWindow.CreatedRule != null)
            {
                rules.Add(inputWindow.CreatedRule);
                RefreshRules();
            }
        }

        // Pauses or resumes the countdown without changing the rules.
        private void Pause_Click(object sender, RoutedEventArgs e)
        {
            if (timer.IsEnabled)
            {
                timer.Stop();
                PauseButton.Content = "Res_ume";
            }
            else
            {
                timer.Start();
                PauseButton.Content = "_Pause";
            }
        }

        // Save the whole queue, including the time left and whether the timer is paused.
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Save challenges",
                Filter = "Challenge files (*.json)|*.json|All files (*.*)|*.*",
                DefaultExt = ".json",
                AddExtension = true,
                FileName = "challenges.json"
            };

            // Cancel means we do not make or replace a file.
            if (dialog.ShowDialog(this) != true)
                return;

            try
            {
                ChallengeSaveData saved = new ChallengeSaveData
                {
                    Version = 1,
                    CompletedRules = completedRules,
                    IsPaused = !timer.IsEnabled,
                    Rules = new List<SavedRule>()
                };

                // Rule is abstract, so remember which child class each object came from.
                foreach (Rule rule in rules)
                {
                    saved.Rules.Add(new SavedRule
                    {
                        Kind = rule is CreateRule ? "custom" : "default",
                        TimeRemaining = rule.TimeRemaining,
                        Action = rule.Action,
                        Consequence = rule.Consequence,
                        IsDisabled = rule.IsDisabled,
                        SeverityLevel = (rule as CreateRule)?.SeverityLevel
                    });
                }

                // JSON turns the saved data into text that can live in the chosen file.
                string json = JsonSerializer.Serialize(saved, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dialog.FileName, json);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Could not save challenges");
            }
        }

        // Put a saved queue back into the app, including custom intensity and completed count.
        private void Load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Load challenges",
                Filter = "Challenge files (*.json)|*.json|All files (*.*)|*.*",
                DefaultExt = ".json",
                CheckFileExists = true
            };

            if (dialog.ShowDialog(this) != true)
                return;

            try
            {
                string json = File.ReadAllText(dialog.FileName);
                ChallengeSaveData? saved = JsonSerializer.Deserialize<ChallengeSaveData>(json);

                if (saved == null || saved.Version != 1 || saved.CompletedRules < 0 || saved.Rules == null)
                    throw new InvalidDataException("This is not a valid challenge save file.");

                // Build a separate list first. A broken file should not erase the current challenges.
                List<Rule> loadedRules = new List<Rule>();
                foreach (SavedRule item in saved.Rules)
                {
                    if (item == null || item.TimeRemaining <= 0)
                        throw new InvalidDataException("A saved challenge has invalid time remaining.");

                    Rule rule = item.Kind switch
                    {
                        "default" => new DefaultRule(item.TimeRemaining, item.Action, item.Consequence),
                        "custom" when item.SeverityLevel is int severity =>
                            new CreateRule(item.TimeRemaining, item.Action, item.Consequence, severity),
                        _ => throw new InvalidDataException("A saved challenge has an unknown rule type.")
                    };
                    rule.IsDisabled = item.IsDisabled;
                    loadedRules.Add(rule);
                }

                // The file has passed validation, so now it is safe to replace the visible queue.
                timer.Stop();
                rules.Clear();
                rules.AddRange(loadedRules);
                completedRules = saved.CompletedRules;
                RefreshRules();
                PauseButton.Content = saved.IsPaused ? "Res_ume" : "_Pause";
                if (!saved.IsPaused)
                    timer.Start();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                JsonException or InvalidRuleException)
            {
                MessageBox.Show(this, ex.Message, "Could not load challenges");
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

