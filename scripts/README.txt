LD - Cornici 2.0.1
==================

ITALIANO
--------
Requisiti: Windows 10 (versione 1607 o successiva) o Windows 11, 64 bit.
Non serve installare nulla: il runtime .NET e' incluso nella cartella.

Installazione (consigliata)
Doppio clic su "LD-Cornici-2.0.1-Setup.exe" e segui la procedura. Non servono i diritti di
amministratore. Il programma si trova poi nel menu Start e si disinstalla da
Impostazioni > App. Se compare SmartScreen: Ulteriori informazioni, "Esegui comunque".

Uso senza installazione (zip)
1. Estrai TUTTO lo zip in una cartella normale (per esempio C:\LD-Cornici).
   Non avviare il programma dall'interno dello zip.
2. Se Windows segnala che il file e' bloccato: clic destro sullo zip PRIMA di estrarlo,
   Proprieta', spunta "Sblocca", OK. Poi estrai.
3. Doppio clic su "LD - Cornici.exe".
   Se compare "Windows ha protetto il PC" (SmartScreen): Ulteriori informazioni,
   poi "Esegui comunque". Il programma non e' firmato digitalmente.
4. Per verificare il download: il file .sha256 accanto allo zip contiene l'impronta
   SHA-256 (in PowerShell: Get-FileHash .\LD-Cornici-2.0.1-win-x64-folder.zip).

Nomi dei file delle foto
Nome, squadra e statistiche si leggono dal nome del file:
    Nome_Squadra_DataNascita_Peso_Altezza.jpg
Esempio: Mario Rossi_Lions_15-03-2008_72_178.jpg
Se il nome del file non ha underscore, tutto il nome e' il nome del giocatore.
Il pulsante "?" nel programma spiega le regole.

Impostazioni
Le impostazioni (posizioni dei testi, font, colori) sono salvate per utente in
%LOCALAPPDATA%\LD. Le impostazioni della versione 1.9.0 non vengono importate.
Per ripartire dai valori predefiniti, chiudi il programma e cancella quella cartella.

Rimozione
Cancella la cartella del programma e la cartella delle impostazioni.

ENGLISH
-------
Requirements: Windows 10 (version 1607 or later) or Windows 11, 64-bit.
Nothing to install: the .NET runtime is inside the folder.
Run "LD-Cornici-2.0.1-Setup.exe" (no administrator rights needed), or unzip the whole package and run "LD - Cornici.exe". The program is not code-signed,
so SmartScreen may warn: More info, then Run anyway. The .sha256 file next to the zip
holds its SHA-256 hash. Photo file names must look like
Name_Team_BirthDate_Weight_Height.jpg (see the "?" button in the program).
Settings are stored in %LOCALAPPDATA%\LD. Delete that folder to reset them.