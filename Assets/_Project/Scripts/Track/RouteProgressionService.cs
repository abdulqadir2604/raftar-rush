using System;
using System.Collections.Generic;

namespace RaftarRush.Track
{
    public enum TimeOfDayPhase
    {
        Morning = 0,
        GoldenHour = 1,
        Dusk = 2
    }

    public sealed class RoutePackSpec
    {
        public string RouteId { get; set; } = string.Empty;
        public string DisplayNameKey { get; set; } = string.Empty;
        public string MusicKey { get; set; } = string.Empty;
        public string AmbienceKey { get; set; } = string.Empty;
        public string NextRouteId { get; set; } = string.Empty;
        public int TransitionDistanceMeters { get; set; } = 1500;
    }

    /// <summary>
    /// Manages themed Pakistani route packs, seamless mid-run transitions,
    /// and dynamic Time-of-Day lighting progression (Section 4.1).
    /// </summary>
    public sealed class RouteProgressionService
    {
        private readonly Dictionary<string, RoutePackSpec> _routes = new Dictionary<string, RoutePackSpec>(StringComparer.OrdinalIgnoreCase);
        private int _nextTransitionMilestone;

        public RoutePackSpec CurrentRoute { get; private set; }
        public TimeOfDayPhase CurrentTimeOfDay { get; private set; } = TimeOfDayPhase.Morning;

        public event Action<RoutePackSpec> OnRouteTransitioned;
        public event Action<TimeOfDayPhase> OnTimeOfDayChanged;

        public RouteProgressionService(IEnumerable<RoutePackSpec> routes, string startingRouteId = "lahore_station")
        {
            foreach (var r in routes ?? CreateDefaultRoutes())
            {
                _routes[r.RouteId] = r;
            }

            if (!_routes.TryGetValue(startingRouteId, out var start))
            {
                foreach (var any in _routes.Values)
                {
                    start = any;
                    break;
                }
            }

            CurrentRoute = start ?? throw new InvalidOperationException("Route catalog cannot be empty.");
            _nextTransitionMilestone = CurrentRoute.TransitionDistanceMeters;
        }

        public static IReadOnlyList<RoutePackSpec> CreateDefaultRoutes() => new[]
        {
            new RoutePackSpec
            {
                RouteId = "lahore_station",
                DisplayNameKey = "route_lahore",
                MusicKey = "bgm_lahore_loop",
                AmbienceKey = "amb_lahore_station",
                NextRouteId = "punjab_countryside",
                TransitionDistanceMeters = 1500
            },
            new RoutePackSpec
            {
                RouteId = "punjab_countryside",
                DisplayNameKey = "route_punjab",
                MusicKey = "bgm_punjab_loop",
                AmbienceKey = "amb_countryside",
                NextRouteId = "sialkot_edge",
                TransitionDistanceMeters = 1500
            },
            new RoutePackSpec
            {
                RouteId = "sialkot_edge",
                DisplayNameKey = "route_sialkot",
                MusicKey = "bgm_sialkot_loop",
                AmbienceKey = "amb_city_edge",
                NextRouteId = "lahore_station",
                TransitionDistanceMeters = 1500
            }
        };

        public void UpdateDistance(int totalDistanceMeters, bool allowDynamicTimeOfDay)
        {
            if (CurrentRoute != null &&
                !string.IsNullOrEmpty(CurrentRoute.NextRouteId) &&
                totalDistanceMeters >= _nextTransitionMilestone &&
                _routes.TryGetValue(CurrentRoute.NextRouteId, out var nextRoute))
            {
                CurrentRoute = nextRoute;
                _nextTransitionMilestone += Math.Max(500, nextRoute.TransitionDistanceMeters);
                OnRouteTransitioned?.Invoke(CurrentRoute);
            }

            if (!allowDynamicTimeOfDay)
            {
                return;
            }

            TimeOfDayPhase targetPhase = ((totalDistanceMeters / 1200) % 3) switch
            {
                0 => TimeOfDayPhase.Morning,
                1 => TimeOfDayPhase.GoldenHour,
                _ => TimeOfDayPhase.Dusk
            };

            if (targetPhase != CurrentTimeOfDay)
            {
                CurrentTimeOfDay = targetPhase;
                OnTimeOfDayChanged?.Invoke(CurrentTimeOfDay);
            }
        }
    }
}
