using System;
using System.Collections.Generic;
using RaftarRush.Save;

namespace RaftarRush.Collectibles
{
    public sealed class PostcardSpec
    {
        public string PostcardId { get; set; } = string.Empty;
        public string RouteId { get; set; } = "lahore_station";
        public string TitleKey { get; set; } = string.Empty;
        public string TriviaKey { get; set; } = string.Empty;
    }

    /// <summary>
    /// Offline Pakistani Railway Postcard / Souvenir Album service (Section 5.8).
    /// </summary>
    public sealed class PostcardAlbumService
    {
        private readonly ISaveService _saveService;
        private readonly Dictionary<string, PostcardSpec> _catalog = new Dictionary<string, PostcardSpec>();

        public PostcardAlbumService(ISaveService saveService, IEnumerable<PostcardSpec> catalog)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            if (catalog != null)
            {
                foreach (var card in catalog)
                {
                    if (!string.IsNullOrWhiteSpace(card.PostcardId))
                    {
                        _catalog[card.PostcardId] = card;
                    }
                }
            }
        }

        public bool IsUnlocked(string postcardId)
        {
            return _saveService.Current.UnlockedPostcardIds.Contains(postcardId);
        }

        public bool TryUnlockPostcard(string postcardId)
        {
            if (!_catalog.ContainsKey(postcardId) || IsUnlocked(postcardId))
            {
                return false;
            }

            _saveService.Current.UnlockedPostcardIds.Add(postcardId);
            _saveService.Save(_saveService.Current);
            return true;
        }

        public int UnlockedCount => _saveService.Current.UnlockedPostcardIds.Count;
        public int TotalCount => _catalog.Count;
    }
}
