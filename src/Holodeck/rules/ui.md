# UI

- The UI holds no business logic. It only talks to the API.
- Pages and components never use `HttpClient` directly. They depend on the UI's own interfaces, implemented as typed clients.
- Component code goes in a code-behind file, `<Component>.razor.cs`, not in an `@code` block. Inject dependencies there, not with `@inject`.
- The UI is organised by vertical slice. Each feature has its own top-level folder, holding its `Pages/`, `Components/` and `Clients/` as needed. Things used by more than one feature go in `Shared/`.
- Design for phones as well as desktop. The app is used from a phone.
