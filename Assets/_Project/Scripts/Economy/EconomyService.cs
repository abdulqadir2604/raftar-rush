using System;
using System.Collections.Generic;
using RaftarRush.Save;

namespace RaftarRush.Economy
{
    public sealed class EconomyItemSpec
    {
        public string ItemId { get; set; } = string.Empty;
        public string Category { get; set; } = "outfit"; // character, companion, outfit, companion_cosmetic
        public int SoftCurrencyPrice { get; set; }
        public string PlatformProductId { get; set; } = string.Empty;
        public bool IsCosmeticOnly { get; set; } = true;
    }

    public sealed class EconomyService
    {
        private readonly ISaveService _saveService;
        private readonly Dictionary<string, EconomyItemSpec> _catalog = new Dictionary<string, EconomyItemSpec>();

        public int Balance => _saveService.Current.SoftCurrency;

        public EconomyService(ISaveService saveService, IEnumerable<EconomyItemSpec> catalog = null)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            if (catalog != null)
            {
                foreach (var item in catalog)
                {
                    if (!string.IsNullOrWhiteSpace(item.ItemId))
                    {
                        _catalog[item.ItemId] = item;
                    }
                }
            }
        }

        public bool IsUnlocked(string itemId)
        {
            return _saveService.Current.UnlockedItemIds.Contains(itemId);
        }

        public bool TryPurchaseWithCoins(string itemId)
        {
            if (!_catalog.TryGetValue(itemId, out var spec))
            {
                return false;
            }

            if (IsUnlocked(itemId))
            {
                return true;
            }

            if (_saveService.Current.SoftCurrency < spec.SoftCurrencyPrice)
            {
                return false;
            }

            _saveService.Current.SoftCurrency -= spec.SoftCurrencyPrice;
            _saveService.Current.UnlockedItemIds.Add(itemId);
            _saveService.Save(_saveService.Current);
            return true;
        }

        public void GrantCoins(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _saveService.Current.SoftCurrency += amount;
            _saveService.Save(_saveService.Current);
        }
    }
}
