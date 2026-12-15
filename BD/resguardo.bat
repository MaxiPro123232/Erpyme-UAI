@echo off
rem ======================================================================
rem  ERPyME - Resguardo de la base de datos (Anexo H.4 y H.6)
rem  Uso: resguardo.bat COMPLETO | DIFERENCIAL | LOG
rem  Lo ejecuta el Programador de tareas de Windows del servidor:
rem    - COMPLETO     semanal, domingo 23:00
rem    - DIFERENCIAL  lunes a sabado 23:00
rem    - LOG          lunes a sabado de 8:00 a 20:00, cada 1 hora
rem  1. Ejecuta sp_resguardo_erpyme con sqlcmd (resguardo con CHECKSUM y RESTORE VERIFYONLY).
rem  2. Deja un registro en resguardo.log.
rem  3. Copia los archivos al NAS con robocopy.
rem  4. Borra los archivos locales vencidos: 35 dias los .bak y 8 dias los .trn.
rem ======================================================================
setlocal

set TIPO=%~1
if /I not "%TIPO%"=="COMPLETO" if /I not "%TIPO%"=="DIFERENCIAL" if /I not "%TIPO%"=="LOG" (
    echo Uso: resguardo.bat COMPLETO ^| DIFERENCIAL ^| LOG
    exit /b 1
)

rem --- Configuracion (ajustar segun el servidor) ---
set SERVIDOR=.\SQLEXPRESS2022
set BASE=ERPyME
set CARPETA=D:\Resguardos\ERPyME
set NAS=\\NAS01\Resguardos\ERPyME
set LOG=%CARPETA%\resguardo.log

if not exist "%CARPETA%" mkdir "%CARPETA%"
echo.>> "%LOG%"
echo [%date% %time%] Inicio del resguardo %TIPO%>> "%LOG%"

sqlcmd -S %SERVIDOR% -E -d %BASE% -b -Q "EXEC sp_resguardo_erpyme @tipo = '%TIPO%', @carpeta = N'%CARPETA%'" >> "%LOG%" 2>&1
if errorlevel 1 (
    echo [%date% %time%] ERROR: el resguardo %TIPO% fallo. Ver el detalle arriba y la tabla resguardos_control.>> "%LOG%"
    exit /b 1
)
echo [%date% %time%] Resguardo %TIPO% verificado.>> "%LOG%"

rem --- Copia al NAS (copia 2 de la regla 3-2-1); robocopy devuelve 8 o mas si hubo errores ---
robocopy "%CARPETA%" "%NAS%" *.bak *.trn /R:2 /W:30 /NP /NFL /NDL >> "%LOG%" 2>&1
if errorlevel 8 (
    echo [%date% %time%] ADVERTENCIA: no se pudo copiar al NAS %NAS%.>> "%LOG%"
) else (
    echo [%date% %time%] Copia al NAS completada.>> "%LOG%"
)

rem --- Retencion local: 35 dias los completos y diferenciales, 8 dias los registros ---
forfiles /P "%CARPETA%" /M *.bak /D -35 /C "cmd /c del @path" >nul 2>&1
forfiles /P "%CARPETA%" /M *.trn /D -8 /C "cmd /c del @path" >nul 2>&1
echo [%date% %time%] Fin.>> "%LOG%"

endlocal
exit /b 0
