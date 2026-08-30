# GrabThrow (Grab & Throw) System Setup Guide

## Overview

Die Grab-and-Throw-Mechanik ermöglicht es dem Spieler, Objekte zu greifen und in Ziele zu werfen, synchronisiert mit dem Beatmap-Rhythmus.

## System Components

### 1. **GrabThrowObject** (Scriptable Component)

- **Datei**: `Assets/Beat Rush/Scripts/Gameplay/GrabThrow/GrabThrowObject.cs`
- **Zweck**: Kontrolliert ein Objekt, das gegriffen und geworfen werden kann
- **States**:
  - **Approaching**: Objekt fliegt zum Spieler
  - **Grabbable**: Innerhalb des Catch-Windows - kann gegriffen werden (gelbe Farbe)
  - **Held**: Wird vom Spieler gehalten (orange)
  - **Thrown**: Wurde losgelassen und fliegt zum Ziel (grün)
  - **Resolved**: Mission erfolgreich oder gescheitert

### 2. **GrabThrowTarget** (Ziel)

- **Datei**: `Assets/Beat Rush/Scripts/Gameplay/GrabThrow/GrabThrowTarget.cs`
- **Zweck**: Definiert das Zielgebiet, in das Objekte geworfen werden müssen
- **Requirements**:
  - Muss einen **Collider mit "Is Trigger" aktiviert** haben
  - Kann mehrere GrabThrowObjects gleichzeitig verarbeiten

### 3. **BeatSpawner** (Erzeuger)

- **Datei**: `Assets/Beat Rush/Scripts/Gameplay/BeatSpawner.cs`
- **Zweck**: Spawnt GrabThrow-Objekte basierend auf der Beatmap

## Setup Checklist

### ✓ Prefabs konfigurieren

1. **GrabThrowOrb.prefab** öffnen: `Assets/Beat Rush/Prefabs/GrabThrow/GrabThrowOrb.prefab`
2. Sicherstellen, dass folgende Komponenten vorhanden sind:
   - ✓ `GrabThrowObject` (Script)
   - ✓ `XRGrabInteractable` (XR Interaction Toolkit)
   - ✓ `Rigidbody` (mit **isKinematic = true** initial)
   - ✓ `Collider` (z.B. SphereCollider)
   - ✓ `Renderer` (Material für visuelle Rückmeldung)

### ✓ Szene einrichten

1. **GrabThrowTarget** in der Szene platzieren:

   ```
   - Create Empty GameObject
   - Name: "GrabThrowTarget"
   - Add Component: GrabThrowTarget
   - Add Component: Collider (z.B. SphereCollider)
   - Set Collider "Is Trigger" = true
   - Optional: Add visual child object
   ```

2. **BeatSpawner konfigurieren**:
   - `grabThrowPrefab` = GrabThrowOrb.prefab
   - `grabThrowTarget` = das erstellte Target GameObject
   - `grabDistance` = 0.75 (Distanz vor dem Spieler, wo Objekte gegriffen werden)
   - `defaultGrabWindowBeats` = 2 (Beats, in denen Objekt gegriffen werden kann)
   - `defaultThrowWindowBeats` = 4 (Beats, die zum Werfen verfügbar sind)

### ✓ Beatmap hinzufügen

Die Beatmap muss GrabThrow-Events enthalten:

```json
{
  "beats": [
    {
      "col": 2,
      "row": 1,
      "action": "grabThrow", // WICHTIG: muss "grabThrow" sein
      "hand": "any", // any, left, oder right
      "grabWindowBeats": 2, // optional
      "throwWindowBeats": 4, // optional
      "scoreValue": 2 // optional
    }
  ]
}
```

## Testing

### Debug-Mode aktivieren

1. Im Hierarchy die BeatSpawner GameObject auswählen
2. In der Console während des Spiels werden detaillierte Logs angezeigt:
   ```
   BeatSpawner: Spawned GrabThrow object...
   GrabThrowObject: Now grabbable!
   GrabThrowObject: Successfully grabbed...
   GrabThrowObject: Thrown with velocity...
   ```

### Häufige Probleme

#### Problem: Objekte spawnen nicht

- Lösungen:
  - [ ] Beatmap enthält keine `"grabThrow"` action
  - [ ] `grabThrowPrefab` ist null in BeatSpawner
  - [ ] Beatmap-Datei wird nicht geladen (Check Console)

#### Problem: Kann nicht greifen

- Lösungen:
  - [ ] `XRGrabInteractable` ist nicht konfiguriert
  - [ ] Catch-Window ist zu klein (erhöhe `grabWindowBeats`)
  - [ ] Hand-Matching falschemm (überprüfe `"hand"` in Beatmap vs. `requiredHand`)
  - [ ] XR Input nicht richtig konfiguriert

#### Problem: Werfen funktioniert nicht

- Lösungen:
  - [ ] Rigidbody wird nicht zu kinematic=false gesetzt
  - [ ] XRGrabInteractable gibt keine Velocity weiter
  - [ ] Wurfgeschwindigkeit ist zu niedrig (`minimumThrowSpeed`)
  - [ ] Ziel-Collider ist nicht als Trigger aktiviert

#### Problem: Punkte werden nicht registriert

- Lösungen:
  - [ ] `ScoreManager` ist nicht in der Szene
  - [ ] `GrabThrowTarget.TryAccept()` wird nicht aufgerufen
  - [ ] `objectRigidbody.linearVelocity.magnitude < minimumThrowSpeed`

## Color States (Visuelle Rückmeldung)

| Color     | State       | Bedeutung                 |
| --------- | ----------- | ------------------------- |
| 🔵 Blau   | Approaching | Objekt fliegt zum Spieler |
| 🟡 Gelb   | Grabbable   | Jetzt greifen!            |
| 🟠 Orange | Held        | Wird gehalten             |
| 🟢 Grün   | Thrown      | Wurde geworfen            |

## Performance Tipps

- GrabThrowObjects werden nach erfolgreichem Throw zerstört
- Bei Fehlschlag (Miss) auch zerstört → kein Memory-Leak
- Maximal sollten ~5-10 GrabThrow-Objekte gleichzeitig aktiv sein

## Siehe auch

- `GrabThrowDebugger.cs` - Automatische Validierung der Einrichtung
- `BeatSpawnerSetupValidator.cs` - Weitere Setup-Überprüfungen
- `grabthrow-test.json` - Test-Beatmap mit mehreren GrabThrow-Events

## Kontakt / Fehler?

Wenn etwas nicht funktioniert:

1. Kontrolliere die Console (Window > General > Console)
2. Führe Validierungs-Scripts aus
3. Überprüfe die Logs mit detaillierten Timing-Informationen
