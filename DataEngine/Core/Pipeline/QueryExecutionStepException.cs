namespace DataEngine.Core.Pipeline;

public sealed class QueryExecutionStepException(string message) : Exception(message);
