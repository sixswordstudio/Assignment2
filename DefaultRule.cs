// Assignment 3 - COSC 2100
// Amy Park
// Nov 28th 2026
// This class is given validated values from its parent Rule, assembles them as an object (empty curly brackets lines 22/23 here), and constructs an object from it using required parameters from randomized list passed in from MainWindow event handler RollRule_Click. 

using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    // A default rule that inherits values from the Rule class, which is a class I define myself!
    // The DefaultRule class exists to forward an instance of rules directly into the app when it loads so users can see it working immediately.
    // It is the destination where the data values are finally constructed into a user-visible object. 
    internal class DefaultRule : Rule
    {
        public DefaultRule(
            int seconds,
            string action,
            string consequence)
            : base(seconds, action, consequence) // If I omit : base(...), code attempts to call the parent constructor with zero arguments: Rule(). Since mine requires three arguments, that produces a compilation error.
        { 
        }

    }
}
