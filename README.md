# DientesLimpios 🪥🦷

**DientesLimpios** es un sistema de software desarrollado en **C# / .NET** diseñado bajo los principios de **Arquitectura Limpia (Clean Architecture)**. El proyecto está enfocado en la gestión odontológica (clínicas, turnos, pacientes, tratamientos e historia clínica), garantizando un diseño desacoplado, escalable, mantenible y testeable.

---

## 🏗️ Arquitectura del Proyecto (Clean Architecture)

El proyecto sigue la separación de responsabilidades en capas concéntricas, manteniendo el dominio y las reglas de negocio en el núcleo, independientes de tecnologías de infraestructura, frameworks o bases de datos externas:

```
DientesLimpios/
├── DientesLimpios.API              # Capa de Presentación / Controladores HTTP y Endpoints
├── DientesLimpios.Aplicacion       # Casos de Uso, CQRS, Interfaces, DTOs, Validaciones y Servicios
├── DientesLimpios.Dominio          # Entidades de Negocio, Value Objects, Excepciones del Dominio
├── DientesLimpios.Identidad        # Gestión de Autenticación, Usuarios, Roles, JWT y Seguridad
├── DientesLimpios.Infraestructura   # Servicios externos, Notificaciones, Logs, Integraciones
├── DientesLimpios.Persistencia     # Acceso a Datos, DbContext (Entity Framework Core), Repositorios y Migraciones
├── DientesLimpios.Pruebas          # Pruebas Unitarias, de Integración y de Comportamiento (Tests)
├── DientesLimpios.sln              # Solución de Visual Studio / .NET
└── DientesLimpios.slnLaunch.user   # Configuración de inicio de Visual Studio
