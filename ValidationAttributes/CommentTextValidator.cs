using System.ComponentModel.DataAnnotations;

namespace BlogManagementApp.ValidationAttributes
{
    /* The following CommentTextValidator will validate the content of comments to prevent inappropriate or prohibited language. 
     * This Custom validation attribute will ensure that comments adhere to community guidelines by filtering out offensive or inappropriate language. 
     * It enhances the quality of user-provided comments and maintains a respectful environment.
     */

    public class CommentTextValidator : ValidationAttribute
    {
        private readonly HashSet<string> _blacklist;

        public CommentTextValidator()
        {
            // Initialize blacklist and whitelist
            // In a real application, consider loading these from a database or configuration
            _blacklist = new HashSet<string> { "fuck", "sexy", "naughty", "xxx" };
        }

        //Overrides the base validation method to check the comment text against the blacklist and whitelist.
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var text = value as string;
            if (string.IsNullOrEmpty(text))
            {
                return ValidationResult.Success;
            }

            var words = text.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var word in words)
            {
                if (_blacklist.Contains(word))
                {
                    return new ValidationResult($"The comment contains a prohibited word: {word}");
                }
            }

            return ValidationResult.Success;
        }
    }
}