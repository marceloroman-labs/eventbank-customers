# EventBank Customers

The onboarding microservice of [EventBank](https://github.com/marceloroman-labs/eventbank-platform). Someone who signed up in Keycloak applies to become a customer; an operator approves or rejects the application; the rest of the bank reacts to the decision.

## Domain

[`Customer`](src/EventBank.Customers.Domain/Customer.cs) is an event-sourced aggregate whose id is the Keycloak user id.

| Event | Raised when |
| --- | --- |
| `CustomerRegistered` | The application is sent: full name, CPF, birth date, phone, and the e-mail from the token |
| `CustomerApproved` | An operator approves it; carries what the other services need (name, e-mail, CPF) |
| `CustomerRejected` | An operator rejects it with a reason the customer reads |

Rules live in the domain: `Cpf` checks both check digits and rejects repeated digits, `FullName` needs a first and a last name, applicants must be 18, an application is reviewed once, and a rejection needs a reason.

## What happens on approval

`CustomerApproved` is published through the event-store subscription, and three services act on it independently:

| Service | Reaction |
| --- | --- |
| Accounts | Opens the BRL checking account, with a deterministic id so a redelivered message cannot open two |
| Transfers | Stores CPF and e-mail so PIX can check that CPF and e-mail keys belong to their holder |
| Notifications | E-mails the customer |

## API

| Method | Path | Who |
| --- | --- | --- |
| `GET` `POST` | `/customers/me` | the signed-in customer, about their own application |
| `GET` | `/customers?status=PendingReview` | operators |
| `GET` | `/customers/{id}` | operators |
| `POST` | `/customers/{id}/approve`, `/customers/{id}/reject` | operators |

## Running

Restore the EventBank packages from GitHub Packages or from the local feed (see [eventbank-accounts](https://github.com/marceloroman-labs/eventbank-accounts#running)).

```bash
docker compose up -d
dotnet run --project src/EventBank.Customers.Api   # http://localhost:5103
dotnet test
```

## License

[MIT](LICENSE)
