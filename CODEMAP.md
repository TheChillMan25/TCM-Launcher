# TCM-Launcher — Codemap & Architektúra

> **Cél:** Ez a codemap gyors, token-takarékos kontextust biztosít LLM-ek és fejlesztők számára a projekt architektúrájáról, moduljairól, adatmodelljeiről és felelősségi köreiről anélkül, hogy a teljes kódbázist be kellene tölteni.

---

## 1. Technológiai Stack & Keretrendszerek

- **Célplatform:** .NET 10 (`net10.0-windows`), C# 14
- **UI Keretrendszer:** WPF (XAML + MVVM architektúra)
- **Adatbázis & ORM:** SQLite + Entity Framework Core 10 (`LauncherDBContext`)
- **Külső / Felhő szolgáltatások:**
  - Firebase (Firestore & Realtime Database / FirebaseAdmin) — felhasználók, barátok, értesítések, modpack adatok
  - CmlLib.Core / CmlLib.Core.Auth.Microsoft / CmlLib.Core.Installer.Forge — Minecraft verziók, profilok, Forge telepítés és indítás
  - WebView2 — Microsoft bejelentkezési autentikáció
  - Onova — Launcher automatikus frissítés
  - SevenZipSharp — Modpack és archívum kezelés

---

## 2. Könyvtárstruktúra & Rétegek

```
TCM-Launcher/
│
├── App.xaml / App.xaml.cs          # DI konténer (IServiceCollection), Single Instance kezelés (Mutex + NamedPipe), Tray Icon
├── MainWindow.xaml / .cs           # Főablak keret (Title bar, Navigation, Overlay panelek)
│
├── Core/
│   ├── DBContext/
│   │   └── LauncherDBContext.cs    # EF Core DB kontextus (SQLite: GameProfiles, AppSettings, Server, Versions, stb.)
│   └── Utils/                      # Segédosztályok
│       ├── Constants.cs            # Alkalmazás szintű konstansok
│       ├── Logger.cs               # Fájl alapú naplózás
│       ├── NetworkUtil.cs          # Hálózati ellenőrzések / helper metódusok
│       ├── PathUtils.cs            # Mappaelérések (.minecraft, launcher gyökér, export, stb.)
│       └── Converters/             # XAML ValueConverter-ek (Playtime, Booleans, Visibility, stb.)
│
├── Interfaces/                     # Szolgáltatás interfészek (DI regisztrációhoz és laza csatoláshoz)
│   ├── IAppSettingsService.cs      # Alkalmazásbeállítások mentése/lekérése
│   ├── IBackendService.cs          # API / backend elérés
│   ├── IDownloadService.cs         # Fájlletöltések kezelése és állapotkövetés
│   ├── IDownloadedModpacksService.cs # Letöltött modpackek nyilvántartása
│   ├── IFirebaseService.cs         # Firestore/Firebase műveletek (profilok, barátok, modpackek)
│   ├── IGameProfileService.cs      # Helyi játékprofilok CRUD műveletei
│   ├── ILauncherService.cs         # Minecraft indítása (CmlLib integráció), folyamatfigyelés
│   ├── IMicrosoftService.cs        # Microsoft/Xbox Live fiókkezelés és autentikáció
│   ├── IOverlayService.cs          # Popupok, modális ablakok, oldalsó panelek kezelése
│   ├── IProfileModService.cs       # Profilhoz tartozó modok kezelése (.jar fájlok, ki/bekapcsolás)
│   ├── IProfileSettingsService.cs  # Profil-specifikus beállítások (JVM paraméterek, RAM)
│   ├── IServerService.cs           # Mentett szerverek és szerverstátusz (MineStat)
│   └── IVersionService.cs          # Minecraft és Forge verziók lekérdezése/gyorsítótárazása
│
├── Services/                       # Az interfészek konkrét implementációi
│   ├── AppSettingsService.cs
│   ├── BackendService.cs
│   ├── DownloadService.cs
│   ├── DownloadedModpacksService.cs
│   ├── FirebaseService.cs
│   ├── GameProfileService.cs
│   ├── LauncherService.cs
│   ├── MicrosoftService.cs
│   ├── OverlayService.cs
│   ├── ProfileModService.cs
│   ├── ProfileSettingsService.cs
│   ├── ServerService.cs
│   └── VersionsService.cs
│
├── Model/
│   ├── DB/                         # EF Core adatbázis entitások
│   │   ├── AppMetaData.cs          # Alkalmazás metaadatok
│   │   ├── AppSettings.cs          # Globális beállítások (pl. Java elérési út, alapértelmezett RAM)
│   │   ├── GameProfile.cs          # Játékprofil (verzió, típus, ikon, modpack hivatkozás, játékidő)
│   │   ├── ProfileSettings.cs      # Profil egyedi beállításai (RAM min/max, felbontás, JVM argumentumok)
│   │   ├── Server.cs               # Mentett szerverek adatai (IP, port, név)
│   │   └── Versions/
│   │       ├── VersionBase.cs      # Verzió alaposztály
│   │       ├── VanillaVersion.cs   # Vanilla MC verzió
│   │       └── ForgeVersion.cs     # Forge modloader verzió
│   ├── Mods/
│   │   └── ProfileModInfo.cs       # Mod metaadatok (.jar, név, verzió, státusz)
│   ├── FirebaseClasses.cs          # Firebase DTO-k (felhasználók, barátok, felhő modpackek)
│   └── UpdateData.cs               # Frissítési adatok DTO
│
├── MVVM/
│   ├── RelayCommand.cs             # ICommand megvalósítás (CanExecute, Execute delegáltakkal)
│   └── ViewModel/
│       └── ViewModelBase.cs        # INotifyPropertyChanged alaposztály
│
├── ViewModel/                      # MVVM ViewModel réteg
│   ├── MainWindowViewModel.cs      # Főablak állapota, nézetváltások, overlay-ek koordinálása
│   ├── SelectableFriendViewModel.cs# Barátválasztó logika
│   └── UserControls/
│       ├── ProfilesViewModel.cs          # Profilok listája, keresés, szűrés
│       ├── ProfileDetailsViewModel.cs    # Kiválasztott profil részletei, indítás, modlista
│       ├── AddContentViewModel.cs        # Új tartalom (modok, modpackek) keresése/hozzáadása
│       ├── AppSettingsViewModel.cs       # Beállítások oldal
│       ├── SearchedModDetailsViewModel.cs# Keresett mod részletei, verziói
│       ├── ControlItems/                 # Kisebb vezérlők ViewModeljei (kártyák, elemek)
│       │   ├── FriendViewModel.cs
│       │   ├── ModpackViewModel.cs
│       │   ├── ModSearchResultCardViewModel.cs
│       │   ├── ModVersionCardViewModel.cs
│       │   ├── NotificationViewModel.cs
│       │   ├── PinnedProfileViewModel.cs
│       │   ├── ProfileModViewModel.cs
│       │   └── ServerCardViewModel.cs
│       ├── Panels/                       # Modális / Felugró panelek ViewModeljei
│       │   ├── AddFriendViewModel.cs
│       │   ├── AddServerViewModel.cs
│       │   ├── ExportModpackViewModel.cs
│       │   ├── LoadingScreenViewModel.cs
│       │   ├── ModDetailsViewModel.cs
│       │   ├── ModpacksViewModel.cs
│       │   ├── NewProfileViewModel.cs
│       │   ├── NotificationsViewModel.cs
│       │   ├── PopupViewModel.cs
│       │   └── ProfileSettingsViewModel.cs
│       └── Sidebars/
│           ├── LeftSidebarViewModel.cs   # Főmenü navigáció (Profilok, Modpackek, Beállítások)
│           └── RightSidebarViewModel.cs  # Közösségi sáv (Barátok, Profil widget, Értesítések)
│
├── View/UserControls/              # XAML felhasználói felületek (Views)
│   ├── ProfilesView.xaml / .cs
│   ├── ProfileDetailsView.xaml / .cs
│   ├── AddContentView.xaml / .cs
│   ├── AppSettingsView.xaml / .cs
│   ├── SearchedModDetailsView.xaml / .cs
│   ├── ControlItems/               # Listaelemek kártyanézetei
│   ├── Misc/                       # Egyedi segédnézetek (CustomTooltip, TextBoxPlaceholder)
│   ├── Panels/                     # Dialógusok, export ablakok, mod részletek
│   └── Sidebars/                   # Oldalsávok XAML nézetei
│
├── Styles/                         # XAML stíluslapok, témák, ikonok
│   ├── ButtonStyles.xaml
│   ├── ContextMenuStyles.xaml
│   ├── Icons.xaml                  # Vektoros ikonok és Path geometriák
│   ├── InputStyles.xaml            # TextBox, ComboBox stílusok
│   ├── SideBarStyles.xaml
│   ├── TextStyles.xaml
│   └── TooltipStyles.xaml
│
└── Migrations/                     # EF Core SQLite adatbázis migrációs fájlok
```

---

## 3. Kulcsfontosságú Adatáramlások & Működés

1. **Alkalmazás indítás (`App.xaml.cs`):**
   - Mutex és Named Pipe ellenőrzés (egyidejű futás tiltása; ha fut már, a létező példány fókuszba kerül).
   - DI konténer összeállítása (`ServiceCollection` -> `ServiceProvider`), szolgáltatások (`AddSingleton`) és ViewModelek/View-k regisztrációja.
   - EF Core adatbázis inicializálás és automatikus migrációk futtatása (`LauncherDBContext.Database.Migrate()`).
   - Rendszertálca ikon (`NotifyIcon`) inicializálása háttérben futáshoz / tálcára rejtéshez.

2. **Játékprofil és Modpack indítás:**
   - Felhasználó kiválaszt egy profilt (`ProfileDetailsViewModel`).
   - `LauncherService.LaunchAsync(...)` meghívása -> CmlLib segítségével verzió/fájlok ellenőrzése, Java argumentumok összeállítása a profilbeállítások (`ProfileSettingsService`) és globális beállítások (`AppSettingsService`) alapján.
   - Folyamatfigyelés elindítása (játékon belüli játékidő számolása, `PlayTime` növelése és mentése DB-be).

3. **Autentikáció & Közösség:**
   - Microsoft bejelentkezés `MicrosoftService` + WebView2 segítségével, session mentése.
   - Firebase szinkronizáció (`FirebaseService`): felhasználói profil, barátlista, meghívások, felhő modpackek szinkronizálása.

4. **Navigáció és Overlay-ek:**
   - `MainWindowViewModel` vezérli az éppen aktív tartalmi nézetet (`CurrentView`) és a felugró modális / panel rétegeket (`IOverlayService`).
