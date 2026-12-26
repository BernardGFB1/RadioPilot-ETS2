<h1 align="center">RadioPilot do Euro Truck Simulator 2</h1>

<p align="center">
  <a href="https://github.com/BernardGFB1/RadioPilot-ETS2/releases/latest"><img alt="Najnowsza wersja" src="https://img.shields.io/github/v/release/BernardGFB1/RadioPilot-ETS2?style=flat-square&amp;label=wersja&amp;color=0b5aa6&amp;labelColor=25282b"></a>
  <a href="https://github.com/BernardGFB1/RadioPilot-ETS2/releases"><img alt="Łączna liczba pobrań" src="https://img.shields.io/github/downloads/BernardGFB1/RadioPilot-ETS2/total?style=flat-square&amp;label=pobrania&amp;color=256966&amp;labelColor=25282b"></a>
</p>

<p align="center">
  Jednym przyciskiem na kierownicy przełączysz się między radiem ETS2 a <strong>Spotify</strong> lub <strong>Apple Music</strong>.<br>Tym samym krzyżakiem zmienisz stację, przełączysz utwór i ustawisz głośność.
</p>

<p align="center">
  <a href="https://github.com/BernardGFB1/RadioPilot-ETS2/releases/latest"><img src="download-pl.png" width="256" alt="Pobierz najnowsze wydanie RadioPilot dla Windows"></a>
</p>

<p align="center">
  Windows 10 / 11 x64 &nbsp;·&nbsp; <a href="https://github.com/BernardGFB1/RadioPilot-ETS2/releases/download/v3.1.0/RadioPilot-3.1.zip">Pobierz ZIP (v3.1.0)</a> &nbsp;·&nbsp; <a href="../README.md">English</a>
</p>

W sekcji **Assets** wybierz ZIP z nazwą **RadioPilot**. Rozpakuj całe archiwum i uruchom **`RadioPilot.exe`**. Zostaw folder `files` obok programu.

## Co się stanie, gdy naciśniesz →?

| Radio ETS2 · Następna stacja | Spotify lub Apple Music · Następny utwór |
| :---: | :---: |
| [![Tablica Radio ETS2 świeci na niebiesko, a krzyżak w prawo wybiera następną stację](radio-pl.png)](radio-pl.png) | [![Tablica Spotify świeci na niebiesko, a krzyżak w prawo włącza następny utwór](music-pl.png)](music-pl.png) |

**Niebieska tablica** to źródło, którym steruje kierownica. Szara to drugie źródło, a numer na niej to przycisk, który je włącza. Wciśnięty przycisk świeci na **żółto**.

W tym przykładzie **Przycisk 1** na Logitech G923 przełącza źródło. Na swojej kierownicy wybierz dowolny wolny przycisk. Zrzuty pokazują przykładowy profil i utwór. Kliknij obraz, aby go powiększyć.

## Konfiguracja kierownicy

1. **Zapisz profil ETS2.** Podłącz kierownicę, skonfiguruj ją w grze, zapisz profil i zamknij ETS2. Jeśli masz uruchomioną starszą wersję RadioPilot, zamknij ją w zasobniku obok zegara.
2. **[Wybierz język](language.png).** Na polskim Windowsie program domyślnie zaznacza **Polski**, w pozostałych przypadkach **English**. Wybór możesz zmienić ikoną globusa na pasku tytułu.
3. **Wybierz profil i kierownicę, których używasz w grze.** Jeśli program ich nie wykryje, wskaż plik profilu `controls.sii` oraz plik gry `bin\win_x64\eurotrucks2.exe`. Możesz kliknąć **Później** i wrócić przez **Ustawienia**.
4. **Sprawdź cztery przypisania radia.** Jeśli któregoś brakuje, kliknij **Rozpocznij instalację**, a następnie **Przypisz** przy brakującej funkcji. Naciśnij przycisk lub kierunek krzyżaka. Do funkcji **Przełącz źródło** wybierz osobny, wolny przycisk. Esc anuluje przypisywanie.
5. **Kliknij Zainstaluj w ETS2** przy zamkniętej grze. Przed potwierdzeniem sprawdź podsumowanie. RadioPilot utworzy kopię `controls.sii` obok oryginału, zmieni cztery przypisania radia w wybranym profilu i skopiuje `RadioPilotInput.dll` do `bin\win_x64\plugins`. Lista stacji w `live_streams.sii` pozostanie bez zmian.

<p align="center">
  <a href="setup-pl.png"><img src="setup-pl.png" width="640" alt="Ustawienia RadioPilot z profilem Steam, przyciskiem zmiany źródła na G923 i opcją instalacji w ETS2"></a>
</p>

## Pierwsza jazda

- W zakładce **Sterowanie** włącz **Test przycisków** i wciśnij każdy z nich. Powinien zaświecić na żółto. Potem zakończ test. W trakcie testu RadioPilot nie wysyła poleceń do odtwarzacza.
- W aplikacji Spotify lub Apple Music na Windows włącz utwór i wstrzymaj go. Wybierz ten sam odtwarzacz w RadioPilot i zminimalizuj program do zasobnika.
- Uruchom ETS2. Jeśli gra zapyta o wtyczki SDK, włącz je. Wybierz stację radiową. Kierownica zaczyna w trybie radia. Na postoju, przy aktywnym oknie gry, zwolnij pozostałe przyciski i kliknij przycisk zmiany źródła.

| Czynność | Radio ETS2 | Spotify lub Apple Music |
|---|---|---|
| Kliknij i puść przycisk źródła | Wyłącz radio i wznów muzykę | Wstrzymaj muzykę i włącz radio |
| Poprzedni / następny | Zmień stację | Zmień utwór |
| Głośniej / ciszej | Zmień głośność radia | Zmień głośność aplikacji |
| Przytrzymaj przycisk źródła około sekundy | Włącz lub wyłącz radio | Wstrzymaj lub wznów muzykę |
| Przytrzymaj przycisk źródła dwie sekundy | Przełącz samo radio | Przełącz samo radio bez zmiany sterowania |

**Grają oba źródła albo panuje cisza?** Przytrzymaj przycisk zmiany źródła przez dwie sekundy i puść. Gra pozwala przełączyć radio, ale nie informuje wtyczki, czy stacja gra. Po ręcznej zmianie w menu gry dźwięk może się rozminąć z tym, która tablica świeci w RadioPilot na niebiesko.

Przytrzymanie kierunku głośności powtarza zmianę o 2, 5 lub 10 punktów procentowych w mikserze Windows. Wielkość kroku wybierzesz w **Ustawieniach**.

## Zgodność i pomoc

- Wymagane są Windows 10 lub 11 x64, .NET Framework 4.8, 64-bitowa wersja ETS2 i kontroler DirectInput. Sterowanie w grze sprawdzono na Logitech G923. Inne układy przycisków sprawdzono na profilach testowych.
- Program obsługuje przyciski 1–128 i cztery kierunki na maksymalnie czterech krzyżakach. Wszystkie funkcje jednego układu muszą być na tym samym kontrolerze. Złożone kombinacje i osie nie są obsługiwane.
- Używaj aplikacji Spotify lub Apple Music na komputerze. Odtwarzanie w przeglądarce i Spotify Connect na innym urządzeniu nie są obsługiwane. Okładka, informacje o utworze i dostępne polecenia zależą od odtwarzacza.
- Zmiana przypisań w grze lub synchronizacja Steam Cloud może nadpisać ustawienia. Zamknij grę i wczytaj właściwy profil w RadioPilot. Jeśli program wykryje inną wersję wtyczki, odłącz ją najpierw za pomocą oryginalnego pakietu.
- Nakładka najlepiej działa w oknie bez ramek. Przy problemach z komunikacją sprawdź w `game.log.txt` wpis `[RadioPilot] Source switch v2 ready`. Zamknięcie RadioPilot zwalnia przyciski na rzecz gry, ale nie zatrzymuje muzyki w Windows.
- Przy aktualizacji z 2.1 lub 2.2 zamknij poprzednią aplikację w zasobniku. Jeśli chcesz zachować preferencje, przed pierwszym uruchomieniem skopiuj swój plik `ustawienia.xml` obok nowego EXE. Wersje 2.1, 2.2 i 3.1 korzystają z tej samej wtyczki.

<details>
<summary>Nie widzę kierownicy lub profilu</summary>

Jeśli widzisz [pusty panel sterowania](sterowanie.png), sprawdź urządzenie w panelu kontrolerów Windows (`joy.cpl`). Wybierz kierownicę w ETS2, zapisz profil i zamknij grę. W RadioPilot wybierz **Ustawienia → Wczytaj ponownie**. Jeśli masz kilka kontrolerów, wybierz właściwy z listy u góry.

</details>

<details>
<summary>Jak odłączyć profil lub odzyskać kopię ustawień?</summary>

Zamknij ETS2. W „Ustawieniach” wybierz odpowiedni profil i kontroler. Kliknij „Odłącz profil”. Program usunie rozpoznane warunki RadioPilot i utworzy kopię stanu sprzed odłączenia. Jeśli w pozostałych wykrytych profilach nie ma warunków integracji, usunie też zgodną wtyczkę. Przy niestandardowych katalogach innych profili sprawdź osobno ich konfigurację. W razie potrzeby oryginał `controls.sii` można odzyskać z pliku `.bak` przy zamkniętej grze.

</details>

[Zgłoś problem](https://github.com/BernardGFB1/RadioPilot-ETS2/issues/new), podając model kierownicy, wersję RadioPilot i kroki potrzebne do odtworzenia błędu. Zachowaj `ustawienia.xml` dla siebie. Plik zawiera lokalne ścieżki, wybór profilu i identyfikatory urządzeń.

## Dla programistów

Wymagane są Visual Studio 2022 Build Tools z MSVC, MSBuild i Roslyn, Windows SDK z Windows.winmd, .NET Framework 4.8 i Windows PowerShell. Rozpakuj [SCS SDK 1.17](https://download.eurotrucksimulator2.com/scs_sdk_1_17.zip) do `source\build\sdk`. Sprawdź, czy w tym folderze są pliki `include\scssdk_input.h` i `sdk_license.txt`. Uruchom `source\build.cmd`, aby utworzyć folder `source\build\package` i wykonać testy logiki, instalacji na danych testowych i komunikacji z DLL. Program `source\build\WindowTest.exe` sprawdza interfejs w sesji Windows.

[Warunki w profilu ETS2](https://modding.scssoft.com/wiki/Documentation/Engine/Advanced_input_configuration) rozstrzygają, czy kierunek ma obsługiwać gra. Wtyczka przekazuje stan przez `semantical.radiotoggle` i korzysta z pamięci współdzielonej. Po 1,5 s bez sygnału programu zwalnia sterowanie. Muzyka jest odtwarzana w zewnętrznej aplikacji. RadioPilot nie zmienia `live_streams.sii` i nie przesyła dźwięku.

RadioPilot jest niezależnym projektem społecznościowym.
