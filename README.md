# beta-dotnet-api
Repo sintético (ASP.NET Core, .NET 7) para probar Qubipods en beta (qubitec.ai). Sin datos de clientes.

- `GET /api/clientes/{id}`: un cliente (o 404 con `codigo` y `mensaje`).
- `GET /despedida?nombre=<nombre>`: responde `Hasta pronto, <nombre>` (`200`). Los
  espacios al inicio y al final de `nombre` se recortan antes de armar la
  despedida. Si `nombre` falta o queda vacío tras el recorte (incluye un valor
  compuesto solo por espacios), responde `400` con `ErrorDto(Codigo:
  "NOMBRE_REQUERIDO")`.
- La cadena de conexión de `appsettings.json` apunta a una IP de documentación (203.0.113.10): no existe ninguna base detrás.
- Pruebas: `dotnet test`.
