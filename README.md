# 📝 TodoManager (Blazor)

## 📌 Beschreibung

TodoManager ist eine Webanwendung, die mit **Blazor Server** entwickelt wurde und zur Verwaltung von Aufgaben (ToDo) dient.

Die Anwendung ermöglicht es Benutzern:
- Aufgaben zu erstellen
- Aufgaben zu bearbeiten
- Aufgaben zu löschen
- Aufgaben zu filtern, sortieren und zu durchsuchen

Jede Aufgabe enthält:
- Titel (Pflichtfeld)
- Beschreibung
- Status (Offen, In Bearbeitung, Erledigt)
- Priorität (Niedrig, Mittel, Hoch)
- Erstellungsinformationen (Benutzer + Datum)

---

## 🚀 Verwendete Technologien

- ASP.NET Core Blazor Server
- Entity Framework Core
- MariaDB (XAMPP)
- Bootstrap & Bootstrap Icons
- ASP.NET Identity (Authentifizierung)

---

## 🔐 Authentifizierung

Die Anwendung verwendet **ASP.NET Identity**:

- Registrierung (Register)
- Anmeldung (Login)
- Benutzerverwaltung
- Zugriffsschutz mit `[Authorize]`

---

## 🧱 Architektur

Das Projekt ist klar strukturiert:

- **Components (UI)** → Razor-Komponenten (Pages)
- **Services (Logik)** → Geschäftslogik (z. B. TaskService)
- **Data (Datenbank)** → DbContext + EF Core
- **Models** → Entitäten und Enums

---

## ⚙️ Hauptfunktionen

### ✔️ Aufgabenverwaltung
- Aufgabenliste anzeigen
- Neue Aufgabe erstellen
- Aufgabe bearbeiten
- Aufgabe löschen (mit Bestätigung)

### ✔️ Benutzeroberfläche (UI)
- Moderne Oberfläche mit Bootstrap
- Angepasstes Sidebar-Menü
- Dashboard auf der Startseite (Statistiken)
- Übersichtliche Darstellung

### ✔️ Filter & Sortierung
- Filter nach Status
- Sortierung nach:
  - Erstellungsdatum
  - Priorität
- Textsuche

---

## 🗄️ Datenbank

Verwendete Datenbank: **MariaDB (über XAMPP)**

Konfiguration in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;port=3306;database=todomanagerdb;user=root;password=;"
}