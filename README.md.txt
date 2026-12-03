Облік особистих витрат: операції, категорії, рахунки; підсумки за категоріями й місяцями

У проекті будуть у витратах будуть наступні властивості:
Назва
Коментар
Сума
Дата і час
Тип оплати (готівка, банк, кредит ...)
Категорія (продукти, розваги …)
Тип транзакції (витрати, надходження)

```mermaid
classDiagram
    class Expense {
        +int Id
        +string Title
        +int CategoryId
    }
    class TransactionCategory {
        +int Id
        +string Name
    }
   TransactionCategory "1" --> "*" Expense
```
```mermaid
classDiagram
    class Expense {
        +int Id
        +string Title
        +int PaymentId
    }
    class PaymentType {
        +int Id
        +string Name
    }
   PaymentType "1" --> "*" Expense
```
![Перелік записів](docs/expenses.png)
![Перелік категорій](docs/categories.png)
![Перелік типів оплати](docs/payments.png)