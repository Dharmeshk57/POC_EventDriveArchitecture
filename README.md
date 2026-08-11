# 🛒 E-Commerce Event-Driven Architecture POC (.NET)

## 📌 Overview

This project demonstrates a **complete Event-Driven Architecture (EDA)** using .NET, where services communicate asynchronously via a message broker.

It simulates an **E-commerce flow**:

* Order is placed via API
* Inventory is checked
* Events are triggered based on stock
* Email notifications are sent accordingly

---

## 🧠 Architecture

```text
OrderService → (OrderPlaced Event) → RabbitMQ → InventoryService
                                                    ↓
                              ┌───────────────┬───────────────┐
                              ↓                               ↓
                    InventoryUpdated                 OutOfStock
                              ↓                               ↓
                        EmailService                  EmailService
```

---

## 🧱 Services

| Service          | Responsibility                                        |
| ---------------- | ----------------------------------------------------- |
| OrderService     | Publishes OrderPlaced event                           |
| InventoryService | Checks stock, publishes InventoryUpdated / OutOfStock |
| EmailService     | Sends notifications based on events                   |
| PaymentService   | Processes payment (independent consumer)              |

---

## 🛠 Tech Stack

* .NET 8
* MassTransit (v8.2.3)
* RabbitMQ (Docker)
* Worker Services + Web API

---

## 📂 Project Structure

```text
ECommerceEDA/
 ├── src/
 │   ├── Services/
 │   │   ├── OrderService
 │   │   ├── EmailService
 │   │   ├── PaymentService
 │   │   └── InventoryService
 │   │
 │   └── BuildingBlocks/
 │       └── Contracts
 │           └── Events
 │
 ├── docker/
 │   └── docker-compose.yml
```

---

## ⚙️ Setup & Run

### 🔹 1. Start RabbitMQ

```bash
cd docker
docker compose up -d
```

Access UI:

```
http://localhost:15672
guest / guest
```

---

### 🔹 2. Build Solution

```bash
dotnet clean
dotnet build
```

---

### 🔹 3. Run Services (in separate terminals)

#### ▶ Email Service

```bash
cd src/Services/EmailService
dotnet run
```

#### ▶ Payment Service

```bash
cd src/Services/PaymentService
dotnet run
```

#### ▶ Inventory Service

```bash
cd src/Services/InventoryService
dotnet run
```

#### ▶ Order Service

```bash
cd src/Services/OrderService
dotnet run
```

---

### 🔹 4. Trigger API

Use Postman:

```
POST http://localhost:<port>/api/order
```

#### Request Body (JSON)

```json
{
  "productName": "Laptop",
  "amount": 50000
}
```

---

## 🔄 Event Flow

### ✅ Case 1: Stock Available

* OrderPlaced → InventoryService
* InventoryUpdated event published
* EmailService sends confirmation

### ❌ Case 2: Out of Stock

* OrderPlaced → InventoryService
* OutOfStock event published
* EmailService sends notification

---

## 🧪 Sample Output

### Inventory Service

```
[Inventory] Stock reduced for Laptop
```

OR

```
[Inventory] Out of stock for Laptop
```

---

### Email Service

```
[Email] Stock confirmed for Order <GUID>
```

OR

```
[Email] Out of stock notification for Laptop
```

---

### Payment Service

```
[Payment] Order <GUID>
```

---

## 🔁 Retry & Dead-Letter Queue

Each consuming service (InventoryService, PaymentService, EmailService) configures MassTransit's retry middleware on its RabbitMQ bus:

```csharp
cfg.UseMessageRetry(r => r.Intervals(
    TimeSpan.FromSeconds(2),
    TimeSpan.FromSeconds(5),
    TimeSpan.FromSeconds(10)));
```

If a consumer throws, the message is redelivered up to 3 times with growing delays. If it still fails after the last retry, MassTransit's RabbitMQ transport automatically moves the message to a matching **`<queue>_error`** queue (e.g. `inventory-queue_error`) — this queue *is* the dead-letter queue, no extra broker config required.

InventoryService also has an `OrderPlacedFaultConsumer` subscribed to `Fault<OrderPlaced>`, which MassTransit publishes whenever an order exhausts all retries. It logs the order id, product, and failure reason as an `Error`, so you can see DLQ events in the console instead of only in the RabbitMQ UI.

### Trying it out

1. Start all services and RabbitMQ as usual.
2. POST an order with `productName` set to `FailTest` (case-insensitive) — `OrderPlacedInventoryConsumer` always throws for this value:
   ```json
   { "productName": "FailTest", "amount": 100 }
   ```
3. Watch the InventoryService console: you'll see the message processed 4 times total (1 initial attempt + 3 retries) with increasing delays, then an error log from `OrderPlacedFaultConsumer`.
4. Open the RabbitMQ UI (`http://localhost:15672`) and check the `inventory-queue_error` queue — the faulted message is sitting there for inspection/replay.

---

## 🔥 Key Concepts Demonstrated

* Event-Driven Architecture (EDA)
* Publish/Subscribe pattern
* Loose coupling between services
* Event chaining (Order → Inventory → Email)
* Multiple consumers for a single event
* Business decision via events
* Retry policies and dead-letter queues for fault tolerance

---

## 🚀 Future Enhancements

* Add database (SQL / Redis) for inventory
* Implement Saga pattern for distributed transactions
* Add delayed redelivery (second-level retry) via the RabbitMQ delayed-exchange plugin
* Add structured logging with Serilog sinks
* Deploy using Docker Compose

---

## 🎯 Conclusion

This POC demonstrates how to build **scalable, loosely coupled, and event-driven systems** using .NET and RabbitMQ.

---

## 👨‍💻 Author

Your Name
