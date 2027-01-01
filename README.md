<a id="russian"></a>

# PirateParrotDownloader

**Язык / Language:** Русский · [English](#english)

Скачивание и нарезка видео с YouTube, VK, Vevo и других площадок. Бесплатно, с открытым исходным кодом (GPLv3).

## Скачать

**[⬇ Скачать установщик (один файл)](https://github.com/6ATIOIIIKA/PirateParrotDownloader/releases/latest/download/PirateParrotDownloader-Setup.exe)**

Один файл `PirateParrotDownloader-Setup.exe`: запустил → установил → готово. Всё нужное (программа, yt-dlp, ffmpeg, deno) уже внутри — интернет для установки не нужен, он нужен только для скачивания видео.

**[⬇ Скачать лёгкий установщик (один файл)](https://github.com/6ATIOIIIKA/PirateParrotDownloader/releases/latest/download/PirateParrotDownloader-Setup-light.exe)**

Один файл `PirateParrotDownloader-Setup-light.exe`: запустил → установил → готово. Только файлы самой программы — движки (yt-dlp, ffmpeg, deno) в него не вшиты: недостающие программа загрузит сама после установки, при первом запуске (для этого нужен интернет).

Обе ссылки всегда указывают на последний выпущенный релиз. Номер версии меняется автоматически при каждом обновлении.

> **Если Windows покажет окно SmartScreen** «Windows защитила ваш компьютер»: нажмите **«Подробнее» → «Выполнить в любом случае»**. Установщик пока не подписан цифровой подписью — мы работаем над подписью (SignPath для open-source).

## Поддерживаемые площадки

- **YouTube** — основной и проверенный вариант.
- **VK** — проверено, работает.
- **Vevo** — проверено, работает.
- **Другие площадки** — в основе программы движок **yt-dlp**, который поддерживает множество сайтов, поэтому зачастую скачиваются и другие площадки; стабильность на них не гарантируется.

## Что умеет

- **Режим 1** — скачать видео целиком (MP4, лучшее качество).
- **Режим 2** — скачать и нарезать на равные части.
- **Режим 3** — скачать только звук (MP3), с галочкой «Вырезать только фрагмент (по таймкоду)».
- **Режим 4** — скачать фрагмент видео по таймкоду.

### Таймкоды (режимы 3 и 4)

Формат ввода выбирается в настройках (⚙):

- **Начало + Длительность** — «Начало» это таймкод стартовой точки отрезка, «Длительность» — длина отрезка от этой стартовой точки (не время окончания). Конец программа считает сама: Начало + Длительность. Пример: Начало 00:10:00, Длительность 00:02:00 → отрезок с 00:10:00 по 00:12:00.
- **От и До** — «От» и «До» это два таймкода: начало и конец отрезка. Длительность программа считает сама: До − От. Пример: От 00:10:00, До 00:12:00 → длительность фрагмента 00:02:00.

`00:00:00` в поле «Конец (До)» или «Длительность» — до конца видео.
Кнопка «Узнать длительность» показывает длину видео — удобно для выбора таймкодов.

Удобства в главном окне:

- Поле ссылки со встроенными кнопками **«📋 Вставить»** (вставить из буфера) и **✕** (очистить поле).
- Кнопка **«📂 Открыть»** — открывает в Проводнике последний скачанный файл (или папку сохранения).
- В окне логов показывается ход работы; если папка сохранения ещё не выбрана, программа об этом напомнит и сама уберёт напоминание после выбора.

В окне **настроек (⚙)**:

- **тема оформления** — светлая или тёмная;
- **формат ввода таймкодов** для режимов 3 и 4 — «Начало + Длительность» или «От и До» (подробнее — в разделе «Таймкоды (режимы 3 и 4)»);
- **язык интерфейса** — русский или английский;
- **«Проверять обновления пакетов при запуске»** — при запуске проверяет и обновляет yt-dlp (`yt-dlp -U`). Если снять галочку, запуск будет быстрее, но yt-dlp автоматически обновляться не будет;
- **«Автообновление программы при запуске»** — проверка новых версий самой программы на GitHub (см. ниже).

## Обновление программы

Программа сама проверяет наличие новой версии на GitHub (при включённой галочке «Автообновление программы при запуске», по умолчанию включена). Если новая версия есть, программа спрашивает подтверждение: «Действительно обновить программу с версии X до Y?» — Да/Нет. При согласии программа скачивает обновление (только файлы самой программы — движки ffmpeg, deno, yt-dlp не перекачиваются), устанавливает его в тихом режиме и перезапускается. Переустанавливать программу и заново скачивать установщик не нужно.

## Установка и удаление

- Установщик кладёт программу и компоненты в выбранную папку, создаёт ярлыки на рабочем столе и в меню «Пуск».
- Удаление — через **«Установка и удаление программ»** (Панель управления) или файлом `Uninstall.exe` в папке программы. Папка установки удаляется полностью.
- После первого запуска нужно выбрать папку для сохранения видео (в окне логов об этом будет крупное напоминание).

## Требования

- Windows 10/11, 64-бит.

## Технологии

- .NET 8, C#, WinForms.
- Установщик — C#/WPF, офлайн, со встроенными компонентами.
- Сборка и релизы — GitHub Actions.

## Автоматические версии и релизы

Релиз запускается автоматически при каждом push в `main` (кроме правок только в README и `docs/**` — они релиз не запускают). Версия вычисляется по числу коммитов, меняющих код программы (`src/`): `0.0.(43 + число таких коммитов)`. Она передаётся в сборку — поэтому автоматически обновляется в свойствах exe, заголовке окна программы, окне установщика и в «Установка и удаление программ». Правки в документации и README номер версии не меняют.

В каждый релиз публикуются два установщика: полный (`PirateParrotDownloader-Setup.exe`, всё в одном) и лёгкий (`PirateParrotDownloader-Setup-light.exe`, без движков — они загружаются при первом запуске).

## Подпись кода

Установщик пока не подписан — планируется бесплатная подпись для open-source через SignPath Foundation. Как только она будет подключена, шаг подписи в релизном workflow включится автоматически.

## Встроенные компоненты

- **yt-dlp** — движок скачивания.
- **ffmpeg** — нарезка и обработка видео.
- **deno** — вспомогательный движок для YouTube.

Лицензии сторонних компонентов — см. `THIRD-PARTY-LICENSES.txt`.

## Документация

- Сборка и релиз: `docs/RELEASE.md`.

## Лицензия

GNU General Public License v3.0 (GPLv3) — см. `LICENSE`. Программа бесплатная, исходный код открыт. Донаты приветствуются, но не обязательны.

---

<p align="center"><b>⬇⬇⬇ ENGLISH VERSION ⬇⬇⬇</b></p>

---

<a id="english"></a>

# PirateParrotDownloader (English)

**Язык / Language:** [Русский](#russian) · English

Download and trim videos from YouTube, VK, Vevo and other platforms. Free and open source (GPLv3).

## Download

**[⬇ Download the installer (single file)](https://github.com/6ATIOIIIKA/PirateParrotDownloader/releases/latest/download/PirateParrotDownloader-Setup.exe)**

Single file `PirateParrotDownloader-Setup.exe`: run → install → done. Everything needed (the app, yt-dlp, ffmpeg, deno) is bundled inside — no internet needed for installation; it is only needed to download videos.

**[⬇ Download the light installer (single file)](https://github.com/6ATIOIIIKA/PirateParrotDownloader/releases/latest/download/PirateParrotDownloader-Setup-light.exe)**

Single file `PirateParrotDownloader-Setup-light.exe`: run → install → done. App files only — the engines (yt-dlp, ffmpeg, deno) are not bundled: the app downloads any missing ones itself after installation, on first launch (internet is required for that).

Both links always point to the latest release. The version number updates automatically with every release.

> **If Windows shows the SmartScreen dialog** "Windows protected your PC": click **"More info" → "Run anyway"**. The installer is not digitally signed yet — signing is in progress (SignPath for open source).

## Supported platforms

- **YouTube** — the primary, well-tested option.
- **VK** — tested, works.
- **Vevo** — tested, works.
- **Other platforms** — the app is powered by **yt-dlp**, which supports many sites, so other platforms often work too; stability on them is not guaranteed.

## Features

- **Mode 1** — download the full video (MP4, best quality).
- **Mode 2** — download and split into equal parts.
- **Mode 3** — download audio only (MP3), with the «Cut only a fragment (by timecode)» checkbox.
- **Mode 4** — download a video fragment by timecode.

### Timecodes (modes 3 and 4)

The input format is selected in settings (⚙):

- **Start + Duration** — «Start» is the timecode of the fragment start, «Duration» is the length of the fragment from that start point (not the end time). The app calculates the end itself: Start + Duration. Example: Start 00:10:00, Duration 00:02:00 → the fragment from 00:10:00 to 00:12:00.
- **From and To** — «From» and «To» are two timecodes: the start and the end of the fragment. The app calculates the duration itself: To − From. Example: From 00:10:00, To 00:12:00 → fragment duration 00:02:00.

`00:00:00` in the «End (To)» or «Duration» field — until the end of the video.
The «Get duration» button shows the video length — handy for picking timecodes.

Conveniences in the main window:

- URL field with built-in buttons **«📋 Paste»** (paste from the clipboard) and **✕** (clear the field).
- **«📂 Open»** button — opens the last downloaded file (or the save folder) in Explorer.
- The log window shows progress; if the save folder is not selected yet, the app reminds you about it and clears the reminder once you choose one.

In the **settings (⚙)** window:

- **theme** — light or dark;
- **timecode input format** for modes 3 and 4 — «Start + Duration» or «From and To» (see the "Timecodes (modes 3 and 4)" section above);
- **interface language** — Russian or English;
- **"Check for package updates at startup"** — checks and updates yt-dlp at startup (`yt-dlp -U`). If unchecked, startup is faster, but yt-dlp won't update automatically;
- **"Auto-update the app at startup"** — checks GitHub for new versions of the app itself (see below).

## App updates

The app checks GitHub for a new version on its own (when "Auto-update the app at startup" is enabled, which is on by default). If a new version is available, the app asks for confirmation: "Update the app from version X to Y?" — Yes/No. If you agree, it downloads the update (app files only — the ffmpeg, deno and yt-dlp engines are not re-downloaded), installs it silently and restarts. No need to reinstall the app or download the installer again.

## Install and uninstall

- The installer puts the app and its components into the folder you choose and creates Desktop and Start menu shortcuts.
- Uninstall via **"Programs and Features"** (Control Panel) or `Uninstall.exe` in the app folder. The installation folder is removed completely.
- On first launch, choose a folder for saving videos (a big reminder appears in the log window).

## Requirements

- Windows 10/11, 64-bit.

## Technologies

- .NET 8, C#, WinForms.
- Installer — C#/WPF, offline, with bundled components.
- Build and releases — GitHub Actions.

## Automatic versions and releases

A release is triggered automatically on every push to `main` (except README/`docs/**`-only changes — they do not trigger a release). The version is computed from the number of commits that change the app code (`src/`): `0.0.(43 + number of such commits)`. It is passed into the build — so it updates automatically in the exe properties, the app window title, the installer window and in "Programs and Features". Documentation and README edits do not change the version number.

Each release ships two installers: the full one (`PirateParrotDownloader-Setup.exe`, all-in-one) and the light one (`PirateParrotDownloader-Setup-light.exe`, no engines — they are downloaded on first launch).

## Code signing

The installer is not digitally signed yet — free signing for open source via SignPath Foundation is planned. Once it is connected, the signing step in the release workflow will be enabled automatically.

## Bundled components

- **yt-dlp** — download engine.
- **ffmpeg** — cutting and video processing.
- **deno** — helper engine for YouTube.

Third-party component licenses — see `THIRD-PARTY-LICENSES.txt`.

## Documentation

- Build and release: `docs/RELEASE.md`.

## License

GNU General Public License v3.0 (GPLv3) — see `LICENSE`. The app is free, the source code is open. Donations are welcome but not required.

---

**Язык / Language:** [Русский](#russian) · [English](#english)
