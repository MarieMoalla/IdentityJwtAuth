# IdentityJwtAuth – Secure Authentication & Authorization in .NET

This project demonstrates how to implement **secure authentication and authorization in a .NET application** using **ASP.NET Core Identity** combined with **JWT (JSON Web Tokens)**.

It is designed as a practical, real-world example to help developers understand how to properly configure Identity, issue tokens, and protect APIs.

---

## Overview

Authentication and authorization are critical parts of any modern application. This project shows how to:

* Configure **ASP.NET Core Identity**
* Implement **JWT-based authentication**
* Secure API endpoints using **[Authorize]**
* Manage users, roles, and claims
* Generate and validate tokens

The goal is to provide a clean and simple foundation that can be reused in real projects.

---

## Technologies Used

* .NET (ASP.NET Core)
* ASP.NET Core Identity
* JWT Authentication
* Entity Framework Core

---

## Key Features

This project includes:

* User registration and login
* Password hashing and validation
* JWT token generation
* Token validation using middleware
* Role-based and claims-based authorization
* Protected endpoints

---

## How It Works

1. A user registers or logs in using Identity
2. The application validates credentials
3. A JWT token is generated and returned
4. The client sends the token with each request
5. The API validates the token and authorizes access

---

## Getting Started

1. Clone the repository:

```bash
git clone https://github.com/MarieMoalla/IdentityJwtAuth.git
```

2. Navigate to the project folder and run:

```bash
dotnet restore
dotnet run
```

3. Use Postman or any API tool to test authentication endpoints.

---

## Why This Project

This project was created to:

* Simplify understanding of Identity + JWT integration
* Provide a clear example without unnecessary complexity
* Help developers implement secure authentication faster

---

## Learning Outcome

By exploring this project, you will understand:

* The difference between authentication and authorization
* How JWT works in .NET
* How to secure APIs properly
* Best practices for handling user identity

---

## Contributions

Feel free to fork the repository, open issues, or submit pull requests if you have improvements or suggestions.

---

## Contact

If you have questions or feedback, feel free to reach out or open an issue in the repository.
