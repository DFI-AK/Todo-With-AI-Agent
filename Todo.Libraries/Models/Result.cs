namespace Todo.Libraries.Models
{
    public record Result
    {
        public bool Succeeded { get; init; }
        public string[] Errors { get; init; } = [];

        internal Result(bool succeeded, IEnumerable<string> errors)
        {
            Succeeded = succeeded;
            Errors = [.. errors];
        }

        public static Result Success() => new(true, []);
        public static Result Failure(IEnumerable<string> errors) => new(false, errors);
    }
}
