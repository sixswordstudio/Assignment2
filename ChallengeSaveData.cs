// Assignment 4 - COSC 2100
// This is the shape of a saved challenge file. It keeps the data we need to rebuild the rules later.

namespace Assignment3
{
    internal class ChallengeSaveData
    {
        // A version number lets us reject a file if its format changes in the future.
        public required int Version { get; set; }
        public required int CompletedRules { get; set; }
        public required bool IsPaused { get; set; }
        public required List<SavedRule> Rules { get; set; }
    }

    internal class SavedRule
    {
        // Kind remembers which child of Rule we need to create when the file is opened.
        public required string Kind { get; set; }
        public required int TimeRemaining { get; set; }
        public required string Action { get; set; }
        public required string Consequence { get; set; }
        public required bool IsDisabled { get; set; }
        public int? SeverityLevel { get; set; }
    }
}
