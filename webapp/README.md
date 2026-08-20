# Celsia Internet · Webapp

Frontend en **Angular** (standalone components, Reactive Forms) para la captura de
clientes y contratación de servicios del portafolio de internet.

## Estructura

```
webapp/
├── Dockerfile
├── docker-compose.yml
├── nginx.conf
└── src/app/
    ├── core/models/       # Cliente, Servicio, catálogos (tipos de identificación, servicios)
    ├── core/services/     # ClienteService, ServicioService (HttpClient)
    ├── features/clientes/ # Listado + formulario alta/edición
    ├── features/servicios/# Formulario de contratación de servicio
    ├── features/consulta/ # Consulta por identificación + edición/eliminación de servicios
    └── shared/            # Notificaciones y manejo de errores de la API
```

## Cómo ejecutar

### Opción A: Docker Compose (recomendado)

Requiere que la API esté corriendo (ver `../api/README.md`) y publicada en
`http://localhost:8080` — la URL de la API queda embebida en el build de producción
(`src/environments/environment.prod.ts`).

```bash
cd webapp
docker compose up -d --build
```

La aplicación queda disponible en `http://localhost:4200` (Nginx sirviendo el build
de producción, con fallback de rutas para el router de Angular).

### Opción B: local (sin Docker)

Requiere Node.js 22+.

```bash
cd webapp
npm install
npm start   # ng serve, http://localhost:4200
```

Por defecto apunta a `http://localhost:8080/api` (`src/environments/environment.ts`).

## Funcionalidad

- **Clientes**: listado, alta, edición y eliminación (`/clientes`).
- **Contratar servicio** (`/servicios/nuevo`): valida en vivo que el cliente exista
  antes de habilitar el envío (integridad referencial).
- **Consulta** (`/consulta`): busca por número de identificación, muestra los datos
  del cliente y sus servicios contratados, con edición/eliminación inline.
- Validaciones de formulario reactivo espejo de las del backend (campos obligatorios,
  catálogos cerrados vía `<select>`, formatos de fecha/correo).
- Mensajes de error de la API (incluido `"El registro ya existe"`) se muestran en un
  banner de notificación centralizado.
