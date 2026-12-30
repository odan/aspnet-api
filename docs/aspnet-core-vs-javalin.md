# ASP.NET Core and Javalin in the two minimal API projects

## Short summary

- **HTTPS and SNI.** Kestrel selects PEM certificates by hostname and watches for Certbot renewals.
- **Dependency injection.** The built-in container manages services and their request-scoped lifetimes.
- **Parameter and JSON binding.** Handler parameters can receive typed route values, JSON bodies, and services.
- **OpenAPI.** Endpoint definitions supply route and parameter metadata with less duplication.
- **Middleware.** The application composes logging, authentication, and error handling in an ordered pipeline.
- **Authorization.** One policy protects the entire API route group and supplies metadata for its documentation.
- **Configuration.** The host loads application settings, environment overrides, and command-line arguments.
- **Connection pooling.** The Npgsql driver pools PostgreSQL connections by default.
- **Asynchronous I/O.** A request cancellation token can reach the database query.
- **Transactions.** A handler can manage one transaction across several repository calls in a linear sequence.
- **Error responses.** Built-in Problem Details types support consistent HTTP errors.
- **HTTP logging.** Logging fields, body limits, and redaction are configurable.
- **Testable time.** The .NET testing package provides a reusable fake clock.
- **Integration testing.** A test host supplies an HTTP client and lets tests replace application services.
- **Named routes.** A create handler can generate a resource URL from its registered lookup route.
- **Development speed.** Less integration code to write and maintain can make routine API changes faster.

## Where ASP.NET Core has advantages over this Javalin project

The clearest example is `GET /api/users/{id}`. In the C# handler, the method signature declares the repository, the
typed `id`, and the request cancellation token. In the Java handler, the constructor receives the repository, the
handler reads and converts `id` from the request context, and an `@OpenApi` annotation describes the route and
parameter separately.

<table>
<thead>
<tr><th>Area</th><th>Practical advantage in the ASP.NET Core project</th></tr>
</thead>
<tbody>
<tr>
<th scope="row"><strong>1. HTTPS, SNI, and Certbot</strong></th>
<td>
Kestrel maps hostnames to PEM certificate and key files through configuration. Its certificate watcher can pick up
Certbot renewals without a custom watcher class. The Java project currently configures an HTTP listener.
</td>
</tr>
<tr>
<th scope="row"><strong>2. Dependency injection and request scope</strong></th>
<td>
The built-in container gives repositories, <code>QueryFactory</code>, and database connections a request-scoped
lifetime through <code>AddScoped</code>. The Java project uses Guice and a route adapter that resolves handlers from
its injector.
</td>
</tr>
<tr>
<th scope="row"><strong>3. Parameter and JSON binding</strong></th>
<td>
Minimal API handlers can declare typed route values, request-body objects, and services directly in their
signatures. <code>System.Text.Json</code> handles JSON serialization. The Java project configures Jackson and reads
input through Javalin’s <code>Context</code>.
</td>
</tr>
<tr>
<th scope="row"><strong>4. OpenAPI with less duplication</strong></th>
<td>
ASP.NET Core derives the HTTP method, route template, and parameter information from the endpoint definition. Java’s
<code>@OpenApi</code> annotations repeat several of those details. Explicit response metadata still matters in C#,
particularly for handlers returning <code>IResult</code>. Both projects add Swagger UI separately.
</td>
</tr>
<tr>
<th scope="row"><strong>5. Middleware pipeline</strong></th>
<td>
The application composes forwarded headers, exception handling, HTTP logging, authentication, and authorization in
one ordered pipeline. Javalin also provides request hooks. The practical ASP.NET Core advantage is the range of
ready-made components that participate in the pipeline.
</td>
</tr>
<tr>
<th scope="row"><strong>6. Authorization for route groups</strong></th>
<td>
<code>MapGroup("/api").RequireAuthorization("ApiKey")</code> protects every endpoint added to the group. The OpenAPI
transformer reads the same policy metadata to document authentication. The Java project checks the path prefix in a
<code>before</code> handler and documents security separately.
</td>
</tr>
<tr>
<th scope="row"><strong>7. Configuration loading</strong></th>
<td>
<code>WebApplication.CreateBuilder</code> combines JSON settings, environment-specific files, environment variables,
and command-line arguments. The Java project assembles its configuration with <code>SmallRyeConfigBuilder</code> and
exposes it through a typed <code>AppConfig</code> interface.
</td>
</tr>
<tr>
<th scope="row"><strong>8. PostgreSQL connection pooling</strong></th>
<td>
Npgsql enables pooling by default, so the C# project can open and dispose of logical connections without configuring
a separate pool. The Java project constructs a <code>HikariDataSource</code> and closes it during shutdown. This
advantage comes from the database driver.
</td>
</tr>
<tr>
<th scope="row"><strong>9. Asynchronous I/O and cancellation</strong></th>
<td>
<code>GetUser</code> passes the request’s <code>CancellationToken</code> through the repository to the asynchronous
query. This gives the database operation a chance to stop when the client disconnects. The corresponding Java
handler makes a synchronous repository call.
</td>
</tr>
<tr>
<th scope="row"><strong>10. Explicit transaction boundaries</strong></th>
<td>
The project’s <code>ITransactionFactory</code> lets a handler open a transaction, pass it to several repositories,
and commit in the same method. The Java project uses <code>TransactionRunner.execute(...)</code>, with jOOQ managing
commit and rollback around the callback. The C# approach suits use cases where the handler should show the
transaction boundary explicitly.
</td>
</tr>
<tr>
<th scope="row"><strong>11. Exception handling and Problem Details</strong></th>
<td>
Both applications map exceptions to HTTP responses centrally. ASP.NET Core supplies
<code>AddProblemDetails()</code>, <code>Results.Problem(...)</code>, and validation problem types. The Java project
defines its own response models and registers handlers for individual exception types.
</td>
</tr>
<tr>
<th scope="row"><strong>12. HTTP logging and redaction</strong></th>
<td>
The C# project configures logging fields, body-size limits, combined request and response entries, and redaction
through existing extensions. The Java project implements its own request logger. Sensitive JSON body fields still
need deliberate handling when body logging is enabled.
</td>
</tr>
<tr>
<th scope="row"><strong>13. Testable time</strong></th>
<td>
Both projects inject a clock. The .NET test package supplies <code>FakeTimeProvider</code>, which the test host
substitutes for <code>TimeProvider.System</code>. The Java project maintains its own <code>TestClock</code>
implementation.
</td>
</tr>
<tr>
<th scope="row"><strong>14. Integration testing through the application host</strong></th>
<td>
<code>WebApplicationFactory&lt;Program&gt;</code> supplies a test host and an <code>HttpClient</code> that exercises
the application pipeline. Tests can replace individual dependencies, such as the clock or logger. The Java project
provides its test setup through a custom JUnit extension and API client.
</td>
</tr>
<tr>
<th scope="row"><strong>15. URL generation from named routes</strong></th>
<td>
<code>CreateUser</code> uses <code>Results.CreatedAtRoute(...)</code> to generate the <code>Location</code> header
for a <code>201 Created</code> response. Changing the named <code>GetUser</code> route’s path updates the generated
URL without requiring a second path edit in <code>CreateUser</code>.
</td>
</tr>
<tr>
<th scope="row"><strong>16. Development speed and maintenance</strong></th>
<td>
Binding and OpenAPI both use the endpoint definition. Changing a route parameter therefore takes fewer coordinated
edits. Less integration code to write, review, and maintain can make routine API changes faster.
</td>
</tr>
</tbody>
</table>
