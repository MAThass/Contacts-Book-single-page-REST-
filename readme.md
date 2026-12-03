## Contacts Book using single web-page & REST api

## Technology
**Backend:** ASP.NET Core Web API, Entity Framework Core, SQLite, BCrypt.Net, Cookie Authentication, Swagger

**Frontend:** Blazor WebAssembly, Bootstrap, Font Awesome, ASP.NET Authorization

**Containerization:** Docker, Docker Compose

**Tools:** JetBrains Rider, .NET

### Containerization
The application is containerized using Docker with a two-stage Dockerfile. The first stage
uses the full .NET 8 SDK image to restore dependencies and publish the application in Release
mode. The second stage uses the lightweight ASP.NET 8 runtime image to keep the final image
size minimal. Docker Compose is used to run the container with a single command. The container runs as the
non-root `app` user. The SQLite database file is stored in the named Docker volume
`contacts-data` (mounted at `/app/data`), so data persists between container restarts.
A named volume is used instead of a bind mount because it works on hosts with SELinux
(e.g. Fedora/RHEL) and keeps the correct file ownership. The application is exposed on port 8888.

# Classes/Components Backend
The backend is an ASP.NET Core Web API application. It follows a layered structure:
entities define the data model, AppDbContext exposes them to the database via Entity
Framework Core, and controllers handle incoming HTTP requests. Authentication is
cookie-based — no JWT tokens are used. The database engine is SQLite.
## Entities
* **Contact:** Contains data for contact with getters and setters
* **User:** Contains data for User, required to log in, with getters and setters
## Data
* **AppDbContext:** Inherits from `DbContext` (Entity Framework Core). Exposes two tables: `Users` and `Contacts`. Receives configuration (connection string) via `DbContextOptions` injected through the constructor.
## Controllers
* **AuthController:** Handles user authentication via cookie-based sessions (`/api/auth`).
  * `POST /api/auth/login` — validates credentials and issues an HTTP-only session cookie
  * `POST /api/auth/register` — creates a new user account with a hashed password
  * `GET /api/auth/current-user` — returns the authentication status of the current session
  * `POST /api/auth/logout` — removes the session cookie and signs the user out
* **ContactsController:** Handles all CRUD operations on contacts via REST API (`/api/contacts`).
    * `GET /api/contacts` — returns all contacts, accessible without authentication
    * `POST /api/contacts` — creates a new contact, requires authentication
    * `PUT /api/contacts/{id}` — updates an existing contact, requires authentication
    * `DELETE /api/contacts/{id}` — deletes a contact by ID, requires authentication
## Program.cs: 
Entry point of the backend application. Configures all services and the HTTP request pipeline.
  * Registers controllers, Swagger, cookie authentication and Entity Framework with SQLite
  * On startup, creates the database if it does not exist and seeds it with 3 sample contacts
  * Configures middleware order: static files -> routing -> authentication -> authorization -> controllers

# Classes/Components Frontend
The frontend is a Blazor WebAssembly application generated from the default Blazor WASM
template in JetBrains Rider. It communicates with the backend exclusively through HTTP
calls to the REST API. Authentication state is managed client-side via a custom
CookieAuthenticationStateProvider which checks the session cookie on every page load.
UI access to write operations (add, edit, delete) is restricted using Blazor's built-in
AuthorizeView component. The default Rider template structure was preserved: App.razor as
the root component, MainLayout and NavMenu in the Layout folder, and pages in the Pages folder.
## Layout
* **MainLayout:** Main application layout. Renders the sidebar with navigation and the top bar.
  Displays a logout button only when the user is authenticated. On logout, calls the backend
  to remove the session cookie, notifies the authentication state provider, and redirects to the login page.
* **NavMenu:** Collapsible sidebar navigation component. Contains links to Home, Contacts List
  and Log in pages. On mobile, the menu can be toggled with a hamburger button.

## Pages
* **ContactsList:** Page displaying the full list of contacts fetched from the API.
  * Loads all contacts on initialization via `GET /api/contacts`
  * Authenticated users can add, edit and delete contacts — buttons are hidden for guests
  * Add and edit forms include client-side validation of email and phone number
  * Contact details and edit form are displayed in a side panel on the right
  * Errors returned by the API are parsed and displayed inline below the form
* **Home:** Landing page of the application. Displays a welcome message to the user.
* **Login:** Authentication page handling both login and registration in a single form.
  * Submitting the form attempts to log in via `POST /api/auth/login`
  * If the email is not found (404), a registration button appears to create a new account
  * Client-side validation checks email format and password strength before sending the request
  * On successful login, notifies the auth state provider and redirects to the Contacts List page.
## Other
* **App:** Root component of the Blazor WASM application. Wraps the router with
  `CascadingAuthenticationState` to make authentication state available to all child
  components including `AuthorizeView`. Handles unknown routes with a 404 message.
* **CookieAuthenticationStateProvider:** Custom authentication state provider for Blazor WASM.
  Extends `AuthenticationStateProvider` to support cookie-based sessions.
  * On every auth state check, calls `GET /api/auth/current-user` to verify the session cookie
  * Returns an anonymous state if the user is not authenticated or the request fails
  * Exposes `NotifyUserLogin` and `NotifyUserLogout` methods so Login and MainLayout pages
    can instantly update the UI without a full page reload
* **Program.cs:** Entry point of the Blazor WASM frontend. Configures all services before
  the application starts.
  * Registers `HttpClient` with the base address pointing to the backend host
  * Enables Blazor authorization core and cascading authentication state
  * Registers `CookieAuthenticationStateProvider` as both `AuthenticationStateProvider`
    (for Blazor internals) and as a concrete type (for direct injection in Login and MainLayout)


## Deployment

```bash
git clone https://github.com/MAThass/Contacts-Book-single-page-REST-.git
cd Contacts-Book-single-page-REST-
docker compose up --build
```

The application is then available at http://localhost:8888.

The container runs with `ASPNETCORE_ENVIRONMENT=Production`, so Swagger is disabled.
To enable Swagger (http://localhost:8888/swagger), change it to `Development` in `docker-compose.yml`.

To remove the container together with the database volume:

```bash
docker compose down -v
```
