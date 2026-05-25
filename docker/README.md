# ECommerce EDA POC (.NET)

## Run

docker-compose up -d

Run:
- OrderService
- EmailService
- PaymentService

POST:
http://localhost:<port>/api/order

## Flow
Order → RabbitMQ → Email + Payment