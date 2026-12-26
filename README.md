# UltraTranslator
Translator &amp; Speech Utility — BETA v0.9 (Windows C# WinForms)
# UltraTranslator BETA v0.9

Переводчик и озвучка текста для Windows (C# WinForms, .NET Framework 4.x).

## Возможности
- Перевод текста через Google Translate (gtx) с резервным API MyMemory
- Выбор исходного и целевого языка (16 языков + автоопределение)
- Озвучка перевода голосами Windows (SAPI.SpVoice)
- Копирование, вставка, очистка, смена языков
- Тёмный интерфейс

## Как запустить (для друзей)
1. Перейдите в раздел **Releases**.
2. Скачайте `UltraTranslator_Beta.exe`.
3. Запустите файл. При предупреждении SmartScreen нажмите:
   **Подробнее → Выполнить в любом случае**.
4. Требуется интернет для перевода и установленные голоса Windows для озвучки.

## Сборка из исходников
Запустите `Build.bat` — он соберёт `MakeIcon.exe`, сгенерирует `app.ico`
и скомпилирует `UltraTranslator_Beta.exe` через `csc.exe` (.NET Framework 4.x).

## Статус
BETA v0.9 — возможны ошибки, перевод зависит от доступности Google gtx / MyMemory.
