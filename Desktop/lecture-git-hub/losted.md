
# 📝 C# Exam Sheet (English)

## Part A – Theory (Short Answers)

1.

a) Define **encapsulation** in your own words and give a C# example.
b) **Inharitance** and **abstraction**?
c) Explain the term **polymorphism** and describe how it is achieved in C#.

2.

a) What is the purpose of a `try-catch` block?
b) Can you have multiple `catch` blocks in C#? Give an example.
c) What is the role of the `finally` block?

3.

a) What is an `enum` in C# and why do we use it?
b) Can an `enum` store string values directly? Why or why not?
c) Write an enum for the days of the week.

---

## Part B – Coding (Practical Tasks)

4.

Write a C# class `Car` with the following:

* Properties: `Brand`, `Model`, `Year`
* A method `Drive()` that prints `"<Brand> <Model> is driving."`
  Create two `Car` objects in `Main()` and call `Drive()` for each.

5.

Create a base class `Shape` with a virtual method `Area()`.
Derive two classes: `Circle` and `Rectangle`.

* `Circle` should have a `Radius` property and override `Area()`.
* `Rectangle` should have `Width` and `Height` and override `Area()`.
  In `Main()`, create a list of `Shape` objects and display their areas using polymorphism.

6.

Write a program that asks the user to input a number.
Use a `try-catch` block to handle the case where the user enters a non-numeric value.
If the input is invalid, print `"Invalid input, please enter a number!"`.

7.

Define an enum `OrderStatus` with values: `Pending`, `Processing`, `Shipped`, `Delivered`.
Write a method that takes an `OrderStatus` value and prints a message based on the status using `switch-case`.

---

## Part C – Problem-Solving

8.

Create an `enum` for `AccountType` (`Savings`, `Checking`).
Write a class `BankAccount` with properties: `AccountNumber`, `Balance`, and `Type` (enum).
Add a method `Withdraw(decimal amount)` that:

* Uses `try-catch` to prevent withdrawal if `amount > Balance`.
* Prints `"Withdrawal successful"` or `"Insufficient funds"`.
  Demonstrate the program in `Main()` with two accounts of different types.

---

# 📝 Экзаменационный лист по C# (Русский)

## Часть A – Теория (Краткие ответы)

1.

a) Дайте определение **инкапсуляции** своими словами и приведите пример на C#.
b) **Наследование** и **абстракция**?
c) Объясните термин **полиморфизм** и как он достигается в C#.

2.

a) Для чего используется блок `try-catch`?
b) Можно ли иметь несколько блоков `catch` в C#? Приведите пример.
c) Какова роль блока `finally`?

3.

a) Что такое `enum` в C# и зачем он нужен?
b) Может ли `enum` хранить строковые значения напрямую? Почему да или нет?
c) Напишите перечисление для дней недели.

---

## Часть B – Программирование (Практика)

4.

Напишите класс `Car` со следующими свойствами:

* `Brand`, `Model`, `Year`
* Метод `Drive()`, который выводит `"<Brand> <Model> is driving."`
  Создайте два объекта `Car` в `Main()` и вызовите метод `Drive()` для каждого.

5.

Создайте базовый класс `Shape` с виртуальным методом `Area()`.
Наследуйте два класса: `Circle` и `Rectangle`.

* `Circle` должен иметь свойство `Radius` и переопределять метод `Area()`.
* `Rectangle` должен иметь свойства `Width` и `Height` и переопределять метод `Area()`.
  В `Main()` создайте список объектов `Shape` и выведите их площади, используя полиморфизм.

6.

Напишите программу, которая просит пользователя ввести число.
Используйте `try-catch` для обработки случая, когда введено не число.
Если ввод некорректен, выведите `"Invalid input, please enter a number!"`.

7.

Определите перечисление `OrderStatus` со значениями: `Pending`, `Processing`, `Shipped`, `Delivered`.
Напишите метод, который принимает значение `OrderStatus` и выводит сообщение в зависимости от статуса, используя `switch-case`.

---

## Часть C – Задача на применение

8.

Создайте перечисление `AccountType` (`Savings`, `Checking`).
Напишите класс `BankAccount` со свойствами: `AccountNumber`, `Balance` и `Type` (enum).
Добавьте метод `Withdraw(decimal amount)`, который:

* Использует `try-catch` для предотвращения снятия, если `amount > Balance`.
* Выводит `"Withdrawal successful"` или `"Insufficient funds"`.
  Продемонстрируйте работу программы в `Main()` с двумя счетами разных типов.

