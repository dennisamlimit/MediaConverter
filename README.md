# MediaConverter Studio

Du brauchst die Tonspur aus einem Video als MP3 oder willst aus ein paar Bildern ein GIF basteln? Mit MediaConverter Studio geht beides direkt im Windows-Terminal. Du klickst dich mit den Pfeiltasten durchs Menü und bestätigst mit Enter.

## So legst du los

1. Auf einem Windows-PC mit x64-Prozessor brauchst du Visual Studio mit der Workload **.NET-Desktopentwicklung** und dem **.NET Framework 4.8 Developer Pack**.
2. Klone das Repo oder lade es als ZIP herunter und entpacke es.
3. Öffne `MediaConverter.sln` in Visual Studio und drück **F5**.

Probier zum Einstieg **Bilder konvertieren** aus. Wähl ein Foto über den Dateidialog aus oder zieh es ins Terminal. Dann suchst du dir das Zielformat aus, etwa PNG oder WebP. Fehlt ein Tool, fragt die App vor dem Download nach. Dein fertiges Bild findest du über **Bibliothek → Output öffnen**.

## Was sonst noch geht

- **Audio & Video konvertieren** wandelt lokale Dateien um, zum Beispiel ein Video in MP3 oder eine WAV-Datei in FLAC.
- Im **GIF Studio** legst du die Reihenfolge deiner Bilder fest und stellst Größe, Tempo und Endlosschleife ein.
- Unter **Downloads** kannst du einzelne Links oder ganze Playlists verarbeiten. Bei öffentlichen Spotify-Links liest spotDL die Titelinfos und sucht dazu passende Aufnahmen auf anderen Plattformen.
- Unter **Sounds & Soundbuttons → Myinstants** kannst du einen Soundbutton-Link oder einen direkten Myinstants-MP3-Link einfügen.

## Wo landet das alles?

Deine fertigen Dateien landen standardmäßig im Ordner `MediaConverter` unter **Musik**. Über **Einstellungen → Speicherort ändern** suchst du dir einen anderen Platz aus. Einstellungen, Verlauf und Zusatztools liegen unter `%LOCALAPPDATA%\MediaConverter`.

Je nach Funktion holt sich die App FFmpeg und FFprobe, yt-dlp, Deno oder spotDL. Downloads kannst du mit **Strg+C** abbrechen. Angefangene Dateien können dabei im Zielordner liegen bleiben. Lade nur Inhalte herunter, für die du die Erlaubnis hast.

## MediaConverter Studio

Das Projekt darf kostenlos genutzt, verändert und weiterentwickelt verwendet werden.
