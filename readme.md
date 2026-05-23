# 🏋️ Gym Management System

A desktop application built with **WPF (.NET)** and **MySQL** for managing gym members, trainers, payments, and subscriptions.

---

## 📸 Screenshots

| Home                           | Member Management                  |
| ------------------------------ | ---------------------------------- |
| ![Home](screenshots/Home.jpeg) | ![Member](screenshots/Member.jpeg) |

| Trainer Management                   | new payment                             |
| ------------------------------------ | --------------------------------------- |
| ![Trainer](screenshots/Trainer.jpeg) | ![Payment](screenshots/NewPayment.jpeg) |

---

## 🚀 Features

- **Home** — Welcome screen with gym branding
- **Member Management** — Add, update, and delete gym members (ID, Name, Age, Phone)
- **Trainer Management** — Add, update, and delete trainers (ID, Name, Age)
- **New Payment** — Record new member payments with subscription plan selection
- **Payment History** — View and search all payment records with dates and subscription types
- **Member Status Board** — Live view of active/expired memberships with days remaining

---

## 🛠️ Tech Stack

| Technology         | Usage                                                |
| ------------------ | ---------------------------------------------------- |
| **C# / WPF**       | Frontend UI (Windows Presentation Foundation)        |
| **MySQL**          | Database for storing members, trainers, and payments |
| **Visual Studio**  | IDE                                                  |
| **.NET Framework** | Runtime environment                                  |

---

## 🗃️ Database Schema

### `Members`

| Column | Type                     |
| ------ | ------------------------ |
| Id     | INT (PK, Auto Increment) |
| Name   | VARCHAR                  |
| Age    | INT                      |
| Phone  | VARCHAR                  |

### `Trainers`

| Column | Type                     |
| ------ | ------------------------ |
| Id     | INT (PK, Auto Increment) |
| Name   | VARCHAR                  |
| Age    | INT                      |

### `Payments`

| Column           | Type                     |
| ---------------- | ------------------------ |
| Id               | INT (PK, Auto Increment) |
| Username         | VARCHAR                  |
| PaymentDate      | DATETIME                 |
| SubscriptionPlan | VARCHAR                  |

---

## ⚙️ Setup & Installation

### Prerequisites

- [Visual Studio 2019/2022](https://visualstudio.microsoft.com/)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/)
- .NET Framework (6.0 or above recommended)

### Steps

1. **Clone the repository**

   ```bash
   git clone https://github.com/BILALSAEED525/Gym-Management-System.git
   cd Gym-Management-System
   ```

2. **Set up the MySQL database**
   - Open MySQL Workbench or your preferred MySQL client
   - Create a new database:
     ```sql
     CREATE DATABASE GymDB;
     ```
   - Import the schema and run the table creation queries from the **Database Schema** section above

3. **Configure the connection string**
   - Open the project in Visual Studio
   - Find the database connection string in the project (usually in a config file or `DatabaseHelper.cs`)
   - Update it with your MySQL credentials:
     ```
     Server=localhost;Database=GymDB;Uid=root;Pwd=yourpassword;
     ```

4. **Build and Run**
   - Open `Gym-Management-System.sln` in Visual Studio
   - Build the solution (`Ctrl + Shift + B`)
   - Run the application (`F5`)

---

## 📋 Usage

| Section             | How to Use                                                                                                      |
| ------------------- | --------------------------------------------------------------------------------------------------------------- |
| **Member**          | Fill in Member ID, Name, Age, Phone → Click **Add**. Select a row to populate fields → **Update** or **Delete** |
| **Trainer**         | Fill in Trainer ID, Name, Age → Click **Add**. Select a row → **Update** or **Delete**                          |
| **New Payment**     | Enter username, select subscription plan (1 Month / 3 Months / 6 Months) → Click **Receive Payment**            |
| **Payment History** | View all payments. Use the **Search** bar to filter by username                                                 |

---

## 👤 Author

**Bilal Saeed**

- GitHub: [@BILALSAEED525](https://github.com/BILALSAEED525)

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).
