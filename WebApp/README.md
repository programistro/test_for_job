Wallet
======

Backend for a wallet: ASP.NET Core (C#) + EF Core + PostgreSQL + Docker.

The project is a C# port of the original NestJS + Prisma + GraphQL template:
same database schema, same seed data, same Docker layout, and a single
health endpoint (`GET /ping`). OpenAPI docs are exposed via Swagger UI and
Scalar.

The full task description is provided separately. You are responsible for
everything in your final repository, including what came with this template.

Before submitting, answer every `<!-- OWNER: ... -->` block in
[`DECISIONS.md`](DECISIONS.md) yourself, in your own words.

## Layout

- `WebApp/` — ASP.NET Core project (`net11.0`, minimal API).
  - `Models/` — `User`, `Account`, `Transaction`, `TransactionStatus`.
  - `Data/WalletDbContext.cs` — EF Core model mapping to the original
    tables (`users`, `accounts`, `transactions`, PG enum `transaction_status`).
  - `Data/SeedData.cs` — seed data (`HasData`), inserted by the migration.
  - `Migrations/` — `InitialCreate` creates the schema and inserts the seed.
- `compose.yaml` — PostgreSQL + app.
- `Makefile`, `DECISIONS.md`.

## Configuration

Set the connection string in `WebApp/appsettings.json`:

```json
"ConnectionStrings": {
  "Wallet": "Host=localhost;Port=5432;Database=wallet;Username=postgres;Password=postgres"
}
```

The `DATABASE_URL` environment variable takes precedence over the config
value (used by Docker Compose).

## Getting started

```bash
make up        # docker compose up --build (db + webapp; migrations run on startup)
make down      # stop and remove containers and volumes
make migrate   # optional for running locally: dotnet ef database update
```

EF Core migrations are applied automatically when the application starts
(`WebApp/Data/DatabaseMigration.cs`, called from `WebApp/Program.cs`). A
PostgreSQL advisory lock serializes startup across replicas, so several
instances can start at the same time and migrations run only once.

`make up` starts the whole environment: PostgreSQL and the backend with
automatic migrations. The API is published directly on port 8080
(`http://localhost:8080`). Run `make migrate` only if you start the backend
directly with `dotnet run` against a local database.

## GraphQL

Endpoint: `POST /graphql` (IDE — `GET /graphql/`, works when introspection
is enabled; it is on in `Development`, off in `Production`, and can be
overridden with `GraphQL:AllowIntrospection` / `GraphQL__AllowIntrospection`).

Implemented schema:

- `Query.user(name: String!): User` with `id`, `name`, `accounts` and
  `monthlyStats`.
- `Account` with `id`, `currency`, `balance`, `available` and `transactions`.
- `Transaction` with `id`, `accountFromId`, `accountToId`, `amount`,
  `status`, `parentId` and `createdAt`.
- `MonthlyStats` with `month`, `currency`, `income`, `expense` and `count`.
- Mutations `deposit(input: DepositInput!)`, `withdraw(input: WithdrawInput!)`
  and `transfer(input: TransferInput!)`, each returning `TransactionPayload`
  (`transactionId`, `amount`, `balance`, `available`, `createdAt`).

Amounts are stored as `numeric(19,4)` and exposed as GraphQL `Decimal`
(so `0.1 + 0.2` stays exactly `0.3`).

```graphql
query {
  user(name: "Alice") {
    id
    name
    accounts {
      id
      currency
      balance
      available
    }
    monthlyStats {
      month
      currency
      income
      expense
      count
    }
  }
}
```

```bash
curl -s http://localhost:8080/graphql \
  -H 'Content-Type: application/json' \
  -d '{"query":"{ user(name: \"Alice\") { id name accounts { id currency balance available } } }"}'
```

```graphql
mutation {
  deposit(input: {
    accountId: 101
    amount: 100
    requestId: "0c29337d-a644-4b33-aee6-76f747c6596d"
  }) {
    transactionId
    amount
    balance
    available
    createdAt
  }
}
```

Money mutations lock the affected account rows with `SELECT ... FOR UPDATE`
inside a database transaction (transfers lock both accounts in id order), so
concurrent replicas cannot overdraw an account.

`requestId` is an optional idempotency key for `deposit`, `withdraw` and
`transfer`: repeating the same mutation with the same `requestId` returns the
existing transaction payload without applying the operation again. Reusing a
`requestId` with different parameters fails with `REQUEST_ID_CONFLICT`.
Uniqueness is enforced by a partial unique index on `transactions.request_id`
(seed rows use the empty UUID sentinel).

Domain errors use the codes `INVALID_INPUT`, `ACCOUNT_NOT_FOUND`,
`INSUFFICIENT_FUNDS`, `CURRENCY_MISMATCH` and `REQUEST_ID_CONFLICT`.

Production safeguards configured in `WebApp/BuilderExtensions.cs`:
max execution depth (10), parser limits (fields/tokens/nodes), execution
timeout (15 s), error sanitization outside Development, structured request
logging, introspection disabled in Production by default.

## Endpoints once running

- `GET http://localhost:8080/ping` — returns `pong`
- `POST http://localhost:8080/graphql` — GraphQL API
- `GET http://localhost:8080/graphql/` — GraphQL IDE (Development)
- `/swagger` — Swagger UI (`/swagger/v1/swagger.json` — OpenAPI document)
- `/scalar/v1` — Scalar UI
