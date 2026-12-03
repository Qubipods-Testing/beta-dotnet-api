# Capability: despedida-api

## ADDED Requirements

### Requirement: Despedida personalizada
`GET /despedida` SHALL respond `200 OK` with the plain-text body
`Hasta pronto, <nombre>` when the request includes a non-empty `nombre` query
parameter, after trimming any leading and trailing whitespace from `nombre`.

#### Scenario: Nombre presente
- **GIVEN** a request to `GET /despedida?nombre=Ana`
- **WHEN** the endpoint handles it
- **THEN** the response is `200 OK` with body `Hasta pronto, Ana`

#### Scenario: Nombre con espacios al inicio y al final
- **GIVEN** a request to `GET /despedida?nombre=  Ana  ` (leading and trailing
  spaces)
- **WHEN** the endpoint handles it
- **THEN** the response is `200 OK` with body `Hasta pronto, Ana` (the
  whitespace is trimmed before building the farewell)

### Requirement: Nombre requerido
`GET /despedida` SHALL respond `400 Bad Request` with an `ErrorDto`
(`Codigo`, `Mensaje`) when the `nombre` query parameter is missing, empty, or
contains only whitespace after trimming.

#### Scenario: Nombre ausente
- **GIVEN** a request to `GET /despedida` without a `nombre` query parameter
- **WHEN** the endpoint handles it
- **THEN** the response is `400 Bad Request` and its body has
  `Codigo: "NOMBRE_REQUERIDO"`

#### Scenario: Nombre compuesto solo por espacios
- **GIVEN** a request to `GET /despedida?nombre=   ` (only whitespace)
- **WHEN** the endpoint handles it
- **THEN** the response is `400 Bad Request` and its body has
  `Codigo: "NOMBRE_REQUERIDO"`
