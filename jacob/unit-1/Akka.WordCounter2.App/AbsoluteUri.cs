namespace Akka.WordCounter2.App
{
    /// <summary>
    /// A simple wrapper for an absolute URI. This is used to ensure that only valid absolute URIs are passed around in the system.
    /// </summary>
    public readonly record struct AbsoluteUri
    {
        public AbsoluteUri(Uri value)
        {
            if (!value.IsAbsoluteUri)
            {
                throw new ArgumentException("URI must be absolute.", nameof(value));
            }

            Value = value;
        }

        public Uri Value { get; }

        public override string ToString() => Value.ToString();
    }
}
