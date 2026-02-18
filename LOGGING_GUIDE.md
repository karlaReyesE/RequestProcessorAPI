# Guía de Logging

Sistema de logging implementado en la capa API para facilitar debugging y monitoreo.

## Configuración

Configurado en `Program.cs` con nivel mínimo `Information`:
- Console (desarrollo)
- Debug (Visual Studio)

## Niveles Disponibles

- `Information`: Eventos generales (nivel actual)
- `Warning`: Advertencias
- `Error`: Errores y excepciones

## Estructura

Los logs usan el prefijo `[CONTROLLER]` en la capa API.

Formato:
```
========================================
[CONTROLLER] Mensaje del log
========================================
```

## Configuración en appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## Cambiar Nivel

**Solo errores:**
```json
"LogLevel": { "Default": "Warning" }
```

**Producción:**
```json
"LogLevel": {
  "Default": "Warning",
  "Microsoft.AspNetCore": "Warning"
}
```

## Ver Logs

Ejecuta en modo Debug. Los logs aparecen en la ventana Output de Visual Studio o en la consola.
