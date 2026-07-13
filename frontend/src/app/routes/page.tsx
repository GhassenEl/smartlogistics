"use client";

import { useEffect, useState } from "react";
import { RoutePlan, logisticsApi } from "@/lib/api";

export default function RoutesPage() {
  const [routes, setRoutes] = useState<RoutePlan[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [ok, setOk] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const load = () =>
    logisticsApi
      .routes()
      .then(setRoutes)
      .catch((e) => setError(String(e.message || e)));

  useEffect(() => {
    load();
  }, []);

  async function optimize() {
    setLoading(true);
    setError(null);
    setOk(null);
    try {
      const plans = await logisticsApi.optimize();
      setOk(`${plans.length} tournée(s) générée(s) par le moteur IA (nearest-neighbor + scoring flotte).`);
      await load();
    } catch (e) {
      setError(String((e as Error).message || e));
    } finally {
      setLoading(false);
    }
  }

  return (
    <>
      <div className="topbar">
        <div>
          <h1>Tournées intelligentes</h1>
          <p>Optimisation automatique : capacité véhicule, priorité colis, distance Haversine.</p>
        </div>
        <div className="actions">
          <button className="primary" onClick={optimize} disabled={loading}>
            {loading ? "Optimisation…" : "Lancer optimisation IA"}
          </button>
        </div>
      </div>
      {error && <div className="error">{error}</div>}
      {ok && <div className="okbox">{ok}</div>}

      <div className="cards">
        {routes.map((r) => (
          <article key={r.id} className="card">
            <h3>{r.name}</h3>
            <p>ID {r.id} · véhicule {r.vehicleId} · chauffeur {r.driverId}</p>
            <p><strong>{r.distanceKm} km</strong> · {r.durationMin} min · score {r.score}</p>
            <p>{r.shipmentIds.length} livraison(s)</p>
            <ol style={{ margin: "0.5rem 0 0", paddingLeft: "1.1rem", color: "var(--muted)", fontSize: "0.84rem" }}>
              {r.stops.map((s) => (
                <li key={`${r.id}-${s.order}`}>{s.label}</li>
              ))}
            </ol>
          </article>
        ))}
      </div>
      {routes.length === 0 && !error && (
        <section className="panel">
          <p style={{ margin: 0, color: "var(--muted)" }}>
            Aucune tournée pour l’instant. Cliquez sur « Lancer optimisation IA ».
          </p>
        </section>
      )}
    </>
  );
}
