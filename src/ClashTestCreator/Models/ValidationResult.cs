using System.Collections.Generic;
using System.Linq;

namespace ClashTestCreator.Models
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; }
        public List<string> Warnings { get; set; }
        public List<string> Suggestions { get; set; }

        public ValidationResult()
        {
            IsValid = true;
            Errors = new List<string>();
            Warnings = new List<string>();
            Suggestions = new List<string>();
        }

        public bool HasErrors => Errors.Any();
        public bool HasWarnings => Warnings.Any();
        public bool HasSuggestions => Suggestions.Any();

        public void AddError(string error)
        {
            Errors.Add(error);
            IsValid = false;
        }

        public void AddWarning(string warning)
        {
            Warnings.Add(warning);
        }

        public void AddSuggestion(string suggestion)
        {
            Suggestions.Add(suggestion);
        }

        public string GetFormattedMessage()
        {
            var messages = new List<string>();

            if (HasErrors)
            {
                messages.Add("ERRORS:");
                messages.AddRange(Errors.Select(e => $"  - {e}"));
                messages.Add("");
            }

            if (HasWarnings)
            {
                messages.Add("WARNINGS:");
                messages.AddRange(Warnings.Select(w => $"  - {w}"));
                messages.Add("");
            }

            if (HasSuggestions)
            {
                messages.Add("SUGGESTIONS:");
                messages.AddRange(Suggestions.Select(s => $"  - {s}"));
            }

            return string.Join("\n", messages);
        }
    }
}
