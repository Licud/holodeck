# Architecture

The solution follows clean architecture.

- The application layer is the core. It defines the interfaces for anything it needs from outside, such as saving data or calling an external API.
- Each outside concern lives in its own library, which references the application layer and implements those interfaces.
- Implementations stay internal to the library.
- The application layer never references those libraries.
- View models shared by the API and the UI live in a contracts library that references no other project.
- Enums and concepts shared across the application live in a domain project that references no other project. DTOs stay in the application layer.
- Projects are organised by vertical slice: each feature has its own top-level folder, named the same across projects.

## Registrations

- A library stands on its own: it registers its own services through one method.
- Every project keeps that method in `DependencyInjection/Registrations.cs`.
- If a library needs configuration, the method takes an `Action<AppConfiguration>`. `AppConfiguration` is the library's own class, with an internal constructor.
- Startup projects, such as the API and UI, take `IConfiguration` instead, since their settings come from app settings or environment variables.

## Boundaries

DTOs belong to layer boundaries. When the application layer does real work with incoming data, it maps the DTO into an internal type first, so logic never depends on a boundary shape. Data that is only passed through, with no processing, needs no intermediate type.

Database entities are internal to the persistence project and never leave it. Only DTOs go in and out, and the application layer does not care how data is stored.
