using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    // This class file inherits from Exception (a base class)
    // Specifically, the Message property from Exception is passed through here when the InvalidRuleException is thrown.
    internal class InvalidRuleException : Exception
    {
        // This constructor accepts a string called message, presumably an explanation for the exception
        // : base(message) passes the message to parent (base) class Exception, which stores it in its built in message property.
        // body is empty because the parent then becomes responsible for displaying the explanation to the user for the error (the stored message)
        public InvalidRuleException(string message): base(message)
        {
            // Add this to the constructor of Rule class:
            // `throw new InvalidRuleException("There seems to be a problem with the rules.");`
        }

    }
}
