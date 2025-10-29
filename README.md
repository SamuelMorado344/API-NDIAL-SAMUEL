# NDial

## Descripción General

**NDial** es una solución desarrollada en **.NET** orientada a la construcción de servicios backend escalables, seguros y mantenibles.  
El proyecto sigue principios de **arquitectura limpia (Clean Architecture)** y **buenas prácticas de ingeniería de software**, garantizando separación de responsabilidades, alta cohesión y bajo acoplamiento entre componentes.

Su propósito principal es proporcionar una API modular y extensible que facilite la gestión de flujos de comunicación o integración entre sistemas.

---

## Arquitectura del Proyecto

La arquitectura de **NDial** está basada en un enfoque multicapa, donde cada módulo cumple un rol claramente definido:

| Capa | Descripción | Ejemplos de componentes |
|------|--------------|--------------------------|
| **API (Presentación)** | Expone los endpoints HTTP y gestiona las solicitudes externas. Implementa controladores, validaciones y respuestas estandarizadas. | `Program.cs`, `Api.csproj`, `Controllers/` |
| **Aplicación (Lógica de Negocio)** | Contiene los casos de uso, servicios de aplicación y lógica empresarial. Interactúa con las capas inferiores a través de interfaces. | `Application/` |
| **Dominio (Entidades)** | Define las entidades, agregados y reglas de negocio puras. No depende de frameworks externos. | `Domain/` |
| **Infraestructura (Persistencia y servicios externos)** | Implementa los repositorios, acceso a base de datos y clientes externos. | `Infrastructure/` |

El proyecto utiliza **inyección de dependencias (Dependency Injection)** como mecanismo central para desacoplar las capas, siguiendo las recomendaciones de **Microsoft.Extensions.DependencyInjection**.

---

## Estructura del Proyecto

```
NDial/
│
├── NDial.sln
├── Directory.Build.props
├── Directory.Build.targets
├── Directory.Packages.props
│
├── Api/
│   ├── Api.csproj
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   └── Api.http
│
├── Application/              # Lógica de negocio y casos de uso
├── Domain/                   # Entidades y modelos de dominio
├── Infrastructure/            # Persistencia y servicios externos
└── README.md
```

> **Nota:** Algunos módulos pueden no estar presentes en esta versión inicial, pero la arquitectura está diseñada para escalar hacia un modelo completo de Clean Architecture.

---

## Tecnologías y Dependencias Clave

- **.NET 8 / .NET 7** — Plataforma base de desarrollo.
- **ASP.NET Core Web API** — Framework para la construcción de APIs RESTful.
- **Dependency Injection** — Para la gestión de servicios y componentes.
- **Entity Framework Core (opcional)** — ORM para persistencia de datos.
- **Swagger / Swashbuckle** — Documentación interactiva de endpoints.
- **Serilog / ILogger** — Mecanismo de logging estructurado.
- **xUnit / NUnit / MSTest** — Frameworks de pruebas unitarias.

---

## Configuración e Instalación

1. **Clonar el repositorio**

   ```bash
   git clone https://github.com/emmarubado-dev/NDial.git
   cd NDial
   ```

2. **Restaurar dependencias**

   ```bash
   dotnet restore
   ```

3. **Compilar la solución**

   ```bash
   dotnet build
   ```

4. **Ejecutar el proyecto API**

   ```bash
   cd Api
   dotnet run
   ```

5. **Ver la API en funcionamiento**

   - URL base: `https://localhost:5001` o `http://localhost:5000`
   - Documentación Swagger: `https://localhost:5001/swagger`

---

## Ejemplo de Consumo de API

Ejemplo de solicitud `curl` para un endpoint genérico:

```bash
curl -X GET "https://localhost:5001/api/v1/ejemplo" -H "accept: application/json"
```

Respuesta esperada:

```json
{
  "resultado": "OK",
  "mensaje": "Operación exitosa",
  "data": { ... }
}
```

---

## Despliegue y Entornos

El proyecto está preparado para múltiples entornos:

- `Development` — Entorno local con configuración de depuración.
- `Staging` — Entorno intermedio para pruebas previas a producción.
- `Production` — Entorno final optimizado para rendimiento y seguridad.

### Despliegue sugerido

1. Publicar la aplicación:

   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. Configurar variables de entorno (`ASPNETCORE_ENVIRONMENT`, `ConnectionStrings`, etc.).
3. Implementar en infraestructura deseada (Azure App Service, AWS, contenedores Docker, IIS, etc.).

---

## Mantenimiento y Escalabilidad

- La estructura modular permite agregar nuevos servicios o endpoints sin afectar las capas principales.  
- Se recomienda mantener las dependencias actualizadas mediante `dotnet outdated` o herramientas equivalentes.  
- Las pruebas unitarias deben residir en un proyecto separado (`NDial.Tests/`) para garantizar calidad continua.

---

## Licencia

Este proyecto está licenciado bajo los términos de la **Licencia MIT**.  
Consulta el archivo `LICENSE` para más información.

---

## Contacto

**Equipo de Desarrollo NDial**  
- Responsable Técnico: *Emma Rubado*  
- Correo: [contacto@ndial.dev](mailto:contacto@ndial.dev)  
- Repositorio: [https://github.com/emmarubado-dev/NDial](https://github.com/emmarubado-dev/NDial)

---

© 2025 NDial — Todos los derechos reservados.
