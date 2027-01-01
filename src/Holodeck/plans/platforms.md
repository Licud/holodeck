# Platforms

Goal: add a platform from a Config page in the side menu, and see the platforms already added.

## Flow

UI `Config` page -> `IPlatformClient` -> API `platforms` -> `IPlatformService` -> `IPlatformRepository` -> persistence.

## Per layer

- Contracts: the view models for a new platform and a platform.
- Application: the service trims the name, gives the platform its ID and saves it through the repository interface.
- Persistence: holds platforms in memory until the database arrives, so they are lost when the API restarts.
- API: `GET platforms` and `POST platforms`, mapping between view models and DTOs. Allows the UI's origin through CORS.
- UI: a Config page holding a platforms card with an add form and the list.

## Settings

- UI `ApiBaseAddress`: where the API is. Without it, the UI calls its own address.
- API `Cors:AllowedOrigins`: the UI addresses allowed to call it.

Both are set for development only. The values for the Pi are still to be set.

## Not included

Editing or deleting platforms, and blocking duplicate names.
