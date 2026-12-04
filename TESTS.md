# TESTS – WinterTargets

## Testrunden

| Nr. | Bereich | Vorgehen | Erwartetes Ergebnis | Tatsächliches Ergebnis |
|---|---|---|---|---|
| Test 01 | Punktewerte | Einen Schneemann-Snoopy, ein Geschenk-Snoopy und einen Eisblock-Snoopy anklicken und jedes Mal den Punktestand ansehen. | Schneemann-Snoopy +10, Geschenk-Snoopy +20, Eisblock-Snoopy −10 | Wie erwartet |
| Test 02 | Punktewerte (Grenzfall) | Gleich zu Beginn, wenn der Punktestand auf 0 steht, einen Eisblock treffen. | Der Punktestand zeigt −10 an und es erscheint kein Fehler in der Console. | Wie erwartet |
| Test 03 | Spawn-Verteilung | Eine Runde (60 Sekunden) verfolgen und grob mitzählen, welche Ziele erscheinen. | Am meisten spawnen Snoopy-Schneemänner, Snoopy-Eisblöcke etwas weniger, Snoopy-Geschenke tauchen nur selten auf. | Wie erwartet |
| Test 04 | Bewegung | Mehrere Ziele beobachten, auch jene am Bildschirmrand. | Ziele bewegen sich, prallen am Rand ab, bleiben im sichtbaren Bereich und sind anklickbar. |  wie erwartet, kein einziges Ziel verschwindet am Rand des Bildschirms |
| Test 05 | Countdown | Eine Runde starten und die Zeit/Countdown beobachten und näher betrachten. | Die Zeit läuft von 60 auf 0, danach erscheint das Ergebnis. Nach dem Rundenende kommen keine neuen Ziele mehr. |  Wie erwartet |
| Test 06 | Rundenende (Grenzfall) | In den letzten Sekunden ein Ziel anvisieren und genau bei 0 anklicken bzw. nach dem Ende weiterklicken. | Nach dem Ende werden keine Punkte mehr gezählt, alle Ziele verschwinden und es ertönt kein Schuss-/Failsound mehr. |  Wie erwartet |
| Test 07 | Neustart | Nach dem Rundenende die Taste **R** drücken. | Die Zeit wird auf 60 zurückgesetzt, die Punkte fallen wieder auf 0, Ergebnistext und Gewinnbild verschwinden und die Ziele erscheinen wieder. |  wie erwartet |
| Test 08 | Treffer-Feedback (Grenzfall) | Ein Ziel kurz bevor es von selbst verschwindet (nach ca. 1,9 s) treffen. | Ein Treffer-Sound ertönt und die Animation (größer werden + ausblenden) läuft vollständig ab. |  vor dem Fix: Animation wurde abgeschnitten (siehe unten) –  nach dem Fix wie erwartet |
| Test 09 | Erneutes Öffnen des Unity-Projekt | Unity schließen, das Projekt neu öffnen und Play drücken. | Das Spiel startet ohne Fehler in der Console. |  wie erwartet |

## Gefundener Fehler und Behebung

**Fehler (Test 08):** Wenn man ein Ziel kurz vor Ablauf seiner Lebensdauer (2 s) getroffen hat, wurde die Trefferanimation abgeschnitten. Das Ziel verschwand mitten in der Animation.

**Ursache:** In `Target.Start()` wurde `Destroy(gameObject, lifeTime)` aufgerufen. Das verzögerte Löschen läuft auch dann weiter, wenn das Ziel getroffen wird, und kann nicht abgebrochen werden.

**Behebung:** Statt `Destroy(gameObject, lifeTime)` wird jetzt `Invoke("Disappear", lifeTime)` verwendet. Bei einem Treffer stoppt `CancelInvoke("Disappear")` in `OnMouseDown()` diesen Timer. Das Ziel wird dann erst am Ende von `HitAnimation()` gelöscht.

**Überprüfung:** Test 08 wurde nach dem Fix mehrmals durchgeführt. Zusätzlich wurde zum Testen die Life Time beim Prefab kurz auf 0.5 gestellt, damit man öfter knapp vor dem Ablauf trifft. Die Animation läuft jetzt jedes Mal vollständig ab, bevor das Ziel verschwindet.

## Ergebnis

Alle Testfälle wurden erfolgreich bestanden. Der Fehler aus Test 08 wurde behoben und erneut getestet.
