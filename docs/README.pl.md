# RadioPilot 2.2 dla Euro Truck Simulator 2

[English guide](../README.md) · Windows 10/11 x64 · Polski / English

**Wybierz Code → Download ZIP, rozpakuj całość i uruchom `RadioPilot.exe` z głównego folderu.** Zostaw folder `files` obok programu.

RadioPilot działa w tle w Windows. Jeden przycisk na kierownicy przełącza sterowanie między radiem gry i aplikacją Spotify lub Apple Music. Pozostałe cztery przyciski zmieniają stację, utwór lub głośność w wybranym źródle.

![Sterowanie i przypisania kierownicy](sterowanie.png)

## Pierwsze uruchomienie

1. Rozpakuj cały folder ZIP w miejscu, w którym możesz zapisywać pliki. Jeśli używasz wcześniejszej wersji, zamknij ją również w zasobniku obok zegara.
2. Podłącz kierownicę. Powinna działać w panelu kontrolerów Windows (`joy.cpl`) i być wybrana w ustawieniach sterowania ETS2. Jeśli masz nowy profil, najpierw uruchom grę, ustaw kierownicę, zapisz profil i zamknij ETS2.
3. Uruchom RadioPilot.exe. [Wybierz język](language.png) i zatwierdź. Na polskim Windowsie program domyślnie zaznacza **Polski**, w pozostałych przypadkach **English**. Wybór zapamięta na kolejne uruchomienia. Zmienisz go ikoną globusa na pasku tytułu. Jeśli integracja jest już aktywna w jedynym wykrytym profilu, od razu zobaczysz sterowanie. W pozostałych przypadkach przy pierwszym uruchomieniu pojawi się „Połącz z Euro Truck Simulator 2”. Możesz wybrać „Później” i wrócić przez „Ustawienia”.
4. Sprawdź nazwę profilu Steam lub lokalnego, folder gry i kontroler u góry. Listy pozwalają wybrać inne urządzenie z profilu lub ręcznie wskazać pliki `controls.sii` i `bin\win_x64\eurotrucks2.exe`. Przy kilku profilach wybierz ten, z którego korzystasz podczas jazdy. RadioPilot zapamiętuje wybór.
5. Program odczyta przyciski radia. Jeśli któregoś brakuje, wybierz „Rozpocznij instalację”, następnie „Przypisz” obok brakującej funkcji i naciśnij odpowiedni przycisk lub kierunek krzyżaka. Uzupełnij wszystkie cztery przed zamknięciem programu. Przycisk zmiany źródła możesz wybrać osobno. Kliknij jego nazwę i wciśnij wolny przycisk. Esc anuluje. Numer w sterowniku może być mniejszy o jeden.
6. Przy zamkniętej grze wybierz „Zainstaluj w ETS2”. Sprawdź podsumowanie przed potwierdzeniem. Program skopiuje bibliotekę RadioPilotInput.dll do `bin\win_x64\plugins` i zmieni cztery funkcje radia w wybranym profilu. Oryginał zachowa obok jako `controls.sii.RadioPilot.DATA-GODZINA.bak`. Gra może przy starcie zapytać o włączenie wtyczek SDK.
7. W zakładce „Sterowanie” kliknij „Test przycisków”. Naciśnij po kolei przyciski. Sprawdź numer w polu „Ostatnie wejście” oraz podświetlenia funkcji. Rysunek jest schematem. Test nie wysyła poleceń do odtwarzacza. Zakończ go przed jazdą. Utrata aktywności okna również kończy test.

## Pierwsza jazda

Włącz odtwarzacz Windows, wybierz utwór i wstrzymaj go. Wybierz tę samą aplikację w lewym panelu RadioPilot. Zminimalizuj RadioPilot do zasobnika i uruchom ETS2. Włącz wybraną stację. Program zaczyna w trybie radia. Najpierw przetestuj działanie na postoju.

| Czynność | Radio ETS2 | Spotify lub Apple Music |
|---|---|---|
| Kliknij i puść przycisk źródła | Wyłącz radio i wznów muzykę | Wstrzymaj muzykę i włącz radio |
| Poprzedni / następny | Zmień stację | Zmień utwór |
| Głośniej / ciszej | Zmień głośność radia | Zmień głośność aplikacji |
| Przytrzymaj przycisk źródła około sekundy | Włącz lub wyłącz radio | Wstrzymaj lub wznów muzykę |
| Przytrzymaj przycisk źródła dwie sekundy | Przełącz samo radio | Przełącz samo radio bez zmiany sterowania |

Klikaj przycisk źródła przy zwolnionych pozostałych czterech przyciskach, w aktywnym oknie ETS2. Zmiana źródła trwa do potwierdzenia przez wtyczkę. Zwykłe kliknięcie trwa poniżej 600 ms, funkcja pauzy od 600 do 1699 ms, a korekta radia od 1700 ms. Przytrzymanie kierunku głośności powtarza zmianę o 2, 5 lub 10 punktów procentowych w mikserze Windows.

**Gdy grają oba źródła lub panuje cisza**, przytrzymaj przycisk zmiany źródła przez dwie sekundy i puść. Wtyczka wysyła polecenie przełączenia radia. SDK gry nie przekazuje jego aktualnego stanu. Wyłączenie stacji w menu może rozminąć się ze stanem zakładanym przez aplikację. Widok aktywnego źródła pokazuje, czym steruje kierownica.

## Zgodność i rozwiązywanie problemów

- Windows 10/11 x64 z .NET Framework 4.8, gra w wersji x64 i urządzenie DirectInput. Obsługiwane są pojedyncze przyciski 1–128 i cztery kierunki każdego z maksymalnie czterech krzyżaków. Zmiana źródła wymaga oddzielnego zwykłego przycisku. Wszystkie funkcje jednego układu muszą być na tym samym kontrolerze. Złożone kombinacje i osie nie są obsługiwane. W profilu z kilkoma kontrolerami wybierz właściwy z listy u góry.
- Obsługę innych układów sprawdzono na profilach testowych. Dotychczasowe sterowanie w grze sprawdzono na Logitech G923. Nie ma gwarancji zgodności ze wszystkimi modelami.
- Jeśli kierownicy nie widać, sprawdź sterownik i wybrany kontroler w ustawieniach gry, zamknij grę, a następnie wybierz „Wczytaj ponownie”. Przycisk odświeżania obok nazwy urządzenia ponownie wykrywa sprzęt. W przypadku konfliktu wybierz inny przycisk. RadioPilot sprawdza bezpośrednie przypisania urządzenia w profilu, ale nie wykrywa wszystkich skrótów zewnętrznych aplikacji.
- W trybie integracji cztery funkcje radia zależą od przypisań ETS2. Zmiana przypisań w grze lub synchronizacja Steam może nadpisać warunki. Przy zmianie profilu ręcznie wybierz ten sam profil w programie. Zanim poprawisz instalację, zamknij grę.
- Gdy brakuje dostępu do folderu gry, sprawdź uprawnienia do zapisu. Wtyczka o innej zawartości nie jest automatycznie nadpisywana. W razie potrzeby usuń poprzednią integrację narzędziem z jej oryginalnego pakietu.
- Obsługiwane są lokalne aplikacje Windows. Wersje w przeglądarce i Spotify Connect na innym urządzeniu nie są obsługiwane. Okładka, informacje o utworze i dostępne komendy zależą od odtwarzacza. Zmiana poziomu dotyczy miksera wybranej aplikacji i może różnić się od jej własnego suwaka.
- Nakładka najlepiej działa w oknie bez ramek. Przy problemach z komunikacją sprawdź w `game.log.txt` wpis `[RadioPilot] Source switch v2 ready`. Zamykanie programu zwalnia przyciski na rzecz gry, ale nie zatrzymuje muzyki w Windows.

## Cofanie integracji

Zamknij ETS2. W „Ustawieniach” wybierz odpowiedni profil i kontroler. Kliknij „Odłącz profil”. Program usunie rozpoznane warunki RadioPilot i utworzy kopię stanu sprzed odłączenia. Jeśli w pozostałych wykrytych profilach nie ma warunków integracji, usunie też zgodną wtyczkę. Przy niestandardowych katalogach innych profili sprawdź osobno ich konfigurację. W razie potrzeby oryginał controls.sii można odzyskać z pliku .bak przy zamkniętej grze.

Przy aktualizacji z wersji 2.1 możesz zachować preferencje. Zamknij poprzednią aplikację w zasobniku, skopiuj swój plik `ustawienia.xml` obok nowego EXE i dopiero wtedy uruchom RadioPilot. Wtyczka pozostała taka sama jak w wersji 2.1.

RadioPilot zapisuje ustawienia lokalnie w `ustawienia.xml` obok EXE. Nie udostępniaj tego pliku innym graczom. Zawiera lokalne ścieżki, wybór profilu i identyfikatory urządzeń. Korzystaj z czystej paczki ZIP.

## Dla programistów

Wymagane są Visual Studio 2022 Build Tools z MSVC, MSBuild i Roslyn, Windows SDK z Windows.winmd, .NET Framework 4.8 i Windows PowerShell. Rozpakuj [SCS SDK 1.17](https://download.eurotrucksimulator2.com/scs_sdk_1_17.zip) do `source\build\sdk`. Plik scssdk_input.h powinien trafić do source\build\sdk\include. Uruchom `source\build.cmd`, aby utworzyć folder source\build\package i wykonać testy logiki, instalacji na danych testowych i komunikacji z DLL. Program `source\build\WindowTest.exe` sprawdza interfejs w sesji Windows.

[Warunki w profilu ETS2](https://modding.scssoft.com/wiki/Documentation/Engine/Advanced_input_configuration) rozstrzygają, czy kierunek ma obsługiwać gra. Wtyczka przekazuje stan przez semantical.radiotoggle i korzysta z pamięci współdzielonej. Po 1,5 s bez sygnału programu zwalnia sterowanie. Muzyka jest odtwarzana w zewnętrznej aplikacji. RadioPilot nie zmienia live_streams.sii i nie przesyła dźwięku.
