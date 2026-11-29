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
