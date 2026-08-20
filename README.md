# Prueba Celsia Internet S.A.S.

Solución para el proceso de venta de servicios de internet de Celsia Internet:
captura de clientes y contratación de servicios de su portafolio.

- **Backend**: C# / .NET 9 · ASP.NET Core Web API · Entity Framework Core (Pomelo.MySql) → [`api/README.md`](api/README.md)
- **Frontend**: Angular (standalone components, Reactive Forms) → [`webapp/README.md`](webapp/README.md)
- **Base de datos**: MySQL 8
- **Despliegue**: Docker + Docker Compose, un stack independiente por proyecto

## Ejecución rápida

```bash
# 1. Backend + base de datos
cd api
docker compose up -d --build

# 2. Frontend (en otra terminal)
cd webapp
docker compose up -d --build
```

- Webapp: http://localhost:4200
- API / Swagger: http://localhost:8080/swagger

Instrucciones detalladas, variables de entorno y ejecución local sin Docker en el
README de cada proyecto.

## Git flow

```
main
 └── develop
      └── andres-cabezas
```

---

# Parte teórico-práctica

## 2.1. Diagrama de componentes

![Diagrama de componentes](./assets/diagrama.png)

`webapp/` y `api/` son dos stacks Docker independientes (cada uno con su propio
`docker-compose.yml`). El navegador consume la API directamente por HTTP/JSON; la
API se organiza en tres capas (Controllers → Services → Repositories) sobre EF Core,
que persiste en MySQL.

## 2.2. Mecanismos de seguridad para proteger el acceso a los datos

Esta prueba no pedía autenticación explícitamente, así que no se implementó, pero
para una versión productiva se incluiría:

- **Autenticación y autorización**: JWT (o OAuth2/OpenID Connect) en la API, con
  roles/políticas por endpoint (p. ej. solo un rol "ventas" puede contratar servicios).
- **HTTPS obligatorio** en todos los servicios (hoy el docker-compose expone HTTP
  plano por simplicidad de la prueba); certificados gestionados vía un reverse proxy
  (Nginx/Traefik) o el balanceador del proveedor cloud.
- **CORS restringido** a los orígenes conocidos del frontend (ya implementado:
  `FrontendOrigins` en `appsettings.json`, en vez de `AllowAnyOrigin`).
- **Validación de entrada en el servidor** (ya implementado con DataAnnotations),
  independiente de la validación en el cliente, para no confiar nunca en el frontend.
- **Principio de mínimo privilegio en la base de datos**: un usuario de MySQL propio
  de la API con permisos solo sobre `celsia_internet` (no `root`), como ya se
  configura en el `docker-compose.yml` (`MYSQL_USER=celsia` vs. el usuario `root`).
- **Secretos fuera del código**: cadenas de conexión y contraseñas vía variables de
  entorno o un gestor de secretos (Azure Key Vault, AWS Secrets Manager, Vault), nunca
  committeadas en `appsettings.json` en un entorno real.
- **Protección contra inyección SQL**: ya cubierta al usar EF Core con consultas
  parametrizadas (no se concatena SQL en ningún punto del código).
- **Rate limiting** y **logging/auditoría** de operaciones sensibles (alta/baja de
  clientes y servicios) para detectar abuso o accesos indebidos.

## 2.3. Estrategias de escalabilidad (proyección: 1.000.000 de clientes/año)

- **Escalado horizontal de la API**: al ser *stateless* (sin sesión en memoria), se
  pueden correr múltiples réplicas del contenedor `api` detrás de un balanceador de
  carga (Kubernetes HPA, o varias instancias del contenedor en el orquestador que se use).
- **Base de datos**: separar lecturas de escrituras con réplicas de solo lectura de
  MySQL (o migrar a Aurora/Cloud SQL gestionado) para las consultas de listado y
  detalle, que serán mucho más frecuentes que las escrituras.
- **Índices**: la PK de `clientes` (`identificacion`) y la PK compuesta de `servicios`
  (`identificacion, servicio`) ya cubren las consultas principales (búsqueda por
  identificación y sus servicios); si aparecen filtros nuevos (por `servicio`, por
  rango de fechas de facturación) se agregarían índices secundarios específicos.
- **Cache**: cachear catálogos estáticos (tipos de identificación, servicios
  disponibles) y, si el volumen de consultas lo justifica, resultados de consulta por
  identificación con invalidación al escribir (Redis).
- **Particionamiento/archivado**: con el tiempo, particionar o archivar servicios
  antiguos/facturación histórica fuera de la tabla transaccional caliente.
- **CDN + build estático** para el frontend: los assets de Angular son estáticos, se
  sirven perfectamente desde un CDN (CloudFront/Cloudflare) en vez de un solo Nginx.
- **Observabilidad**: métricas y health checks (ya hay uno para MySQL) para escalar
  con base en datos reales de carga, no de forma especulativa.

## 2.4. Patrón(es) de diseño usados y justificación

Se aplicó **un** patrón por capa, evitando mezclar varios sin necesidad, tal como
pide el enunciado:

- **Backend – Repository Pattern**: `IClienteRepository` / `IServicioRepository`
  desacoplan el acceso a datos (EF Core) de la lógica de negocio. La capa `Services`
  depende de las interfaces (inyectadas por DI), no de EF Core directamente. Esto
  permite cambiar de proveedor de datos o testear la lógica de negocio con un doble de
  prueba sin tocar `Services` ni `Controllers`. Los `Controllers` quedan delgados:
  solo traducen HTTP ↔ DTOs y delegan en `Services`.
- **Frontend – Service Injection Pattern (Angular)**: `ClienteService` /
  `ServicioService`, decorados con `@Injectable({ providedIn: 'root' })`, encapsulan
  toda la comunicación HTTP y se inyectan en los componentes vía `inject()`. Los
  componentes no conocen `HttpClient` ni las URLs de la API; si cambia el backend o
  la forma de autenticarse, solo cambian los servicios.

No se agregaron patrones adicionales (por ejemplo, Unit of Work o CQRS) porque, dado
el alcance de la prueba (dos entidades, operaciones CRUD directas), habrían sido
complejidad sin beneficio real.

## 2.5. Recomendaciones para alta transaccionalidad

- **Transacciones explícitas** cuando una operación toque más de una tabla de forma
  atómica (hoy cada operación toca una sola fila/tabla, pero si se agregara, por
  ejemplo, facturación conjunta cliente+servicio, se envolvería en una transacción de
  EF Core: `context.Database.BeginTransactionAsync()`).
- **Connection pooling**: ya lo provee Pomelo/MySqlConnector por defecto; en
  producción, dimensionar el pool según el número de réplicas de la API.
- **Índices y `EXPLAIN`** sobre las consultas más frecuentes (detalle de cliente con
  sus servicios) para evitar table scans conforme crecen las tablas.
- **Evitar N+1**: la consulta de detalle ya usa `Include()` para traer cliente +
  servicios en una sola ida a la base de datos, en vez de una consulta por servicio.
- **Escrituras idempotentes / manejo de duplicados a nivel de base de datos**: la PK
  compuesta de `servicios` y la PK de `clientes` ya garantizan que un duplicado falle
  a nivel de motor (capturado por el middleware y traducido a `409`), evitando
  condiciones de carrera entre el chequeo de existencia y el `INSERT`.
- **Particionar picos de escritura**: si la contratación de servicios se concentra en
  campañas puntuales, usar una cola (p. ej. RabbitMQ/SQS) para amortiguar picos de
  escritura hacia la base de datos en lugar de escribir siempre de forma síncrona.
- **Réplicas de lectura** para separar el tráfico de consulta (alto volumen, baja
  latencia esperada) del tráfico de escritura (alta y última factura, contratación).

---

# 3. Redes

## 3.1. Router vs. switch

- **Switch**: opera en la capa 2 (enlace de datos), conecta dispositivos **dentro**
  de una misma red local (LAN) usando direcciones MAC. Se usa para interconectar
  equipos de una misma subred (PCs, servidores, APs) con baja latencia.
- **Router**: opera en la capa 3 (red), conecta **redes distintas** entre sí usando
  direcciones IP y toma decisiones de enrutamiento. Se usa para comunicar la LAN con
  otra red (otra sucursal, Internet) o para segmentar tráfico entre subredes/VLANs.

En resumen: switch para crecer dentro de una misma red; router para comunicar redes
diferentes.

## 3.2. Las 7 capas del modelo OSI

| # | Capa          | Función principal                                                        |
|---|---------------|----------------------------------------------------------------------------|
| 7 | Aplicación    | Interfaz con el usuario/aplicación (HTTP, DNS, SMTP).                      |
| 6 | Presentación  | Formato, cifrado y compresión de los datos (TLS, codificación de caracteres). |
| 5 | Sesión        | Establece, mantiene y cierra sesiones de comunicación entre dos hosts.     |
| 4 | Transporte    | Entrega extremo a extremo, control de flujo y errores (TCP, UDP).          |
| 3 | Red           | Enrutamiento y direccionamiento lógico entre redes (IP).                   |
| 2 | Enlace de datos | Entrega de tramas dentro de la misma red local, direccionamiento MAC (switches). |
| 1 | Física        | Transmisión de bits sobre el medio físico (cables, radiofrecuencia, conectores). |

## 3.3. TCP vs. UDP

- **TCP**: orientado a conexión, garantiza entrega ordenada y sin pérdidas
  (confirmaciones, retransmisión, control de flujo/congestión). Más "pesado" pero
  confiable. Ejemplo de uso: esta misma API REST sobre HTTP, o cualquier transferencia
  donde no se puede perder ni un byte (pagos, carga de archivos).
- **UDP**: sin conexión, no garantiza entrega ni orden, pero tiene menor latencia y
  overhead. Ejemplo de uso: videollamadas o streaming en vivo, donde es preferible
  perder un paquete y seguir en tiempo real antes que esperar una retransmisión.

## 3.4. Máscara de subred

Una máscara de subred indica qué parte de una dirección IP identifica la **red** y
cuál identifica el **host** dentro de esa red (p. ej. `255.255.255.0` o `/24` dice
que los primeros 24 bits son de red y los 8 restantes son de host, permitiendo 254
hosts útiles). Para dividir una red más grande en subredes más pequeñas, se toman
bits prestados de la porción de host y se agregan a la porción de red (subneteo/
VLSM): cada bit adicional en la máscara duplica el número de subredes posibles y
reduce a la mitad los hosts disponibles por subred. Así se puede, por ejemplo, dividir
una red `/24` en cuatro subredes `/26` para segmentar tráfico entre departamentos o
ambientes sin desperdiciar direcciones IP.

## 3.5. Protocolos de enrutamiento dinámico

- **RIP (Routing Information Protocol)**: vector distancia, elige la ruta con menor
  número de saltos; simple pero limitado a redes pequeñas (máx. 15 saltos).
- **OSPF (Open Shortest Path First)**: estado de enlace; cada router construye un
  mapa completo de la topología y calcula la ruta más corta (Dijkstra) según costo
  (ancho de banda). Ampliamente usado en redes empresariales.
- **EIGRP (Enhanced Interior Gateway Routing Protocol)**: híbrido (Cisco), combina
  ventajas de vector distancia y estado de enlace, converge rápido.
- **BGP (Border Gateway Protocol)**: protocolo de vector de ruta usado **entre**
  sistemas autónomos (el protocolo que efectivamente sostiene el enrutamiento de
  Internet), basado en políticas y atributos de ruta más que en una sola métrica.

En general, estos protocolos permiten que los routers intercambien información sobre
las redes que conocen y recalculen automáticamente las mejores rutas cuando la
topología cambia (un enlace cae, se agrega un nuevo segmento), sin intervención manual.
