namespace TradePractice
{
    internal static class Variant
    {
        public const string Key = "toys";
        public const string Shop = "МирИгрушек";
        public const decimal Threshold = 17;
        public const string OutOfStock = "#ADD8E6";
        public const string DiscountColor = "#FFDEAD";
        public const string FilterLabel = "Поставщик";
        public const string FilterAll = "Все поставщики";

        public static string FilterValue(Product product) => product.Supplier;
    }
}
