"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import "./globals.css";

const links = [
  { href: "/", label: "Dashboard" },
  { href: "/fleet", label: "Flotte & chauffeurs" },
  { href: "/shipments", label: "Livraisons" },
  { href: "/routes", label: "Tournées IA" },
];

export default function RootLayout({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  return (
    <html lang="fr">
      <body>
        <div className="shell">
          <aside className="sidebar">
            <div className="brand">
              SmartLogistics
              <span>.NET 8 · Next.js · Transport intelligent</span>
            </div>
            <nav className="nav">
              {links.map((l) => (
                <Link key={l.href} href={l.href} className={pathname === l.href ? "active" : ""}>
                  {l.label}
                </Link>
              ))}
            </nav>
          </aside>
          <main className="main">{children}</main>
        </div>
      </body>
    </html>
  );
}
