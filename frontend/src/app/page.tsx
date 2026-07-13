"use client";

import { useEffect, useState } from "react";
import { DashboardKpis, RoutePlan, Shipment, logisticsApi, statusLabel } from "@/lib/api";

export default function DashboardPage() {
  const [kpis, setKpis] = useState<DashboardKpis | null>(null);
  const [shipments, setShipments] = useState<Shipment[]>([]);
  const [routes, setRoutes] = useState<RoutePlan[]>([]);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([logisticsApi.dashboard(), logisticsApi.shipments(), logisticsApi.routes()])
      .then(([k, s, r]) => {
        setKpis(k);
        setShipments(s.slice(0, 6));
        setRoutes(r.slice(0, 3));
      })
      .catch((e) => setError(String(e.message || e)));
  }, []);

  return (
    <>
      <div className="topbar">
        <div>
          <h1>Pilotage logistique</h1>
          <p>Vue temps réel flotte, livraisons et tournées optimisées.</p>
        </div>
      </div>

      {error && (
        <div className="error">
          API inaccessible ({error}). Lancez le backend : <code>dotnet run</code> sur :5015
        </div>
      )}

      {kpis && (
        <div className="kpis">
          <div className="kpi"><div className="v">{kpis.vehiclesOnRoute}/{kpis.vehiclesTotal}</div><div className="l">Véhicules en tournée</div></div>
          <div className="kpi"><div className="v">{kpis.shipmentsPending}</div><div className="l">En attente</div></div>
          <div className="kpi"><div className="v">{kpis.shipmentsInTransit}</div><div className="l">En transit</div></div>
          <div className="kpi"><div className="v">{kpis.onTimeRatePercent}%</div><div className="l">Taux à l&apos;heure</div></div>
          <div className="kpi"><div className="v">{kpis.driversAvailable}</div><div className="l">Chauffeurs libres</div></div>
          <div className="kpi"><div className="v">{kpis.shipmentsDelayed}</div><div className="l">Retards</div></div>
          <div className="kpi"><div className="v">{kpis.avgFuelPercent}%</div><div className="l">Carburant moyen</div></div>
          <div className="kpi"><div className="v">{kpis.activeRoutes}</div><div className="l">Tournées actives</div></div>
        </div>
      )}

      <div className="grid-2">
        <section className="panel">
          <h2>Dernières livraisons</h2>
          <table className="table">
            <thead>
              <tr><th>Réf.</th><th>Client</th><th>Trajet</th><th>Statut</th></tr>
            </thead>
            <tbody>
              {shipments.map((s) => (
                <tr key={s.id}>
                  <td>{s.reference}</td>
                  <td>{s.client}</td>
                  <td>{s.origin} → {s.destination}</td>
                  <td><span className={`badge ${badgeClass(s.status)}`}>{statusLabel(s.status, "shipment")}</span></td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>
        <section className="panel">
          <h2>Tournées intelligentes</h2>
          {routes.length === 0 ? (
            <p style={{ color: "var(--muted)" }}>Aucune tournée — lancez l’optimisation IA.</p>
          ) : (
            <div className="cards">
              {routes.map((r) => (
                <article key={r.id} className="card">
                  <h3>{r.name}</h3>
                  <p>{r.distanceKm} km · {r.durationMin} min · score {r.score}</p>
                  <p>{r.shipmentIds.length} colis · {r.stops.length} arrêts</p>
                </article>
              ))}
            </div>
          )}
        </section>
      </div>
    </>
  );
}

function badgeClass(status: number | string) {
  const s = typeof status === "number" ? status : -1;
  if (s === 3) return "ok";
  if (s === 4) return "delay";
  if (s === 2) return "warn";
  return "muted";
}
