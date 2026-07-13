"use client";

import { useEffect, useState } from "react";
import { Driver, Vehicle, logisticsApi, statusLabel } from "@/lib/api";

export default function FleetPage() {
  const [vehicles, setVehicles] = useState<Vehicle[]>([]);
  const [drivers, setDrivers] = useState<Driver[]>([]);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([logisticsApi.vehicles(), logisticsApi.drivers()])
      .then(([v, d]) => {
        setVehicles(v);
        setDrivers(d);
      })
      .catch((e) => setError(String(e.message || e)));
  }, []);

  return (
    <>
      <div className="topbar">
        <div>
          <h1>Flotte & chauffeurs</h1>
          <p>Suivi GPS, capacité, carburant et disponibilité des équipes.</p>
        </div>
      </div>
      {error && <div className="error">{error}</div>}

      <section className="panel" style={{ marginBottom: "1rem" }}>
        <h2>Véhicules</h2>
        <div className="cards">
          {vehicles.map((v) => (
            <article key={v.id} className="card">
              <h3>{v.plate}</h3>
              <p>{v.type}</p>
              <p>Charge {v.currentLoadKg}/{v.capacityKg} kg</p>
              <p>Carburant {v.fuelPercent}% · GPS {v.lat.toFixed(3)}, {v.lng.toFixed(3)}</p>
              <span className="badge">{statusLabel(v.status, "vehicle")}</span>
            </article>
          ))}
        </div>
      </section>

      <section className="panel">
        <h2>Chauffeurs</h2>
        <table className="table">
          <thead>
            <tr><th>Nom</th><th>Permis</th><th>Téléphone</th><th>Note</th><th>Statut</th></tr>
          </thead>
          <tbody>
            {drivers.map((d) => (
              <tr key={d.id}>
                <td>{d.name}</td>
                <td>{d.license}</td>
                <td>{d.phone}</td>
                <td>{d.rating}</td>
                <td><span className="badge">{statusLabel(d.status, "driver")}</span></td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </>
  );
}
