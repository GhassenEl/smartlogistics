using SmartLogistics.Api.Models;

namespace SmartLogistics.Api.Services;

public class LogisticsStore
{
    public List<Vehicle> Vehicles { get; } = [];
    public List<Driver> Drivers { get; } = [];
    public List<Shipment> Shipments { get; } = [];
    public List<RoutePlan> Routes { get; } = [];

    public static LogisticsStore Seed()
    {
        var store = new LogisticsStore();

        store.Drivers.AddRange([
            new Driver { Id = "DRV-1", Name = "Karim Ben Ali", Phone = "+216 20 111 222", License = "C", Status = DriverStatus.Available, Rating = 4.8 },
            new Driver { Id = "DRV-2", Name = "Sami Trabelsi", Phone = "+216 22 333 444", License = "C+E", Status = DriverStatus.Driving, Rating = 4.6, VehicleId = "VEH-2" },
            new Driver { Id = "DRV-3", Name = "Ines Mansouri", Phone = "+216 98 555 666", License = "B", Status = DriverStatus.Available, Rating = 4.9 },
            new Driver { Id = "DRV-4", Name = "Omar Gharbi", Phone = "+216 21 777 888", License = "C", Status = DriverStatus.OffDuty, Rating = 4.2 },
        ]);

        store.Vehicles.AddRange([
            new Vehicle { Id = "VEH-1", Plate = "TN-2045-A", Type = "Camion 12t", CapacityKg = 12000, CurrentLoadKg = 0, Status = VehicleStatus.Available, Lat = 36.8065, Lng = 10.1815, FuelPercent = 82 },
            new Vehicle { Id = "VEH-2", Plate = "TN-1188-B", Type = "Fourgon", CapacityKg = 3500, CurrentLoadKg = 1800, Status = VehicleStatus.OnRoute, DriverId = "DRV-2", Lat = 36.85, Lng = 10.23, FuelPercent = 54 },
            new Vehicle { Id = "VEH-3", Plate = "TN-7721-C", Type = "Camion frigorifique", CapacityKg = 8000, CurrentLoadKg = 0, Status = VehicleStatus.Available, Lat = 36.80, Lng = 10.17, FuelPercent = 91 },
            new Vehicle { Id = "VEH-4", Plate = "TN-3301-D", Type = "Utilitaire", CapacityKg = 1200, CurrentLoadKg = 0, Status = VehicleStatus.Maintenance, Lat = 36.79, Lng = 10.16, FuelPercent = 30 },
        ]);

        store.Shipments.AddRange([
            new Shipment {
                Id = "SHP-1", Reference = "COL-260713-01", Client = "Carrefour Lac", Origin = "Entrepôt Tunis", Destination = "Lac 2",
                WeightKg = 420, Status = ShipmentStatus.Pending, Priority = 1,
                OriginLat = 36.80, OriginLng = 10.18, DestLat = 36.84, DestLng = 10.25,
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            },
            new Shipment {
                Id = "SHP-2", Reference = "COL-260713-02", Client = "Pharmacie Centrale", Origin = "Entrepôt Tunis", Destination = "Ariana",
                WeightKg = 180, Status = ShipmentStatus.InTransit, Priority = 1, VehicleId = "VEH-2", DriverId = "DRV-2",
                OriginLat = 36.80, OriginLng = 10.18, DestLat = 36.86, DestLng = 10.19,
                Eta = DateTime.UtcNow.AddHours(1), CreatedAt = DateTime.UtcNow.AddHours(-4)
            },
            new Shipment {
                Id = "SHP-3", Reference = "COL-260713-03", Client = "Sotegar", Origin = "Rades Port", Destination = "Sfax",
                WeightKg = 5600, Status = ShipmentStatus.Pending, Priority = 2,
                OriginLat = 36.77, OriginLng = 10.27, DestLat = 34.74, DestLng = 10.76,
                CreatedAt = DateTime.UtcNow.AddHours(-1)
            },
            new Shipment {
                Id = "SHP-4", Reference = "COL-260713-04", Client = "Monoprix Menzah", Origin = "Entrepôt Tunis", Destination = "El Menzah",
                WeightKg = 310, Status = ShipmentStatus.Pending, Priority = 2,
                OriginLat = 36.80, OriginLng = 10.18, DestLat = 36.84, DestLng = 10.17,
                CreatedAt = DateTime.UtcNow.AddMinutes(-40)
            },
            new Shipment {
                Id = "SHP-5", Reference = "COL-260713-05", Client = "Clinique Pasteur", Origin = "Entrepôt froid", Destination = "Mutuelleville",
                WeightKg = 95, Status = ShipmentStatus.Delayed, Priority = 1,
                OriginLat = 36.81, OriginLng = 10.16, DestLat = 36.82, DestLng = 10.17,
                CreatedAt = DateTime.UtcNow.AddHours(-6)
            },
            new Shipment {
                Id = "SHP-6", Reference = "COL-260712-18", Client = "TechStore", Origin = "Entrepôt Tunis", Destination = "Sousse",
                WeightKg = 890, Status = ShipmentStatus.Delivered, Priority = 3,
                OriginLat = 36.80, OriginLng = 10.18, DestLat = 35.82, DestLng = 10.64,
                CreatedAt = DateTime.UtcNow.AddDays(-1), Eta = DateTime.UtcNow.AddHours(-3)
            },
        ]);

        return store;
    }
}
