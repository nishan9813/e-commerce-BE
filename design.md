# E-commerce backend design

The backend will use one ASP.NET Core API project organized by feature. Products, Categories, Cart, Orders, Payments, and Users each have a folder for their endpoints, models, and business logic. The API features compile together. Unit tests and integration tests have their own projects in the same solution.

The solution, API project, and test project shells follow this layout. The feature and persistence files are placeholders for future implementation.

## Target directory structure

```text
ECommerce/
├── src/
│   └── ECommerce.Api/
│       ├── ECommerce.Api.csproj               # ASP.NET Core project file
│       ├── Features/
│       │   ├── Products/
│       │   │   ├── Product.cs                 # Product entity
│       │   │   ├── ProductsEndpoints.cs       # Product HTTP routes
│       │   │   ├── ProductService.cs          # Product use cases and rules
│       │   │   ├── ProductDtos.cs             # Product request and response records
│       │   │   └── ProductValidator.cs        # Product request validation
│       │   ├── Categories/
│       │   ├── Cart/
│       │   ├── Orders/
│       │   │   ├── Order.cs                   # Order entity
│       │   │   ├── OrderItem.cs               # Line item with quantity and purchase price
│       │   │   ├── OrderStatus.cs             # Order lifecycle states
│       │   │   ├── OrdersEndpoints.cs         # Order HTTP routes
│       │   │   ├── OrderService.cs            # Order creation and status transitions
│       │   │   └── OrderDtos.cs               # Order request and response records
│       │   ├── Payments/
│       │   └── Users/
│       ├── Common/
│       │   ├── Exceptions/                   # Shared application exceptions
│       │   ├── Middleware/                   # Global HTTP error handling
│       │   ├── Extensions/                   # Shared service registration extensions
│       │   └── Result.cs                      # Optional shared result type
│       ├── Data/
│       │   ├── AppDbContext.cs                # EF Core database context
│       │   ├── Configurations/                # EF Core mappings by entity
│       │   │   └── ProductConfiguration.cs    # Product table and constraints
│       │   ├── Migrations/                    # Database schema changes
│       │   └── Seed/                          # Initial reference or development data
│       ├── Integrations/                      # Clients for external providers
│       ├── appsettings.json                   # Non-secret application settings
│       └── Program.cs                         # API entry point and startup wiring
├── tests/
│   ├── ECommerce.UnitTests/
│   │   └── ECommerce.UnitTests.csproj
│   └── ECommerce.IntegrationTests/
│       └── ECommerce.IntegrationTests.csproj
├── Directory.Build.props                      # Shared MSBuild settings
└── ECommerce.sln                              # Groups the API and test projects
```

## Feature responsibilities

| Feature | Owns |
| --- | --- |
| `Products/` | Product details, SKUs, prices, and product visibility. |
| `Categories/` | Category definitions, hierarchy, and product categorization. |
| `Cart/` | A shopper's selected items and quantities before checkout. |
| `Orders/` | Order creation, purchase-time prices and totals, and order status transitions. |
| `Payments/` | Payment initiation, payment status, and processing provider notifications. |
| `Users/` | User accounts, authentication flows, and profile operations. |

An endpoint accepts the HTTP request and returns the response. A DTO defines which fields the API accepts or returns. A validator checks input such as required fields and value ranges. A service coordinates a use case and applies business rules such as checking SKU uniqueness or deciding whether an order can be canceled. Entities hold the data and behavior the feature owns.

## Products file design

Products is the first feature. The initial scope is to create a product, list visible products, and retrieve a visible product by ID.

| File | Responsibility |
| --- | --- |
| `Features/Products/Product.cs` | Owns the product ID, name, SKU, price, currency, and storefront visibility. |
| `Features/Products/ProductsEndpoints.cs` | Defines the product routes, applies admin authorization to creation, passes input to the service, and turns outcomes into HTTP responses. |
| `Features/Products/ProductService.cs` | Coordinates product creation and reads. Applies the SKU uniqueness rule and filters storefront reads to visible products. Uses `AppDbContext` for persistence. |
| `Features/Products/ProductDtos.cs` | Defines the create request and product response. The request supplies the name, SKU, price, currency, and visibility. The response includes the generated ID. The list endpoint returns a page of product responses. |
| `Features/Products/ProductValidator.cs` | Checks request fields and reports errors by field. It covers a missing name or SKU, a negative price, and an invalid currency value. |
| `Data/Configurations/ProductConfiguration.cs` | Defines the product's database mapping, including price precision and a unique SKU constraint within the chosen store scope. The constraint handles concurrent requests that try to create the same SKU. |

### Proposed product routes

| Request | Access | Expected response |
| --- | --- | --- |
| `POST /api/products` | Store admin | `201 Created` after saving the product, `400 Bad Request` for invalid input, or `409 Conflict` for a duplicate SKU. |
| `GET /api/products` | Storefront | `200 OK` with a page of visible products in a consistent order. An empty catalog returns an empty page. |
| `GET /api/products/{id}` | Storefront | `200 OK` with a visible product or `404 Not Found` when the product is missing or hidden. |

When an admin creates a product, the endpoint checks authorization and validates the request. The service saves the entity through `AppDbContext`. The database enforces SKU uniqueness, and the endpoint returns the product response or a conflict if that SKU is already taken in the same store scope.

### Open decisions for Products

- **Store ownership.** A shared platform for independent merchants needs store-scoped queries and a unique constraint on store ID plus SKU. A database dedicated to one store can enforce SKU uniqueness across the product table.
- **Database provider.** The provider determines the migration and database-specific mapping for product prices.
- **Admin identity.** Product creation needs an authenticated admin. If the API hosts independent stores, authorization also needs to check the user's membership in the requested store.

## Orders file design

| File | Responsibility |
| --- | --- |
| `Order.cs` | Owns the order's identity, customer, items, totals, and current status. |
| `OrderItem.cs` | Records the product ID, product name, quantity, and unit price at purchase time so the order remains accurate when the catalog changes. |
| `OrderStatus.cs` | Names the possible order states. The order rules determine which transitions are allowed. |
| `OrdersEndpoints.cs` | Defines order routes and checks which orders the caller can create or view. |
| `OrderService.cs` | Creates orders at checkout. Reads current catalog prices, calculates totals on the server, and coordinates allowed status changes. |
| `OrderDtos.cs` | Defines fields the caller can submit and the order information the API returns. |

## Shared code and startup

- `Program.cs` registers dependencies, configures middleware, maps feature endpoints, and starts the API. Minimal API route definitions live in files such as `ProductsEndpoints.cs`.
- `Data/AppDbContext.cs` exposes persisted entities to the features and applies their EF Core mappings. `Data/Migrations/` records schema changes. `Data/Seed/` holds reference data or explicitly selected development data.
- `Integrations/` contains clients for payment gateways, email providers, and storage services. `Features/Payments/` owns the application's payment workflow and uses the gateway client when it needs to call the provider.
- `Common/` holds code shared across features. For example, global error handling can translate shared exceptions into consistent HTTP responses.
- `appsettings.json` contains application defaults. Secrets belong in environment variables or a secret store.
- `Directory.Build.props` holds build settings shared by multiple projects when needed. `ECommerce.sln` groups the projects for development and solution-wide builds.

## Test design

| Project | First cases |
| --- | --- |
| `ECommerce.UnitTests` | Check product validation for missing required fields and negative prices. Add order transition tests when Orders is implemented. |
| `ECommerce.IntegrationTests` | Start the API with a test database. Verify creation and retrieval of a visible product, exclusion of hidden products, duplicate SKU handling, and rejection of unauthorized writes. If the platform is shared, cover cross-store reads and writes. |

## Implementation order

1. Put the existing API under `src/ECommerce.Api/` and add it to the root solution. Keep the existing root and health endpoints working.
2. Define the Products model, request and response records, validation, and persistence. Create the first migration after deciding the database and store ownership model.
3. Wire the Products service and routes through `Program.cs`, including authentication and authorization for admin writes. Verify the create and storefront read flows with the test projects.
4. Add Categories, Cart, Orders, Payments, and the remaining Users features as their requirements are defined.
