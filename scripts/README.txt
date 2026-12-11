LD - Cornici 3.0.2
==================

ITALIANO
--------
Requisiti: Windows 10 (versione 1903 o successiva) o Windows 11.
Serve .NET Framework 4.8: e' gia' incluso in queste versioni di Windows.
Su Windows 10 precedente alla 1903 va installato prima:
https://dotnet.microsoft.com/download/dotnet-framework/net48

Installazione (consigliata)
Doppio clic su "LD-Cornici-3.0.2-Setup.exe" e segui la procedura. Non servono i diritti di
amministratore. Il programma si trova poi nel menu Start e si disinstalla da
Impostazioni > App. Se compare SmartScreen: Ulteriori informazioni, "Esegui comunque".
Il programma di installazione sostituisce anche la versione 2.0.0, se presente.

Uso senza installazione (zip)
1. Estrai TUTTO lo zip in una cartella normale (per esempio C:\LD-Cornici).
   Non avviare il programma dall'interno dello zip.
2. Se Windows segnala che il file e' bloccato: clic destro sullo zip PRIMA di estrarlo,
   Proprieta', spunta "Sblocca", OK. Poi estrai.
3. Doppio clic su "LD - Cornici.exe".
   Se compare "Windows ha protetto il PC" (SmartScreen): Ulteriori informazioni,
   poi "Esegui comunque". Il programma non e' firmato digitalmente.
4. Per verificare il download: il file .sha256 accanto allo zip contiene l'impronta
   SHA-256 (in PowerShell: Get-FileHash .\LD-Cornici-3.0.2.zip).

Nomi dei file delle foto
Nome, squadra e statistiche si leggono dal nome del file:
    Nome_Squadra_DataNascita_Peso_Altezza.jpg
Esempio: Mario Rossi_Lions_15-03-2008_72_178.jpg
Se il nome del file non ha underscore, tutto il nome e' il nome del giocatore.
Il pulsante "?" nel programma spiega le regole.

Impostazioni
Le impostazioni (posizioni dei testi, font, colori) sono salvate per utente in
%LOCALAPPDATA%\LD. Con un aggiornamento da 3.0.0 o successive le impostazioni vengono mantenute. Quelle di 1.9.0 e 2.0.0 non vengono importate: al primo avvio si usano i valori predefiniti.

Guida rapida (PDF): nella pagina della release su GitHub, file LD-Cornici-Guida-Rapida.pdf.

Rimozione
Se installato: Impostazioni > App. Se da zip: cancella la cartella del programma.

ENGLISH
-------
Requirements: Windows 10 (version 1903 or later) or Windows 11. .NET Framework 4.8 is
already part of them. On Windows 10 before 1903 install it first:
https://dotnet.microsoft.com/download/dotnet-framework/net48
Run "LD-Cornici-3.0.2-Setup.exe" (no administrator rights needed; it also replaces version
2.0.0), or unzip the whole package and run "LD - Cornici.exe". The program is not
code-signed, so SmartScreen may warn: More info, then Run anyway. The .sha256 file next to
the zip holds its SHA-256 hash. Photo file names must look like
Name_Team_BirthDate_Weight_Height.jpg (see the "?" button in the program).
Settings are stored in %LOCALAPPDATA%\LD. Delete that folder to reset them.
Quick start guide (PDF, Italian): attached to the GitHub release as LD-Cornici-Guida-Rapida.pdf.
