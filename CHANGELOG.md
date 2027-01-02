# История изменений

Секция текущей версии автоматически попадает в описание GitHub-релиза и показывается в программе в окне предложения обновления.

## v0.0.85

**Русский**
- Новая тема оформления «Механикус» (CRT-кинескоп) — третий вариант в блоке «Оформление» настроек, рядом со светлой и тёмной темами; параметры темы хранятся в `crt_theme.txt` в папке программы.
- Палитра: 9 готовых схем (Phosphor Green, Amber, Cyan, Ice/White, Magenta, Blue, Red, Mono Gray, «Красный терминал») или свой цвет; ручная подстройка акцента, фона, текста и рамки (кнопки «…» открывают обычный выбор цвета, при снятой галочке строки скрываются).
- Эффекты кинескопа: скан-линии и виньетка (галочка «Скан-линии и виньетка» включает/выключает слой целиком), бегущая полоса развёртки, фосфорное свечение текста, лёгкое подёргивание надписей, мерцание окна, яркость и контраст; у каждой шкалы эффекта есть свой переключатель вкл/выкл.
- Собственные контролы в стиле темы: чекбоксы, радиокнопки (включая выбор режима), текстовые поля, числовые поля со стрелками, выпадающие списки с собственным окном списка (без белого мигания и прыжков прокрутки), рамка окна логов, подкрашенные полосы прокрутки и системная шапка окна.
- Галочка «Альтернативный стиль»: карточки со срезанным углом, скобкой-углом, заголовком с цветной тенью и линией под шапкой; подложки обрезаются по срезу.
- Галочка «Размеры и шрифты текста»: шкалы размера (60–200%) для заголовков, основного текста, подсказок, терминала и пунктов режима, выбор шрифта для заголовков, подсказок, терминала и пунктов режима; встроены готические шрифты Pirata One, UnifrakturCook и UnifrakturMaguntia.
- Настройки темы: сворачиваемая карточка «Механикус — настройки», кнопки «Сохранить», «Загрузить последнюю» и «Сброс к дефолту».
- Окно справки оформлено в стиле темы: текст разбит на блоки-карточки, добавлена прокрутка, шрифт текста и заголовков крупнее.
- Исправления: открытие настроек больше не снимает оверлей и не меняет яркость главного окна; 4-й пункт режима больше не залезает под кнопку «⚙»; подписи «Ссылка:» и «Сохранять в:» выровнены по центру своих полей и набраны одним кеглем; цифры в числовых полях по центру и не наезжают на рамку; английские настройки больше не мельче русских; переключение «Скан-линии и виньетка» видно сразу.

**English**
- New **Mechanicus** appearance theme (CRT tube) — the third option in the Appearance block of settings, next to light and dark; its parameters are stored in `crt_theme.txt` in the app folder.
- Palette: 9 built-in schemes (Phosphor Green, Amber, Cyan, Ice/White, Magenta, Blue, Red, Mono Gray, Red Terminal) or a custom colour; manual tuning of accent, background, text and border (the «…» buttons open the standard colour dialog; the rows hide when the checkbox is off).
- CRT effects: scanlines and vignette (the "Scanlines and vignette" checkbox turns the layer on/off), a top-to-bottom sweep bar, phosphor text bloom, subtle text jitter, window flicker, brightness and contrast; every effect slider has its own on/off checkbox.
- Custom themed controls: checkboxes, radio buttons (including the mode selector), text fields, numeric fields with arrows, drop-down lists with their own list window (no white flicker or scroll jumps), log box border, themed scrollbars and window title bar.
- "Alternative style" checkbox: cards with a cut corner, corner bracket, colour-shadowed heading and a line under the header; child backgrounds are clipped to the cut corner.
- "Text sizes and fonts" checkbox: size scales (60–200%) for headings, body text, hints, terminal and mode items, plus font choice for headings, hints, terminal and mode items; bundled gothic fonts Pirata One, UnifrakturCook and UnifrakturMaguntia.
- Theme settings: collapsible "Mechanicus settings" card with "Save", "Load last" and "Reset to defaults" buttons.
- The Help window is styled after the theme: text split into card blocks, scrolling, larger body and heading fonts.
- Fixes: opening settings no longer drops the overlay or changes the main window brightness; the 4th mode item no longer slides under the settings button; the "URL:" and "Save to:" labels are vertically centred against their fields and share the same font size; digits in numeric fields are centred and clear of the border; English settings are no longer smaller than Russian; toggling "Scanlines and vignette" now takes effect immediately.

## v0.0.84

**Русский**
- Главное окно в теме «Механикус»: прозрачный CRT-оверлей, статус-индикатор, тема в полях, кнопках, радиокнопках режима и карточках.
- Исправления главного окна: 4-й пункт режима больше не залезает под кнопку настроек; подписи «Ссылка:» и «Сохранять в:» по центру своих полей; цифры в числовых полях по центру и не на рамке; кнопка «⚙» не вылезает за срез карточки.

**English**
- Mechanicus theme in the main window: transparent CRT overlay, status indicator, themed fields, buttons, mode radio buttons and cards.
- Main window fixes: the 4th mode item no longer slides under the settings button; the "URL:" and "Save to:" labels are vertically centred against their fields; numeric field digits are centred and clear of the border; the settings button no longer sticks out of the cut card corner.

## v0.0.83

**Русский**
- Настройки: выбор темы (светлая, тёмная, «Механикус»), сворачиваемая карточка «Механикус — настройки».
- Размеры и шрифты текста по типам (заголовки, основной текст, подсказки, терминал, пункты режима) и выбор шрифта; встроены готические шрифты Pirata One, UnifrakturCook, UnifrakturMaguntia.
- Переключатели вкл/выкл у восьми шкал эффектов, новые значения по умолчанию, период подёргивания 1000–5000 мс.
- Кнопки «Сохранить», «Загрузить последнюю», «Сброс к дефолту»; кнопки «…» у HEX-полей открывают обычный диалог выбора цвета.
- Яркость главного окна при открытии настроек больше не прыгает; новая галочка «Скан-линии и виньетка»; английские настройки больше не мельче русских.

**English**
- Settings: theme choice (light, dark, Mechanicus) and a collapsible "Mechanicus settings" card.
- Per-type text sizes and fonts (headings, body text, hints, terminal, mode items); bundled gothic fonts Pirata One, UnifrakturCook, UnifrakturMaguntia.
- On/off checkboxes for all eight effect sliders, new default values, jitter period 1000–5000 ms.
- "Save", "Load last" and "Reset to defaults" buttons; the «…» buttons next to the HEX fields open the standard colour dialog.
- Opening settings no longer changes the main window brightness; new "Scanlines and vignette" checkbox; English settings are no longer smaller than Russian.

## v0.0.82

**Русский**
- Оформление существующих контролов под тему: карточки и кнопки со срезанным углом и свечением при наведении, обрезка подложек по срезу в альтернативном стиле.

**English**
- Existing controls restyled for the theme: cards and buttons with a cut corner and hover glow, child backgrounds clipped to the cut corner in the alternative style.

## v0.0.81

**Русский**
- Собственные контролы для CRT: чекбоксы, радиокнопки, текстовые поля с рамкой темы, числовые поля со стрелками, выпадающий список с отдельным окном списка.

**English**
- Custom controls for CRT: checkboxes, radio buttons, themed text fields, numeric fields with arrows, drop-down list with its own list window.

## v0.0.80

**Русский**
- Движок темы «Механикус»: палитры и производные оттенки, яркость и контраст, скан-линии и виньетка, бегущая полоса развёртки, фосфорное свечение текста, подёргивание и мерцание, прозрачный оверлей поверх окна, подгонка моно-шрифта по ширине текста, тёмная шапка окна.

**English**
- Mechanicus theme engine: palettes and derived shades, brightness and contrast, scanlines and vignette, sweep bar, phosphor text bloom, jitter and flicker, transparent window overlay, monospace font adapted to text width, dark window title bar.

## v0.0.79

**Русский**
- Инфраструктура темы: путь к файлу `crt_theme.txt`, встроенные готические шрифты (Pirata One, UnifrakturCook, UnifrakturMaguntia), панель прокрутки без самопроизвольного «доезда» к активному полю.

**English**
- Theme infrastructure: path to `crt_theme.txt`, bundled gothic fonts (Pirata One, UnifrakturCook, UnifrakturMaguntia), a scroll panel that no longer jumps to the focused control on its own.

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
