using SmartLogistics.Api.Models;

namespace SmartLogistics.Api.Services;

/// <summary>
/// Moteur logistique intelligent : scoring flotte + regroupement tournées (heuristique nearest-neighbor).
/// </summary>
public class LogisticsService
{
    private readonly LogisticsStore _store;
    private int _seq = 100;

    public LogisticsService(LogisticsStore store) => _store = store;

    public IEnumerable<Vehicle> GetVehicles() => _store.Vehicles;
    public IEnumerable<Driver> GetDrivers() => _store.Drivers;
    public IEnumerable<Shipment> GetShipments() => _store.Shipments.OrderByDescending(s => s.CreatedAt);
    public IEnumerable<RoutePlan> GetRoutes() => _store.Routes.OrderByDescending(r => r.CreatedAt);

    public DashboardKpis GetKpis()
    {
        var today = DateTime.UtcNow.Date;
        var deliveredToday = _store.Shipments.Count(s =>
            s.Status == ShipmentStatus.Delivered && s.CreatedAt.Date >= today.AddDays(-1));
        var completed = _store.Shipments.Count(s =>
            s.Status is ShipmentStatus.Delivered or ShipmentStatus.Delayed);
        var onTime = _store.Shipments.Count(s => s.Status == ShipmentStatus.Delivered);
        return new DashboardKpis
        {
            VehiclesTotal = _store.Vehicles.Count,
            VehiclesAvailable = _store.Vehicles.Count(v => v.Status == VehicleStatus.Available),
            VehiclesOnRoute = _store.Vehicles.Count(v => v.Status == VehicleStatus.OnRoute),
            DriversAvailable = _store.Drivers.Count(d => d.Status == DriverStatus.Available),
            ShipmentsPending = _store.Shipments.Count(s => s.Status == ShipmentStatus.Pending),
            ShipmentsInTransit = _store.Shipments.Count(s => s.Status == ShipmentStatus.InTransit),
            ShipmentsDeliveredToday = deliveredToday,
            ShipmentsDelayed = _store.Shipments.Count(s => s.Status == ShipmentStatus.Delayed),
            AvgFuelPercent = _store.Vehicles.Count == 0 ? 0 : Math.Round(_store.Vehicles.Average(v => v.FuelPercent), 1),
            OnTimeRatePercent = completed == 0 ? 100 : Math.Round(100.0 * onTime / completed, 1),
            ActiveRoutes = _store.Routes.Count,
        };
    }

    public Shipment CreateShipment(CreateShipmentRequest req)
    {
        var id = $"SHP-{++_seq}";
        var s = new Shipment
        {
            Id = id,
            Reference = $"COL-{DateTime.UtcNow:yyMMdd}-{_seq}",
            Client = req.Client,
            Origin = req.Origin,
            Destination = req.Destination,
            WeightKg = req.WeightKg,
            Priority = Math.Clamp(req.Priority, 1, 3),
            Status = ShipmentStatus.Pending,
            OriginLat = req.OriginLat,
            OriginLng = req.OriginLng,
            DestLat = req.DestLat,
            DestLng = req.DestLng,
            CreatedAt = DateTime.UtcNow,
        };
        _store.Shipments.Add(s);
        return s;
    }

    public List<RoutePlan> OptimizeRoutes(OptimizeRoutesRequest req)
    {
        var pending = _store.Shipments
            .Where(s => s.Status is ShipmentStatus.Pending or ShipmentStatus.Delayed)
            .Where(s => req.ShipmentIds == null || req.ShipmentIds.Count == 0 || req.ShipmentIds.Contains(s.Id))
            .OrderBy(s => s.Priority)
            .ThenByDescending(s => s.WeightKg)
            .ToList();

        var vehicles = _store.Vehicles
            .Where(v => v.Status == VehicleStatus.Available)
            .OrderByDescending(v => ScoreVehicle(v))
            .ToList();

        var drivers = _store.Drivers
            .Where(d => d.Status == DriverStatus.Available)
            .OrderByDescending(d => d.Rating)
            .ToList()
            .ToList();

        var plans = new List<RoutePlan>();
        var usedShipments = new HashSet<string>();
        var driverIdx = 0;

        foreach (var vehicle in vehicles)
        {
            if (driverIdx >= drivers.Count) break;
            var remaining = pending.Where(s => !usedShipments.Contains(s.Id)).ToList();
            if (remaining.Count == 0) break;

            var driver = drivers[driverIdx++];
            var selected = PickShipmentsNearestNeighbor(vehicle, remaining, req.MaxStopsPerRoute);
            if (selected.Count == 0) continue;

            var plan = BuildRoute(vehicle, driver, selected);
            plans.Add(plan);
            _store.Routes.Insert(0, plan);

            vehicle.Status = VehicleStatus.OnRoute;
            vehicle.DriverId = driver.Id;
            vehicle.CurrentLoadKg = selected.Sum(s => s.WeightKg);
            driver.Status = DriverStatus.Driving;
            driver.VehicleId = vehicle.Id;

            foreach (var s in selected)
            {
                usedShipments.Add(s.Id);
                s.Status = ShipmentStatus.Assigned;
                s.VehicleId = vehicle.Id;
                s.DriverId = driver.Id;
                s.RouteId = plan.Id;
                s.Eta = DateTime.UtcNow.AddMinutes(plan.DurationMin);
            }
        }

        return plans;
    }

    private static double ScoreVehicle(Vehicle v)
    {
        // Score intelligent : capacité restante + carburant - pénalité maintenance
        var capacityScore = v.CapacityKg / 1000.0;
        var fuelScore = v.FuelPercent / 10.0;
        return capacityScore + fuelScore;
    }

    private List<Shipment> PickShipmentsNearestNeighbor(Vehicle vehicle, List<Shipment> candidates, int maxStops)
    {
        var selected = new List<Shipment>();
        double load = 0;
        double lat = vehicle.Lat;
        double lng = vehicle.Lng;
        var pool = candidates.ToList();

        while (selected.Count < maxStops && pool.Count > 0)
        {
            var next = pool
                .Where(s => load + s.WeightKg <= vehicle.CapacityKg)
                .OrderBy(s => HaversineKm(lat, lng, s.OriginLat, s.OriginLng))
                .ThenBy(s => s.Priority)
                .FirstOrDefault();
            if (next == null) break;
            selected.Add(next);
            load += next.WeightKg;
            lat = next.DestLat;
            lng = next.DestLng;
            pool.Remove(next);
        }
        return selected;
    }

    private RoutePlan BuildRoute(Vehicle vehicle, Driver driver, List<Shipment> shipments)
    {
        var stops = new List<RouteStop>
        {
            new() { Order = 0, Label = $"Départ {vehicle.Plate}", Lat = vehicle.Lat, Lng = vehicle.Lng }
        };
        double dist = 0;
        double lat = vehicle.Lat, lng = vehicle.Lng;
        var order = 1;
        foreach (var s in shipments)
        {
            dist += HaversineKm(lat, lng, s.OriginLat, s.OriginLng);
            stops.Add(new RouteStop { Order = order++, Label = $"Pickup {s.Reference}", Lat = s.OriginLat, Lng = s.OriginLng, ShipmentId = s.Id });
            lat = s.OriginLat; lng = s.OriginLng;
            dist += HaversineKm(lat, lng, s.DestLat, s.DestLng);
            stops.Add(new RouteStop { Order = order++, Label = $"Livraison {s.Client}", Lat = s.DestLat, Lng = s.DestLng, ShipmentId = s.Id });
            lat = s.DestLat; lng = s.DestLng;
        }

        var duration = (int)Math.Max(20, dist * 1.8 + shipments.Count * 12);
        return new RoutePlan
        {
            Id = $"RT-{++_seq}",
            Name = $"Tournée {vehicle.Plate}",
            VehicleId = vehicle.Id,
            DriverId = driver.Id,
            ShipmentIds = shipments.Select(s => s.Id).ToList(),
            Stops = stops,
            DistanceKm = Math.Round(dist, 1),
            DurationMin = duration,
            Score = Math.Round(100 - dist * 0.4 + driver.Rating * 4, 1),
            CreatedAt = DateTime.UtcNow,
        };
    }

    private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
}
