# Decisions

Why this project is built the way it is, in the owner's own words. Each

Я написал проект на ASP.NET C#, так как владею этим стеком и полностью могу сам 
отвечать за технические решения. В качестве ORM я использовал EF Core


## Money type

Chosen: `amount` is `Float` / `DOUBLE PRECISION`.

я выбрал для amount тип decimal, в C# это идеальный тип для хранения баланса. 
Он более точный чем float или double и нет погрешности при операциях.

## Primary keys and seed data

Chosen: `SERIAL` ids.

я выбрал id int потому что это проще при реализации и в данном проекте этого 
хватит. Guid стоит использовать когда нужно лишний раз обезопасить базу данных 
от не санкционированных запросов.


## Balance and available

Chosen: _not decided yet_

все списания со счета идемпотентные. Добился благодаря транзакциям,SELECT * FROM 
accounts WHERE id = {accountId} FOR UPDATE, этот запрос блокирует сущность на 
уровне бд и разные реплики бекенда не смогут списать баланс дважды. К тому же у 
каждого запроса есть Guid requestId для предотвращения повторного выполнения 
запроса


## Monthly stats

Chosen: _not decided yet_

<!-- OWNER: how months are cut (time zone), what counts as income and
expense (own-account transfers, refunds, chargebacks), and what you do about
accounts in different currencies -->




## Mutations and concurrency

Chosen: _not decided yet_

<!-- OWNER: what stops two concurrent withdrawals or transfers from
overdrawing an account when the app runs in two replicas -->


## Nested data in GraphQL

Chosen: _not decided yet_

<!-- OWNER: how user -> accounts -> transactions / monthlyStats are loaded,
and what queries hit the database for the README query (without
transactions) -->


## Database initialization

Chosen: EF Core migrations run automatically on app startup via `DatabaseMigration.MigrateWithLockAsync` under a PostgreSQL advisory lock, so concurrent replicas serialize migration application (`WebApp/Data/DatabaseMigration.cs`, `WebApp/Program.cs`).

<!-- OWNER: how and where migrations run, what happens when two replicas
start at the same time, and how you would make them run exactly once -->
все иницилизируется в докере, от вас ничего не требуется

## Dockerfile

запускайте через docker compose up -d и открыть http://127.0.0.1:8080/graphql/ 
для запросов

## Template conventions

Chosen: _not decided yet_

<!-- OWNER: which conventions from .claude/skills you kept, changed or
removed, and why -->


## What I delegated

Chosen: _not decided yet_

<!-- OWNER: what you wrote or decided yourself, what you delegated to a
tool, and how you checked the result -->
