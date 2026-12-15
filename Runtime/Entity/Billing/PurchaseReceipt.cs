using System;
using Newtonsoft.Json;

namespace Playtolia.Entity.Billing
{
    public class PurchaseReceipt
    {
        [JsonProperty("item")]
        public Product Item { get; set; }

        [JsonProperty("receiptId")]
        public string ReceiptId { get; set; }

        [JsonProperty("store")]
        public string Store { get; set; }

        /// <summary>
        /// The store's list price and currency for the product. Null when the store did not
        /// report it, for example on a purchase that was interrupted and finished after a restart.
        /// </summary>
        [JsonProperty("price")]
        public PurchasePrice Price { get; set; }

        /// <summary>
        /// The store's order reference: the order ID on Google Play ("GPA.1234-..."), the
        /// transaction ID on the App Store. Can be null.
        /// </summary>
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        /// <summary>When the store recorded the purchase, in milliseconds since the Unix epoch.</summary>
        [JsonProperty("purchaseTime")]
        public long? PurchaseTime { get; set; }

        /// <summary>How many units were bought in this transaction. Almost always 1.</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; } = 1;

        /// <summary>
        /// For subscriptions, the billing period in ISO 8601 form ("P1W", "P1M", "P1Y").
        /// Null for other product types.
        /// </summary>
        [JsonProperty("subscriptionPeriod")]
        public string SubscriptionPeriod { get; set; }

        /// <summary><see cref="PurchaseTime"/> as a UTC date, or null when it is unknown.</summary>
        [JsonIgnore]
        public DateTimeOffset? PurchasedAt =>
            PurchaseTime.HasValue ? DateTimeOffset.FromUnixTimeMilliseconds(PurchaseTime.Value) : (DateTimeOffset?)null;
    }
}
