# Сборка и релиз

## Автоматическая версия и авто-релиз (вариант B)

Релиз запускается автоматически при **каждом push в `main`** (или вручную через Actions → Release → Run workflow). Пуши, меняющие только `README.md` и `docs/**`, релиз не запускают (`paths-ignore`).

Версия вычисляется автоматически из количества коммитов, меняющих код программы (`src/`), — коммиты только в документации и README её не меняют:

```
версия = 0.0.(43 + число_коммитов_в_src)     # git rev-list --count HEAD -- src
```

Например, при 31 коммите в `src/` — `0.0.74`, при 32 — `0.0.75` и т. д. Смещение 43 подобрано так, чтобы нумерация не сбилась при переходе на подсчёт по `src/`. Версия передаётся в сборку (`-p:Version=...`), поэтому она автоматически попадает:
- в свойства exe (File version / Product version);
- в заголовок окна программы (читается из сборки);
- в `DisplayVersion` записи «Установка и удаление программ»;
- в заголовок окна установщика.

Workflow `.github/workflows/release.yml` на `windows-latest`:

1. Считает версию по числу коммитов, меняющих `src/`.
2. Публикует программу как **самофайловый** exe (`--self-contained`, `PublishSingleFile`).
3. Публикует деинсталлятор как самофайловый `Uninstall.exe`.
4. Скачивает **yt-dlp**, **ffmpeg**, **deno**.
5. Собирает `payload.zip` и вшивает его в установщик → один файл `PirateParrotDownloader-Setup.exe`.
6. (Опционально) подписывает через SignPath.
7. Создаёт GitHub Release с тегом `v<версия>` и прикрепляет установщик.

Ссылка в README (`releases/latest/download/PirateParrotDownloader-Setup.exe`) всегда указывает на последний выпущенный релиз.

## Подпись SignPath (бесплатно для open-source)

Подпись включается автоматически, если заданы секреты репозитория (Settings → Secrets and variables → Actions):

| Секрет | Что это |
|---|---|
| `SIGNPATH_API_TOKEN` | API-токен SignPath |
| `SIGNPATH_ORG_ID` | ID организации в SignPath |
| `SIGNPATH_PROJECT_SLUG` | slug проекта |
| `SIGNPATH_POLICY_SLUG` | slug политики подписи |
| `SIGNPATH_CONFIG_SLUG` | slug конфигурации артефакта (exe) |

Если секреты не заданы — установщик собирается без подписи.

## Локальная сборка

```powershell
dotnet build src/PirateParrot.App/PirateParrot.App.csproj -c Debug
dotnet build src/PirateParrot.Installer/PirateParrot.Installer.csproj -c Debug
dotnet build src/PirateParrot.Uninstaller/PirateParrot.Uninstaller.csproj -c Debug
```

Тихий режим установщика для автотестов: `PirateParrotDownloader-Setup.exe /S "C:\путь\к\папке"`.
Тихий режим деинсталлятора: `Uninstall.exe /S`.
