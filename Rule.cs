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
        public int TimeRemaining { get; set; }
        public string Action { get; }
        public string Consequence { get; }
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


        }

    }
}
