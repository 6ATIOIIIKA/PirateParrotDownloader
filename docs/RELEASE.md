# Сборка и релиз

## Как выпустить установщик

Релиз запускается тегом вида `v*` (или вручную через Actions → Release → Run workflow):

```bash
git tag v0.0.31
git push origin v0.0.31
```

Workflow `.github/workflows/release.yml` на `windows-latest`:

1. Публикует программу как **самофайловый** exe (`--self-contained`, `PublishSingleFile`).
2. Публикует деинсталлятор как самофайловый `Uninstall.exe`.
3. Скачивает **yt-dlp**, **ffmpeg**, **deno**.
4. Собирает `payload.zip` (программа + деинсталлятор + yt-dlp + ffmpeg + deno).
5. Собирает установщик, **вшивая** `payload.zip` внутрь → один файл `PirateParrotDownloader-Setup.exe`.
6. (Опционально) подписывает через SignPath.
7. Публикует `PirateParrotDownloader-Setup.exe` в GitHub Release.

После этого работает ссылка из README:
`https://github.com/6ATIOIIIKA/PirateParrotDownloader/releases/latest/download/PirateParrotDownloader-Setup.exe`

## Подпись SignPath (бесплатно для open-source)

Подпись включается автоматически, если в настройках репозитория (Settings → Secrets and variables → Actions) заданы секреты:

| Секрет | Что это |
|---|---|
| `SIGNPATH_API_TOKEN` | API-токен SignPath |
| `SIGNPATH_ORG_ID` | ID организации в SignPath |
| `SIGNPATH_PROJECT_SLUG` | slug проекта |
| `SIGNPATH_POLICY_SLUG` | slug политики подписи |
| `SIGNPATH_CONFIG_SLUG` | slug конфигурации артефакта (exe) |

Если секреты не заданы — установщик собирается **без подписи** (рабочий, но SmartScreen может предупреждать при первом запуске).

## Локальная сборка

```powershell
dotnet build src/PirateParrot.App/PirateParrot.App.csproj -c Release
dotnet build src/PirateParrot.Installer/PirateParrot.Installer.csproj -c Release
dotnet build src/PirateParrot.Uninstaller/PirateParrot.Uninstaller.csproj -c Release
```

Тихий режим установщика для автотестов: `PirateParrotDownloader-Setup.exe /S "C:\путь\к\папке"`.
Тихий режим деинсталлятора: `Uninstall.exe /S`.
