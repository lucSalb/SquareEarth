using System;
using System.Collections.Generic;
using System.Text;

namespace SquareEarth.Application.DTOs
{
    public class Result
    {
        public bool IsSuccess => string.IsNullOrEmpty(ErrorMessage);
        public string? ErrorMessage { get; protected set; }
        public static Result Success() => new();
        public static Result Failure(string errorMessage) => new() { ErrorMessage = errorMessage };
    }
    public class Result<T> : Result
    {
        public T? Data { get; set; }
        public static Result<T> Success(T data) => new() { Data = data };
        public new static Result<T> Failure(string errorMessage) => new() { ErrorMessage = errorMessage };
    }
}
