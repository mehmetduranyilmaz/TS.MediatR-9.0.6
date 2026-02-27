namespace TS.MediatR
{
    /// <summary>
    /// Represents a void type for requests that do not return a value.
    /// </summary>
    public readonly struct Unit
    {
        public static readonly Unit Value = new();
    }
}