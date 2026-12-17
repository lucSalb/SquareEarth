using SquareEarth.Application.Constants;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SquareEarth.Application.DTOs
{
    public class Result
    {
        public bool IsSuccess => string.IsNullOrEmpty(ErrorMessage);
        public string? ErrorMessage { get; protected set; }
        [JsonIgnore]
        public StatusType StatusCode { get; protected set; }
        public static Result Success(StatusType statusCode = StatusType.Success) => new() { StatusCode = statusCode };
        public static Result Failure(string errorMessage, StatusType statusCode) => new() { ErrorMessage = errorMessage, StatusCode = statusCode };
    }
    public class Result<T> : Result
    {
        public T? Data { get; set; } 
        public static Result<T> Success(T data, StatusType statusCode = StatusType.Success) => new() { Data = data, StatusCode = statusCode };
        public new static Result<T> Failure(string errorMessage, StatusType statusCode) => new() { ErrorMessage = errorMessage, StatusCode = statusCode };
    }
}
