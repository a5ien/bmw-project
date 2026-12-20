@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "compiler=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist bin mkdir bin
"%compiler%" /nologo /warnaserror /target:winexe /out:bin\EvoBackup.exe Reader.cs Snapshot.cs Window.cs
if errorlevel 1 goto failed
if /i "%~1"=="test" (
    "%compiler%" /nologo /warnaserror /target:exe /main:EvoBackup.Tests /out:bin\OfflineTests.exe Reader.cs Snapshot.cs Window.cs Tests.cs
    if errorlevel 1 goto failed
    bin\OfflineTests.exe
    if errorlevel 1 goto failed
)
popd
exit /b 0
:failed
popd
exit /b 1
