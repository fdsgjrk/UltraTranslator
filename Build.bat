@echo off
setlocal
cd /d "%~dp0"

set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe

del /q UltraTranslator_Beta.exe 2>nul

echo [1/2] Building icon generator...
if exist MakeIcon.cs (
    "%CSC%" /target:exe /out:MakeIcon.exe MakeIcon.cs
    if exist MakeIcon.exe (
        MakeIcon.exe app.ico
        del /q MakeIcon.exe MakeIcon.pdb 2>nul
    )
)

echo [2/2] Building UltraTranslator...
if exist app.ico (
    echo [INFO] Icon found: app.ico
    "%CSC%" /target:winexe /out:UltraTranslator_Beta.exe ^
        /win32icon:app.ico ^
        /r:System.dll ^
        /r:System.Core.dll ^
        /r:System.Drawing.dll ^
        /r:System.Windows.Forms.dll ^
        /r:System.Web.Extensions.dll ^
        Translator.cs
) else (
    echo [WARN] Icon not generated, building without icon
    "%CSC%" /target:winexe /out:UltraTranslator_Beta.exe ^
        /r:System.dll ^
        /r:System.Core.dll ^
        /r:System.Drawing.dll ^
        /r:System.Windows.Forms.dll ^
        /r:System.Web.Extensions.dll ^
        Translator.cs
)

if errorlevel 1 (
    echo [ERROR] Build failed
) else (
    echo [OK] UltraTranslator_Beta.exe (BETA v0.9) created!
)
pause