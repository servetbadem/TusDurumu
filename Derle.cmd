@echo off
cd /d "%~dp0"
"%windir%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /target:winexe /out:TusDurumu.exe Locks.cs
if errorlevel 1 pause
