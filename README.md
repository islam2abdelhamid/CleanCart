# CleanCart

A learning project built while working through *Clean Architecture with
.NET*. The goal is to apply Clean Architecture principles, domain
modeling, and use-case-driven application design in a small e-commerce
domain.

> **Project status:** Work in progress. The repository currently
> contains the initial solution structure and early domain/application
> abstractions. Features and infrastructure are being added
> incrementally.

## Goals

-   Practice Clean Architecture with .NET.
-   Keep business rules independent from frameworks and persistence
    details.
-   Model core e-commerce concepts such as products and shopping carts.
-   Organize application behavior around explicit use cases.
-   Learn and apply dependency inversion, encapsulation, and
    domain-driven design concepts.
-   Add automated tests around domain behavior and application use
    cases.

## Solution structure

``` text
CleanCart/
├── CleanCart.Api/             # HTTP entry point and composition root
├── CleanCart.Application/     # Use cases and application abstractions
├── CleanCart.Domain/          # Domain entities and business rules
├── CleanCart.Infrastructure/  # Persistence and external implementation details
├── CleanCart.UnitTests/       # Automated tests
├── Common/                    # Currently a placeholder; keep only if shared code is needed
└── CleanCart.slnx
```

### Project responsibilities

  -----------------------------------------------------------------------
  Project                             Responsibility
  ----------------------------------- -----------------------------------
  `CleanCart.Domain`                  Core domain model and business
                                      invariants.

  `CleanCart.Application`             Use-case contracts, application
                                      workflows, and abstractions
                                      required by those workflows.

  `CleanCart.Infrastructure`          Implementations of persistence and
                                      other technical concerns.

  `CleanCart.Api`                     HTTP endpoints, request/response
                                      handling, dependency injection, and
                                      application startup.

  `CleanCart.UnitTests`               Tests for domain behavior and
                                      application logic.
  -----------------------------------------------------------------------

## Architecture principles

### Dependency rule

Dependencies should point toward the core of the application:

-   Domain should not depend on Application, Infrastructure, or API.
-   Application may depend on Domain.
-   Infrastructure implements abstractions defined by the inner layers.
-   API is the entry point and composition root; it wires
    implementations to their abstractions.

For example, an application use case can depend on
`IShoppingCartRepository`, while Infrastructure provides the concrete
repository implementation.

### Use cases

Application behavior is organized around explicit use cases. For
example:

``` csharp
namespace CleanCart.Application.Interfaces.UseCases;

public interface IAddItemToCartUseCase
{
    Task AddItemToCartAsync(AddItemToCartInput input);
}
```

The use case coordinates the workflow. Domain objects enforce the
business rules that protect their own state. Repositories abstract data
access.

### Domain model

The initial domain model includes:

-   `Product`
-   `ShoppingCart`
-   `ShoppingCartItem`

`ShoppingCart` is modeled as the aggregate root for cart operations.
Callers should use its behavior (for example, `AddItem`) rather than
directly changing its internal item collection.

## Getting started

### Prerequisites

-   .NET SDK 10.0 or later.
-   An IDE or editor that supports .NET, such as Visual Studio or Visual
    Studio Code.

### Restore and build

From the repository root:

``` bash
dotnet restore CleanCart.slnx
dotnet build CleanCart.slnx
```

### Run the API

``` bash
dotnet run --project CleanCart.Api
```

The API project currently uses the ASP.NET Core OpenAPI endpoint in
Development. Check the console output for the local URL, then open
`/openapi/v1.json` on that host to inspect the generated OpenAPI
document.

### Run tests

``` bash
dotnet test CleanCart.slnx
```

> The test project is currently a starting point. Add meaningful tests
> as domain behavior and use cases are implemented.

## Current implementation and next steps

This repository is being developed incrementally. The following
checklist is a suggested working plan, not a claim that every item is
already implemented.

-   [x] Create the solution and separate API, Application, Domain,
    Infrastructure, and test projects.
-   [x] Add initial `Product`, `ShoppingCart`, and `ShoppingCartItem`
    domain classes.
-   [ ] Enforce domain invariants (for example, valid prices and
    positive quantities).
-   [ ] Complete repository abstractions for products and shopping
    carts.
-   [ ] Add the `AddItemToCart` input model and use-case implementation.
-   [ ] Add unit tests for cart behavior and use cases.
-   [ ] Configure persistence and implement repositories in
    Infrastructure.
-   [ ] Register dependencies in the API composition root.
-   [ ] Add product and shopping-cart API endpoints.
-   [ ] Add integration tests and documentation for the completed API.

## Development notes

-   Keep domain rules in the domain model when they protect an entity or
    aggregate invariant.
-   Keep application use cases responsible for coordinating workflows
    such as loading a product, loading a cart, invoking domain behavior,
    and saving changes.
-   Keep database-specific code in Infrastructure.
-   Avoid exposing mutable collections or public setters that allow
    callers to bypass domain behavior.
-   Prefer focused abstractions over adding interfaces or shared
    projects without a concrete need.

## Learning reference

This project accompanies the study of *Clean Architecture with .NET*.
The implementation may evolve as the book introduces additional concepts
and steps.
