# История изменений

Секция текущей версии автоматически попадает в описание GitHub-релиза и показывается в программе в окне предложения обновления.

## v0.0.78

**Русский**
- После успешного обновления в лог программы выводится список изменений от прошлой версии до установленной — вместе со всеми промежуточными версиями.
- В окне предложения обновления список изменений тоже собирается за все версии от установленной до новой.

**English**
- After a successful update the app log now shows the changelog from the previous version to the installed one, including all intermediate versions.
- The update prompt also lists changes for every version between the installed and the new one.

## v0.0.77

**Русский**
- Исправлено обновление программы из самой программы: установщик теперь получает корректные аргументы (раньше хвостовой `\` в пути ломал тихую установку — программа закрывалась, а обновление не применялось).
- После обновления программа сама запускается (от обычного пользователя, без прав администратора).
- В окне логов зелёным пишется «Обновление с версии vX на версию vY завершено успешно», красным — причина, если обновление не удалось.
- В окне предложения обновления теперь показывается список изменений новой версии.

**English**
- Fixed the in-app update: the installer now receives correct arguments (a trailing `\` in the path used to break the silent install — the app closed and the update was never applied).
- After the update the app restarts itself (as a regular user, not elevated).
- The log window shows "Update from version vX to vY completed successfully" in green, or the failure reason in red.
- The update prompt now shows the changelog of the new version.

## v0.0.76

**Русский**
- Максимально конкретная формулировка про таймкоды: «От и До» — два таймкода (начало и конец отрезка); «Длительность» — длина отрезка от стартовой точки (не время окончания). Обновлено в подсказке под таймерами, настройках, справке и README.

**English**
- Clear timecode wording: «From and To» are two timecodes (start and end); «Duration» is the fragment length from the start point (not the end time). Updated in the hint under the timers, settings, help and README.

## v0.0.75

**Русский**
- Английский интерфейс: переключатель языка в настройках (Русский / English), переведены все окна, подсказки, справка и сообщения.
- Версия теперь считается только по коммитам, меняющим код программы (`src/`); правки README/документации номер версии не меняют.

**English**
- English UI: language switch in settings (Русский / English), all windows, hints, help and messages translated.
- The version now counts only commits that change the app code (`src/`); README/documentation edits no longer bump the version.
