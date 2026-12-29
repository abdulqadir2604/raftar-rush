using System;
using System.Collections.Generic;
using RaftarRush.Save;

namespace RaftarRush.Companions
{
    public enum CompanionReactionType
    {
        Idle = 0,
        Jump = 1,
        Slide = 2,
        Stumble = 3,
        Celebrate = 4,
        AlertIncomingTrain = 5
    }

    public sealed class CompanionSpec
    {
        public string CompanionId { get; set; } = string.Empty;
        public string BreedName { get; set; } = string.Empty;
    }

    public sealed class CompanionCosmeticSpec
    {
        public string CosmeticId { get; set; } = string.Empty;
        public string AttachmentSlot { get; set; } = "bandana"; // bandana, collar, backpack, seasonal
        public HashSet<string> CompatibleCompanionIds { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Manages Persian/Ragdoll cat companion selection, cosmetics, and non-blocking
    /// micro-reaction alerts (Section 6).
    /// </summary>
    public sealed class CompanionService
    {
        private readonly ISaveService _saveService;
        private readonly Dictionary<string, CompanionCosmeticSpec> _cosmetics = new Dictionary<string, CompanionCosmeticSpec>();

        public event Action<CompanionReactionType, int> OnReactionTriggered;

        public string SelectedCompanionId => _saveService.Current.SelectedCompanionId;

        public CompanionService(ISaveService saveService, IEnumerable<CompanionCosmeticSpec> cosmetics = null)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            if (cosmetics != null)
            {
                foreach (var item in cosmetics)
                {
                    if (!string.IsNullOrWhiteSpace(item.CosmeticId))
                    {
                        _cosmetics[item.CosmeticId] = item;
                    }
                }
            }
        }

        public bool SelectCompanion(string companionId)
        {
            if (!_saveService.Current.UnlockedItemIds.Contains(companionId))
            {
                return false;
            }

            _saveService.Current.SelectedCompanionId = companionId;
            _saveService.Save(_saveService.Current);
            return true;
        }

        public bool EquipCosmetic(string cosmeticId)
        {
            if (!_saveService.Current.UnlockedItemIds.Contains(cosmeticId))
            {
                return false;
            }

            if (_cosmetics.TryGetValue(cosmeticId, out var spec) &&
                spec.CompatibleCompanionIds.Count > 0 &&
                !spec.CompatibleCompanionIds.Contains(_saveService.Current.SelectedCompanionId))
            {
                return false;
            }

            if (!_saveService.Current.SelectedCompanionCosmeticIds.Contains(cosmeticId))
            {
                _saveService.Current.SelectedCompanionCosmeticIds.Add(cosmeticId);
                _saveService.Save(_saveService.Current);
            }

            return true;
        }

        public void TriggerReaction(CompanionReactionType reaction, int laneHint = -1)
        {
            OnReactionTriggered?.Invoke(reaction, laneHint);
        }
    }
}
