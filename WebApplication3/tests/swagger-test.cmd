@echo off
chcp 65001 >nul
title Swagger / OpenApi test
echo === Swagger json: заголовок, версия, контакты, лицензия
curl -s http://localhost:5208/swagger/v1/swagger.json | findstr /C:"openapi" /C:"title" /C:"description" /C:"version" /C:"name" /C:"email" /C:"url"
echo.
echo === Swagger json, заголовки ответа
curl -s -i http://localhost:5208/swagger/v1/swagger.json | findstr /B /C:"HTTP/" /C:"Content-Type"
echo.
echo === Swagger UI
curl -s -o NUL -w "HTTP %%{http_code}" http://localhost:5208/swagger/index.html
echo.
echo.
echo === API заказов через Swagger-описание
curl -s http://localhost:5208/swagger/v1/swagger.json | findstr /C:"/api/orders"
echo.
pause
