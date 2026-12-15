namespace TradePractice
{
    internal static class Variant
    {
        public const string Key = "materials";
        public const string Shop = "СтройМатериалы";
        public const decimal Threshold = 12;
        public const string OutOfStock = "#ADD8E6";
        public const string DiscountColor = "#F4A460";
        public const string FilterLabel = "Производитель";
        public const string FilterAll = "Все производители";

        public static string FilterValue(Product product) => product.Manufacturer;
    }
}
