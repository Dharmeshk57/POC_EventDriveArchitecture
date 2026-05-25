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

## 🔥 Key Concepts Demonstrated

* Event-Driven Architecture (EDA)
* Publish/Subscribe pattern
* Loose coupling between services
* Event chaining (Order → Inventory → Email)
* Multiple consumers for a single event
* Business decision via events

---

## 🚀 Future Enhancements

* Add database (SQL / Redis) for inventory
* Implement Saga pattern for distributed transactions
* Add retry & dead-letter queues
* Add logging (Serilog)
* Deploy using Docker Compose

---

## 🎯 Conclusion

This POC demonstrates how to build **scalable, loosely coupled, and event-driven systems** using .NET and RabbitMQ.

---

## 👨‍💻 Author

Your Name
