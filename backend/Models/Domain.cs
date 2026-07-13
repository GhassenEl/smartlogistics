namespace SmartLogistics.Api.Models;

public enum VehicleStatus { Available, OnRoute, Maintenance }
public enum ShipmentStatus { Pending, Assigned, InTransit, Delivered, Delayed }
public enum DriverStatus { Available, Driving, OffDuty }

public class Vehicle
{
    public string Id { get; set; } = "";
    public string Plate { get; set; } = "";
    public string Type { get; set; } = "Camion";
    public double CapacityKg { get; set; }
    public double CurrentLoadKg { get; set; }
    public VehicleStatus Status { get; set; } = VehicleStatus.Available;
    public string? DriverId { get; set; }
    public double Lat { get; set; }
    public double Lng { get; set; }
    public double FuelPercent { get; set; } = 80;
}

public class Driver
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string License { get; set; } = "C";
    public DriverStatus Status { get; set; } = DriverStatus.Available;
    public double Rating { get; set; } = 4.5;
    public string? VehicleId { get; set; }
}

public class Shipment
{
    public string Id { get; set; } = "";
    public string Reference { get; set; } = "";
    public string Client { get; set; } = "";
    public string Origin { get; set; } = "";
    public string Destination { get; set; } = "";
    public double WeightKg { get; set; }
    public ShipmentStatus Status { get; set; } = ShipmentStatus.Pending;
    public int Priority { get; set; } = 2; // 1 high, 2 med, 3 low
    public string? VehicleId { get; set; }
    public string? DriverId { get; set; }
    public string? RouteId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? Eta { get; set; }
    public double OriginLat { get; set; }
    public double OriginLng { get; set; }
    public double DestLat { get; set; }
    public double DestLng { get; set; }
}

public class RoutePlan
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string VehicleId { get; set; } = "";
    public string DriverId { get; set; } = "";
    public List<string> ShipmentIds { get; set; } = [];
    public List<RouteStop> Stops { get; set; } = [];
    public double DistanceKm { get; set; }
    public int DurationMin { get; set; }
    public double Score { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class RouteStop
{
    public string Label { get; set; } = "";
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string? ShipmentId { get; set; }
    public int Order { get; set; }
}

public class DashboardKpis
{
    public int VehiclesTotal { get; set; }
    public int VehiclesAvailable { get; set; }
    public int VehiclesOnRoute { get; set; }
    public int DriversAvailable { get; set; }
    public int ShipmentsPending { get; set; }
    public int ShipmentsInTransit { get; set; }
    public int ShipmentsDeliveredToday { get; set; }
    public int ShipmentsDelayed { get; set; }
    public double AvgFuelPercent { get; set; }
    public double OnTimeRatePercent { get; set; }
    public int ActiveRoutes { get; set; }
}

public record CreateShipmentRequest(
    string Client,
    string Origin,
    string Destination,
    double WeightKg,
    int Priority,
    double OriginLat,
    double OriginLng,
    double DestLat,
    double DestLng
);

public record OptimizeRoutesRequest(List<string>? ShipmentIds, int MaxStopsPerRoute = 4);
