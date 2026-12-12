namespace EnterpriseHub.Application.Common
{
    public sealed class Result<T>
    {
        private readonly T? _value;
        private readonly Error? _error;

        private Result(T value)
        {
            _value = value;
            IsSuccess = true;
        }

        private Result(Error error) => _error = error;

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;

        public T Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException("Un resultado fallido no tiene valor.");

        public Error Error => IsFailure
            ? _error!
            : throw new InvalidOperationException("Un resultado exitoso no tiene error.");

        public static Result<T> Success(T value) => new(value);
        public static Result<T> Failure(Error error) => new(error);

        public static implicit operator Result<T>(T value) => Success(value);
        public static implicit operator Result<T>(Error error) => Failure(error);
    }

    public sealed class Result
    {
        private readonly Error? _error;

        private Result(Error? error) => _error = error;

        public bool IsSuccess => _error is null;
        public bool IsFailure => !IsSuccess;

        public Error Error => _error
            ?? throw new InvalidOperationException("Un resultado exitoso no tiene error.");

        public static Result Success() => new(null);
        public static Result Failure(Error error) => new(error);

        public static implicit operator Result(Error error) => Failure(error);
    }
}
