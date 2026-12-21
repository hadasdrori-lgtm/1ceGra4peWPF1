# IceGrape WPF

This is the standalone WPF client. It does not reference or merge the original API/ViewModel projects. It communicates with the original ASP.NET Core API over HTTP.

## Requirements
- Windows 10/11
- Visual Studio 2022 with the .NET desktop development workload
- .NET 8 SDK
- The original `1ceGra4pe` repository beside this project (the API reads its Access database)
- Microsoft Access Database Engine / ACE OLE DB provider compatible with the API process architecture

## Start the application
1. Open the original `1ceGra4pe.sln` in Visual Studio.
2. Set `1cegr4apeAPI` as the startup project.
3. Run the API using the **http** launch profile. It should listen at `http://localhost:5125`.
4. Confirm the API is responding by opening `http://localhost:5125/swagger`.
5. Open `1ceGra4peWPF.sln` from this folder in a second Visual Studio window and run the WPF project.

The WPF client uses these existing API actions: `SelectAllPersons`, `InsertAPerson`, `SelectAllSongs`, `SelectAllSongLines`, and `SelectAllChordEvents`.

## Important notes
- Login currently compares the supplied password with `PersonTbl.Passw`, because that is how the existing database/API model stores it. This is not secure password storage; a production app should use password hashing and proper authentication.
- Song lyrics and chords appear only when matching records exist in `SongLineTbl` and `ChordEventTbl` for the selected song.
- The API uses `Microsoft.ACE.OLEDB.12.0` and a local `.accdb` database. If the API cannot open the database, fix the ACE provider/connection string in the original API/ViewModel project; the WPF client cannot bypass that server-side dependency.
- The API and WPF app must run on the same computer for the current `localhost` URL. If the API runs elsewhere, change `ApiClient.BaseUrl`.
