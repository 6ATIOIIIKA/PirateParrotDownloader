# План разработки: переписывание на C#

> Вид и расположение интерфейса сохраняем 1-в-1 с текущей версии.

## Стек
- .NET 8, C#, WinForms (интерфейс как сейчас).
- Публикация: self-contained single-file, win-x64 — пользователю .NET не нужен.

## Структура проекта
- `src/PirateParrot.App/` — программа
  - `Program.cs`, `MainForm.cs`
  - `UI/` — RoundButton, RoundCard, RoundProgress, Theme
  - `Modes/` — 4 режима работы
  - `Core/` — Downloader (async + прогресс), DependencyManager, FfmpegRunner, Settings, Updates
  - `Forms/` — Splash, Donate, Help
  - `Resources/` — LoadScreen, qrCode, иконка (вшиты в exe)
- `src/PirateParrot.Installer/` — кастомный установщик (WPF-мастер)
  - Страницы: Welcome → Location → Tasks → Ready → Install → Finish
  - Встроенные бинари: yt-dlp, ffmpeg, deno
- `.github/workflows/` — сборка, подпись, релиз
- `docs/` — макет установщика, план

## Что переносим как есть
- 4 режима, светлая/тёмная тема, сплеш, донат, справка, версия в заголовке, донат-окно.

## Зависимости
- Вшиты в установщик (офлайн-установка).
- При запуске: проверка обновлений yt-dlp/deno портативно (без winget).
- ffmpeg: встроенный/портативный.

## Установщик
- Всё в одну папку (по умолчанию `C:\Program Files (x86)\PirateParrotDownloader`, путь меняется).
- Uninstaller в папке и в «Установка и удаление программ».
- Ярлык на рабочем столе в конце.

## Подпись и CI
- GitHub Actions собирает программу и установщик.
- SignPath подписывает (бесплатно для open-source).
- Артефакты — в Releases.
- Регистрация на signpath.io — на этапе 4 (для ранних этапов не требуется).

## Этапы
1. Каркас C#-проекта + порт UI/темы/формы (вид как сейчас).
2. Ядро: 4 режима, скачивание с прогрессом, менеджер зависимостей.
3. Установщик (WPF) со страницами + встроенные бинари.
4. CI + SignPath + Releases.
5. Прогон и фиксы.

## Тестирование
- Сборка + запуск на временных данных.
