const API_BASE = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5015/api";

async function api<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(`${API_BASE}${path}`, {
    ...init,
    headers: {
      "Content-Type": "application/json",
      ...(init?.headers || {}),
    },
    cache: "no-store",
  });
  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || `HTTP ${res.status}`);
  }
  return res.json() as Promise<T>;
}

export type DashboardKpis = {
  vehiclesTotal: number;
  vehiclesAvailable: number;
  vehiclesOnRoute: number;
  driversAvailable: number;
  shipmentsPending: number;
  shipmentsInTransit: number;
  shipmentsDeliveredToday: number;
  shipmentsDelayed: number;
  avgFuelPercent: number;
  onTimeRatePercent: number;
  activeRoutes: number;
};

export type Vehicle = {
  id: string;
  plate: string;
  type: string;
  capacityKg: number;
  currentLoadKg: number;
  status: number | string;
  driverId?: string;
  lat: number;
  lng: number;
  fuelPercent: number;
};

export type Driver = {
  id: string;
  name: string;
  phone: string;
  license: string;
  status: number | string;
  rating: number;
  vehicleId?: string;
};

export type Shipment = {
  id: string;
  reference: string;
  client: string;
  origin: string;
  destination: string;
  weightKg: number;
  status: number | string;
  priority: number;
  vehicleId?: string;
  driverId?: string;
  routeId?: string;
  createdAt: string;
  eta?: string;
};

export type RoutePlan = {
  id: string;
  name: string;
  vehicleId: string;
  driverId: string;
  shipmentIds: string[];
  stops: { label: string; lat: number; lng: number; order: number }[];
  distanceKm: number;
  durationMin: number;
  score: number;
  createdAt: string;
};

export const logisticsApi = {
  health: () => api<{ status: string }>("/health"),
  dashboard: () => api<DashboardKpis>("/dashboard"),
  vehicles: () => api<Vehicle[]>("/vehicles"),
  drivers: () => api<Driver[]>("/drivers"),
  shipments: () => api<Shipment[]>("/shipments"),
  routes: () => api<RoutePlan[]>("/routes"),
  optimize: () =>
    api<RoutePlan[]>("/routes/optimize", {
      method: "POST",
      body: JSON.stringify({ maxStopsPerRoute: 4 }),
    }),
  createShipment: (body: {
    client: string;
    origin: string;
    destination: string;
    weightKg: number;
    priority: number;
    originLat: number;
    originLng: number;
    destLat: number;
    destLng: number;
  }) =>
    api<Shipment>("/shipments", {
      method: "POST",
      body: JSON.stringify(body),
    }),
};

export function statusLabel(value: number | string, kind: "vehicle" | "driver" | "shipment") {
  const map: Record<string, string[]> = {
    vehicle: ["Disponible", "En tournée", "Maintenance"],
    driver: ["Disponible", "En conduite", "Repos"],
    shipment: ["En attente", "Affecté", "En transit", "Livré", "Retard"],
  };
  if (typeof value === "string") return value;
  return map[kind][value] ?? String(value);
}
