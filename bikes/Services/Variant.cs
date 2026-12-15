namespace TradePractice
{
    internal static class Variant
    {
        public const string Key = "bikes";
        public const string Shop = "ВелосипедДрайв";
        public const decimal Threshold = 15;
        public const string OutOfStock = "#D0D0D0";
        public const string DiscountColor = "#483D8B";
        public const string FilterLabel = "Диапазон скидки";
        public const string FilterAll = "Все диапазоны";

        public static string FilterValue(Product product) => product.Discount < 12 ? "0–11,99 %" : product.Discount < 19 ? "12–18,99 %" : "19 % и более";
    }
}
