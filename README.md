# SmartLogistics — Transport & logistique intelligente

Stack : **ASP.NET Core 8 (.NET)** + **Next.js 15**

## Fonctionnalités

- Dashboard KPI (flotte, livraisons, retards, carburant, taux à l’heure)
- Gestion véhicules & chauffeurs
- Création / suivi des livraisons
- **Optimisation IA de tournées** (scoring flotte + nearest-neighbor + distance Haversine)

## Démarrage

### Backend (.NET) — port 5015

```bat
cd backend
dotnet run
```

Swagger : http://localhost:5015/swagger  
Health : http://localhost:5015/api/health

### Frontend (Next.js) — port 3015

```bat
cd frontend
npm run dev -- -p 3015
```

App : http://localhost:3015

## API principales

| Méthode | Route | Description |
|---------|-------|-------------|
| GET | `/api/dashboard` | KPIs |
| GET | `/api/vehicles` | Flotte |
| GET | `/api/drivers` | Chauffeurs |
| GET/POST | `/api/shipments` | Livraisons |
| GET | `/api/routes` | Tournées |
| POST | `/api/routes/optimize` | Générer tournées intelligentes |

## Structure

```
smartlogistics/
  backend/     SmartLogistics.Api (.NET 8)
  frontend/    Next.js App Router
  README.md
```
