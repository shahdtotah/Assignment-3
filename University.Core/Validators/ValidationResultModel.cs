using System.Collections.Generic;

namespace University.Core.Validators
{
    public class ValidationResultModel
    {
        public bool IsValid => Errors.Count == 0;
        public List<string> Errors { get; set; } = new List<string>();
    }
}
