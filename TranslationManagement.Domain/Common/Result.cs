namespace TranslationManagement.Domain.Common;

public sealed class Result<T>
{
    public T? Value { get; }
    public IReadOnlyList<Error> Errors { get; }
    public bool IsSuccess => Errors.Count == 0;

    private Result(T value)
    {
        Value = value;
        Errors = [];
    }

    private Result(IReadOnlyList<Error> errors)
    {
        Value = default;
        Errors = errors;
    }

    public static Result<T> Success(T value) => new(value);

    public static Result<T> ValidationFailure(
        params Error[] errors) => new(errors);
}
