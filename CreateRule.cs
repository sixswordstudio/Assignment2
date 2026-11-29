using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    // I'm excited to announce that this new class is another child of Rule, and therefore the parameters are verified through the exception handling in the Rule base class.
    // That is actually more useful for the CreateRule class because this one aims to allow the user to enter their own values rather than drawing from a list. 
    internal class CreateRule : Rule
    {
        public CreateRule(
            int seconds,
            string action,
            string consequence)
            : base(seconds, action, consequence)
        {
        }
    }
}
