using Newtonsoft.Json;

namespace Playtolia.Entity.Billing
{
    /// <summary>
    /// The real-money price of a product as the platform store listed it to this player.
    /// It is the store's list price in the player's storefront currency, read on the device.
    /// Use it for display and analytics. For a one-time purchase at the normal price it is what
    /// the player paid, tax included where the storefront prices include tax. It differs from the
    /// charge where sales tax is added at checkout (the US, Canada), when a promo code applied, and
    /// for a subscription that started on a free trial or introductory price: for a subscription
    /// this is the recurring price. The store's commission is not deducted.
    /// </summary>
    public class PurchasePrice
    {
        /// <summary>The price in units of <see cref="CurrencyCode"/>, for example 149.99.</summary>
        [JsonProperty("amount")]
        public double Amount { get; set; }

        /// <summary>The price in millionths of a currency unit: 149990000 for 149.99.</summary>
        [JsonProperty("amountMicros")]
        public long AmountMicros { get; set; }

        /// <summary>ISO 4217 currency code, for example "TRY" or "USD".</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }

        /// <summary>The price as the store formats it for the player, for example "₺149,99".</summary>
        [JsonProperty("formatted")]
        public string Formatted { get; set; }
    }
}
