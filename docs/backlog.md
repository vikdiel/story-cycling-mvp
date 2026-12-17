# Backlog – Anforderungen Story Cycling

Laufende Anforderungsliste für die App. Quelle der ersten Einträge: Testfahrt am 17.12.2026
(iPad, Wahoo KICKR Core, Zwift Click, Polar H10).

## Regeln für Agenten

- Eine Anforderung ist erst fertig, wenn **alle** ihre Aufgaben und Akzeptanzkriterien erfüllt sind.
- Erledigtes abhaken: `- [ ]` → `- [x]`, dahinter Kurz-Hash des Commits, z. B. `- [x] … (a1b2c3d)`.
- Was nur offline/im Editor geprüft ist, bekommt den Zusatz `(Gerätetest offen)` und bleibt beim
  Akzeptanzkriterium unabgehakt, bis es auf dem iPad bestätigt ist.
- Neue Anforderungen unten anhängen, fortlaufend nummeriert (ANF-08, ANF-09 …), gleiches Schema:
  IST / SOLL / Aufgaben / Akzeptanzkriterien (Gherkin: Angenommen / Wenn / Dann).
- Entscheidungen zu offenen Fragen trifft Viktor; Agenten notieren Fragen unter „Offene Punkte“.

## Übersicht

| ID | Thema | Priorität |
| --- | --- | --- |
| ANF-07 | Leistungsanzeige plausibilisieren | 1 |
| ANF-01 | Zwift Click steuert ERG-Zielleistung | 2 |
| ANF-04 | Display während der Fahrt wach halten | 3 |
| ANF-03 | Aktive Fahrzeit im Panel | 4 |
| ANF-05 | Modernes, weiches UI (Theme) | 5 |
| ANF-06 | Menü „Geräte & Atmosphäre“ neu gestalten | 6 |
| ANF-02 | Wahoo-Panel 20 % größer | 7 |

---

## ANF-01 Zwift Click steuert ERG-Zielleistung

**IST:** Beim Test schalten die Plus/Minus-Tasten des Zwift Click Gänge. Im ERG-Modus soll damit die
Zielleistung verstellt werden. Im Code ist das bereits vorgesehen (`TrainerControl.OnClick` →
`AddErg(±10)`), auf dem Gerät aber noch nicht bestätigt.

**SOLL:**

| Modus | Plus | Minus |
| --- | --- | --- |
| ERG | Zielleistung +10 W | Zielleistung −10 W |
| SIM | Gang schwerer (unverändert) | Gang leichter (unverändert) |
| Gänge | Gang schwerer (unverändert) | Gang leichter (unverändert) |

**Aufgaben**

- [ ] Prüfen, ob `CapeCrownDevices.Shift` in der aktiven Route-Szene mit `TrainerControl` verdrahtet ist
- [ ] Neuer Zielwert wird sofort per FTMS „Set Target Power“ an den KICKR gesendet
- [ ] Zielleistung ist im Panel sichtbar und aktualisiert sich bei jedem Tastendruck
- [ ] Grenzen 50–1000 W (wie `TrainerControl`) greifen
- [ ] Moduswechsel ändert die Tastenbelegung ohne Neuverbindung des Click
- [ ] Hinweistext im Gerätemenü zeigt im ERG-Modus „+ 10 W / − 10 W“

**Akzeptanzkriterien**

- [ ] ERG Plus
  ```gherkin
  Angenommen der Zwift Click und der KICKR sind verbunden und der ERG-Modus ist aktiv mit 170 W Zielleistung
  Wenn ich die Plus-Taste am Click drücke
  Dann beträgt die Zielleistung 180 W, der KICKR regelt auf 180 W und das Panel zeigt 180 W an
  ```
- [ ] SIM unverändert
  ```gherkin
  Angenommen der Zwift Click ist verbunden und der SIM-Modus ist aktiv
  Wenn ich die Plus-Taste am Click drücke
  Dann wird ein Gang schwerer geschaltet und keine Zielleistung verändert
  ```
- [ ] Untergrenze
  ```gherkin
  Angenommen der ERG-Modus ist aktiv mit 50 W Zielleistung
  Wenn ich die Minus-Taste am Click drücke
  Dann bleibt die Zielleistung bei 50 W
  ```

---

## ANF-02 Wahoo-Panel 20 % größer

**IST:** Das Panel mit den Fahrdaten (Leistung, Trittfrequenz usw.) ist auf dem iPad zu klein.

**SOLL:** Das gesamte Panel wird um 20 % skaliert: Container, Schrift, Icons und Abstände gleichmäßig.

**Aufgaben**

- [ ] Zentraler Skalierungsfaktor (z. B. `panelScale = 1.2`) statt Einzelanpassungen
- [ ] Panel überdeckt keine anderen HUD-Elemente und bleibt im Querformat vollständig sichtbar

**Akzeptanzkriterien**

- [ ] Größe
  ```gherkin
  Angenommen eine Fahrt läuft im Querformat auf dem iPad
  Wenn das Wahoo-Panel angezeigt wird
  Dann ist es inklusive Schrift um 20 % größer als bisher und überdeckt keine anderen Anzeigeelemente
  ```

---

## ANF-03 Aktive Fahrzeit im Panel

**IST:** Das Panel zeigt keine bisher gefahrene Zeit.

**SOLL:** Das Panel zeigt die aktive Fahrzeit im Format `hh:mm:ss`. Sie läuft nur, wenn tatsächlich
gefahren wird.

**Aufgaben**

- [ ] Zeit läuft bei Trittfrequenz > 0 oder Geschwindigkeit > 0
- [ ] Bei Stillstand pausiert sie nach 3 s (Konstante) und läuft beim nächsten Treten weiter
- [ ] Reset auf 00:00:00 erst bei einer neuen Fahrt
- [ ] Anzeige im Panel

**Akzeptanzkriterien**

- [ ] Pause bei Stillstand
  ```gherkin
  Angenommen eine Fahrt läuft und die aktive Fahrzeit steht bei 00:10:00
  Wenn ich 60 Sekunden aufhöre zu treten und das Rad stillsteht
  Dann zeigt die aktive Fahrzeit danach höchstens 00:10:03
  ```
- [ ] Weiterlaufen
  ```gherkin
  Angenommen die aktive Fahrzeit ist wegen Stillstand pausiert
  Wenn ich wieder trete
  Dann läuft die aktive Fahrzeit ab dem pausierten Wert weiter
  ```

---

## ANF-04 Display während der Fahrt wach halten

**IST:** Das iPad geht während der Fahrt nach der System-Sperrzeit in den Ruhezustand.
`CapeCrownMobileQuality` setzt zwar `SleepTimeout.NeverSleep`, hängt aber nur in den archivierten
Cape-Crown-Szenen und ist nicht abschaltbar.

**SOLL:** Einstellung „Display während der Fahrt aktiv halten“ (Schalter, Standard: an). Gilt nur
von Fahrtstart bis Fahrtende.

**Aufgaben**

- [ ] Schalter in den Einstellungen, gespeichert in `PlayerPrefs`
- [ ] Bei Fahrtstart `Screen.sleepTimeout = SleepTimeout.NeverSleep` (wenn Schalter an)
- [ ] Bei Fahrtende und beim Beenden der App `SleepTimeout.SystemSetting`
- [ ] Gilt für die aktive Route (Nordhoek) und alle über `RouteCatalog` erzeugten Szenen

**Akzeptanzkriterien**

- [ ] Während der Fahrt
  ```gherkin
  Angenommen die Einstellung „Display während der Fahrt aktiv halten“ ist an und eine Fahrt läuft
  Wenn das iPad länger als die System-Sperrzeit nicht berührt wird
  Dann bleibt das Display eingeschaltet
  ```
- [ ] Außerhalb der Fahrt
  ```gherkin
  Angenommen die Fahrt ist beendet und ich bin im Hauptmenü
  Wenn das iPad länger als die System-Sperrzeit nicht berührt wird
  Dann geht das Display wie gewohnt in den Ruhezustand
  ```

---

## ANF-05 Modernes, weiches UI (Theme)

**IST:** Panels und Buttons sind flächig grau, eckig und wirken wenig modern. Das Türkis der
Aktions-Buttons ist hart.

**SOLL:** Weicher, moderner Look über ein zentrales Theme für alle Menüs und HUD-Elemente.

| Element | Vorgabe |
| --- | --- |
| Ecken | Radius 16 px für Panels, 12 px für Buttons und Karten |
| Panel-Hintergrund | Dunkles Blaugrau, ca. 85 % deckend, wenn möglich leichter Blur dahinter |
| Karten | Etwas hellere Fläche als das Panel, weicher Schatten statt harter Kanten |
| Akzentfarbe | Gedämpftes Türkis/Mint nur für Primäraktionen und aktive Zustände |
| Statusfarben | Grün = verbunden, Gelb = sucht, Rot = getrennt |
| Typografie | Titel groß und fett, Labels normal, Hilfstexte kleiner und gedimmt; kein durchgehendes Versal |
| Buttons | Primär gefüllt in Akzentfarbe, sekundär als Outline oder transparente Fläche |

**Aufgaben**

- [ ] Zentrale Theme-Definition (z. B. ScriptableObject) für Farben, Radien, Schriftgrößen
- [ ] Alle Menüs und das Fahr-HUD auf das Theme umstellen
- [ ] Kontrast Text zu Hintergrund mindestens 4,5:1

**Akzeptanzkriterien**

- [ ] Theme überall
  ```gherkin
  Angenommen das neue Theme ist umgesetzt
  Wenn ich ein beliebiges Menü oder das Fahr-HUD öffne
  Dann haben alle Panels und Buttons abgerundete Ecken, nutzen die Theme-Farben und es gibt keine flächig grauen Standard-Elemente mehr
  ```

---

## ANF-06 Menü „Geräte & Atmosphäre“ neu gestalten

**IST** (Screenshot vom 17.12.2026):

- Geräte erscheinen doppelt: oben als Zeilen mit Buttons, darunter noch einmal als graue Liste.
- Der Zwift Click steht getrennt von den anderen Geräten weiter unten.
- Je Gerät zwei Buttons („… suchen“ und „Trennen“), auch wenn nur einer sinnvoll ist.
- Geräte und Atmosphäre (Musik, Lautstärke) sind optisch nicht getrennt.
- „Schließen“ ist ein großer Text-Button.

**SOLL / Aufgaben**

- [ ] Bereich „Geräte“: eine Karte pro Gerät in fester Reihenfolge – Trainer (KICKR Core),
      Herzfrequenz (Polar H10), Controller (Zwift Click)
- [ ] Karte: Icon, Gerätetyp, Gerätename, farbiger Statuspunkt mit Text (Verbunden / Sucht … / Getrennt)
- [ ] Ein Button je Karte: „Verbinden“ bei getrennt, „Trennen“ bei verbunden, Spinner beim Suchen
- [ ] Click-Karte zeigt die aktuelle Tastenbelegung (siehe ANF-01)
- [ ] Gefundene Geräte nur während der Suche als Auswahl in der betroffenen Karte; separate Liste entfällt
- [ ] Bereich „Atmosphäre“ klar abgesetzt: Szene, Musik-Schalter, Lautstärkeregler mit Icons
- [ ] Fußzeile klein und gedimmt: Steuerungshinweis und Musik-Credit (Kevin MacLeod, CC BY 4.0)
- [ ] Schließen als X-Icon oben rechts
- [ ] Gestaltung nach Theme aus ANF-05

**Akzeptanzkriterien**

- [ ] Status je Gerät
  ```gherkin
  Angenommen KICKR und Zwift Click sind verbunden und der Polar H10 ist getrennt
  Wenn ich das Menü „Geräte & Atmosphäre“ öffne
  Dann sehe ich drei Gerätekarten, KICKR und Click mit grünem Status und Button „Trennen“, den Polar H10 mit rotem Status und Button „Verbinden“
  ```
- [ ] Keine Dubletten
  ```gherkin
  Angenommen das Menü „Geräte & Atmosphäre“ ist geöffnet
  Wenn ich die Geräte prüfe
  Dann erscheint jedes Gerät genau einmal
  ```

---

## ANF-07 Leistungsanzeige plausibilisieren

**IST:** Die App zeigt z. B. 170 W an, die Belastung fühlt sich höher an. Unklar ist, ob der Wert dem
vom KICKR gemessenen entspricht oder ob die App ihn berechnet, glättet oder skaliert.

**SOLL:** Die angezeigte Leistung ist nachvollziehbar und stimmt mit dem Trainerwert überein.

**Aufgaben (Analyse)**

- [ ] Datenquelle dokumentieren: FTMS Indoor Bike Data oder Cycling Power Service? Werden beide vermischt?
- [ ] Prüfen, ob die App Leistung selbst aus Geschwindigkeit/Gang berechnet statt den Trainerwert zu nutzen
- [ ] Glättung offenlegen und festlegen (Vorschlag: 3-Sekunden-Mittel)
- [ ] Byte-Parsing prüfen: Leistung als signed 16 Bit, Little Endian, Flags-Feld korrekt ausgewertet
- [ ] Debug-Overlay im Entwicklermodus: Rohwert, angezeigter Wert, Datenquelle
- [ ] Ergebnis der Analyse hier unter der Anforderung notieren

**Validierung auf dem Rad (Viktor)**

- [ ] Spindown-Kalibrierung des KICKR in der Wahoo-App
- [ ] ERG 150 W und 200 W je 2 Minuten konstant fahren, Anzeige muss um den Zielwert pendeln
- [ ] Vergleich mit zweiter Quelle (Wahoo-App oder Radcomputer parallel)

**Akzeptanzkriterien**

- [ ] Genauigkeit im ERG
  ```gherkin
  Angenommen der ERG-Modus ist aktiv mit 200 W Zielleistung und ich fahre konstant
  Wenn ich 2 Minuten lang die Anzeige beobachte
  Dann liegt das 3-Sekunden-Mittel der angezeigten Leistung zwischen 190 W und 210 W
  ```
- [ ] Debug-Overlay
  ```gherkin
  Angenommen der Entwicklermodus ist aktiv
  Wenn eine Fahrt läuft
  Dann zeigt das Debug-Overlay Rohwert, angezeigten Wert und Datenquelle der Leistung
  ```

---

## Offene Punkte

- [ ] Soll langes Drücken am Click die Zielleistung schneller verändern (z. B. Wiederholung alle 0,5 s)?
- [ ] Pausenschwelle der aktiven Fahrzeit bestätigen (Annahme: 3 s)
- [ ] Gilt „Display aktiv halten“ auch, wenn die Fahrt manuell pausiert ist?
