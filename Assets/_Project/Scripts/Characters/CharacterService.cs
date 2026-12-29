using System;
using System.Collections.Generic;
using RaftarRush.Save;

namespace RaftarRush.Characters
{
    public static class OutfitTags
    {
        public const string RequiresHeadwearClearance = "requiresHeadwearClearance";
        public const string SupportsDupatta = "supportsDupatta";
        public const string UpperBodySet = "upperBodySet";
        public const string RegionalSet = "regionalSet";
        public const string Hijab = "hijab";
        public const string Dupatta = "dupatta";
    }

    public sealed class CharacterSpec
    {
        public string CharacterId { get; set; } = string.Empty;
        public string DisplayNameKey { get; set; } = string.Empty;
        public string DefaultOutfitId { get; set; } = string.Empty;
        public bool SupportsDupatta { get; set; } = true;
    }

    public sealed class OutfitSpec
    {
        public string OutfitId { get; set; } = string.Empty;
        public string Slot { get; set; } = "upper_body"; // headwear, upper_body, lower_body, footwear, accessory, face
        public HashSet<string> CompatibilityTags { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> CompatibleCharacterIds { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    }

    public sealed class CharacterService
    {
        private readonly ISaveService _saveService;
        private readonly Dictionary<string, OutfitSpec> _outfits = new Dictionary<string, OutfitSpec>();

        public CharacterService(ISaveService saveService, IEnumerable<OutfitSpec> outfitCatalog = null)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            if (outfitCatalog != null)
            {
                foreach (var outfit in outfitCatalog)
                {
                    if (!string.IsNullOrWhiteSpace(outfit.OutfitId))
                    {
                        _outfits[outfit.OutfitId] = outfit;
                    }
                }
            }
        }

        public string SelectedCharacterId => _saveService.Current.SelectedCharacterId;

        public bool SelectCharacter(string characterId)
        {
            if (!_saveService.Current.UnlockedItemIds.Contains(characterId))
            {
                return false;
            }

            _saveService.Current.SelectedCharacterId = characterId;
            _saveService.Save(_saveService.Current);
            return true;
        }

        public bool CanEquipOutfit(string outfitId, out string conflictReason)
        {
            conflictReason = string.Empty;
            if (!_saveService.Current.UnlockedItemIds.Contains(outfitId))
            {
                conflictReason = "not_unlocked";
                return false;
            }

            if (_outfits.TryGetValue(outfitId, out var spec))
            {
                if (spec.CompatibleCharacterIds.Count > 0 &&
                    !spec.CompatibleCharacterIds.Contains(_saveService.Current.SelectedCharacterId))
                {
                    conflictReason = "character_incompatible";
                    return false;
                }

                // Prevent clipping between headwear requiring clearance (e.g. helmet/cap) and dupatta/hijab
                if (spec.CompatibilityTags.Contains(OutfitTags.RequiresHeadwearClearance) &&
                    _saveService.Current.SelectedOutfitIds.TryGetValue("headwear", out var currentHead) &&
                    _outfits.TryGetValue(currentHead, out var headSpec) &&
                    headSpec.CompatibilityTags.Contains(OutfitTags.Dupatta))
                {
                    conflictReason = "headwear_clearance_conflict";
                    return false;
                }
            }

            return true;
        }

        public bool EquipOutfit(string slot, string outfitId)
        {
            if (string.IsNullOrWhiteSpace(slot) || !CanEquipOutfit(outfitId, out _))
            {
                return false;
            }

            _saveService.Current.SelectedOutfitIds[slot] = outfitId;
            _saveService.Save(_saveService.Current);
            return true;
        }
    }
}
