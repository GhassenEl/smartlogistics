"use client";

import { FormEvent, useEffect, useState } from "react";
import { Shipment, logisticsApi, statusLabel } from "@/lib/api";

export default function ShipmentsPage() {
  const [shipments, setShipments] = useState<Shipment[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [ok, setOk] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const load = () =>
    logisticsApi
      .shipments()
      .then(setShipments)
      .catch((e) => setError(String(e.message || e)));

  useEffect(() => {
    load();
  }, []);

  async function onSubmit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault();
    const fd = new FormData(e.currentTarget);
    setLoading(true);
    setError(null);
    setOk(null);
    try {
      await logisticsApi.createShipment({
        client: String(fd.get("client") || ""),
        origin: String(fd.get("origin") || "Entrepôt Tunis"),
        destination: String(fd.get("destination") || ""),
        weightKg: Number(fd.get("weightKg") || 100),
        priority: Number(fd.get("priority") || 2),
        originLat: 36.8065,
        originLng: 10.1815,
        destLat: 36.84,
        destLng: 10.2,
      });
      setOk("Livraison créée.");
      e.currentTarget.reset();
      await load();
    } catch (err) {
      setError(String((err as Error).message || err));
    } finally {
      setLoading(false);
    }
  }

  return (
    <>
      <div className="topbar">
        <div>
          <h1>Livraisons</h1>
          <p>Création et suivi des colis / missions de transport.</p>
        </div>
      </div>
      {error && <div className="error">{error}</div>}
      {ok && <div className="okbox">{ok}</div>}

      <section className="panel" style={{ marginBottom: "1rem" }}>
        <h2>Nouvelle livraison</h2>
        <form className="form" onSubmit={onSubmit}>
          <div className="form-row">
            <label>Client<input name="client" required placeholder="Ex: Carrefour Lac" /></label>
            <label>Destination<input name="destination" required placeholder="Ex: Ariana" /></label>
          </div>
          <div className="form-row">
            <label>Origine<input name="origin" defaultValue="Entrepôt Tunis" /></label>
            <label>Poids (kg)<input name="weightKg" type="number" min={1} defaultValue={250} /></label>
          </div>
          <label>
            Priorité
            <select name="priority" defaultValue={2}>
              <option value={1}>Haute</option>
              <option value={2}>Moyenne</option>
              <option value={3}>Basse</option>
            </select>
          </label>
          <div className="actions">
            <button className="primary" disabled={loading} type="submit">
              {loading ? "Création…" : "Créer la livraison"}
            </button>
          </div>
        </form>
      </section>

      <section className="panel">
        <h2>Liste des livraisons</h2>
        <table className="table">
          <thead>
            <tr>
              <th>Référence</th><th>Client</th><th>Trajet</th><th>Poids</th><th>Priorité</th><th>Statut</th>
            </tr>
          </thead>
          <tbody>
            {shipments.map((s) => (
              <tr key={s.id}>
                <td>{s.reference}</td>
                <td>{s.client}</td>
                <td>{s.origin} → {s.destination}</td>
                <td>{s.weightKg} kg</td>
                <td>{s.priority === 1 ? "Haute" : s.priority === 2 ? "Moyenne" : "Basse"}</td>
                <td><span className="badge">{statusLabel(s.status, "shipment")}</span></td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </>
  );
}
