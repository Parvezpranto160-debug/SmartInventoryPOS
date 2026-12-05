namespace SmartInventoryPOS
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class FeatureAttribute : Attribute
    {
        public string Title { get; }
        public int Order { get; }

        public FeatureAttribute(string title, int order = 100)
        {
            Title = title;
            Order = order;
        }
    }
}