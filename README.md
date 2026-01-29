# 🌱 PlantsMoisture-API

A small API project built with **C# 12** and **ASP.NET Core** in **.NET 8**, following **Vertical Slice Architecture** for managing plants with real-time moisture monitoring and user authentication. This project was developed for a university class and significantly enhanced my backend and REST API development skills.

---

## 🚀 Technologies Used

- .NET 8
- C# 12
- ASP.NET Core
- MSSQL Server
- SignalR
- Entity Framework Core
- Swagger/OpenAPI
- JSON Web Tokens (JWT)

---

## ✨ Features

The main purpose of this API is to serve as a communication bridge between data sent from an **ESP32** (via HTTPClient) and a Web/Android application built with Kotlin or React. **SignalR** enables real-time moisture readings with no delays.

### Key Capabilities:

- **Authentication and Authorization**: Custom JWT system with Refresh Tokens supporting user registration, login, password reset, and logout. Protected endpoints require valid JWT tokens for access.

- **Plant Registration and Management**: Users can register a single plant (for simplicity), specifying its type, irrigation needs, and sun requirements. Updates to name, description, and other traits are fully supported.

- **Real-Time Readings with SignalR**: SignalR enables real-time communication between the ESP32 and clients. The Hub receives WiFi-transmitted data, processes it, and pushes it to connected clients instantly.

- **Reading History**: Users can view historical data including moisture levels, ambient temperature, watering count, and timestamps for each reading.

---

## 🔧 Areas for Improvement

- **Avoid Custom JWT System**: While useful for learning, production applications should use established authentication providers like **OpenID Connect** or **Auth0** for enhanced security.

- **Unit Tests**: Due to time constraints, unit tests weren't implemented. However, they're crucial for ensuring API reliability and should be added.

- **Better RESTful Routes**: Some routes don't fully follow RESTful conventions—this could be improved with more experience and refactoring.

- **Result Pattern**: Currently using custom exceptions for validation and business logic errors, which can be expensive. Implementing the **Result Pattern** would be more efficient.

---

## 🏃 How to Run the Project

### Prerequisites
- **.NET 8 SDK** installed on your machine
- A code editor: **Visual Studio**, **JetBrains Rider**, or **Visual Studio Code**

### Steps

1. **Open the Project**  
   Open the `.sln` file with your preferred IDE.

2. **Configure Database Connection**  
   Update the connection string in `appsettings.json` with your database credentials.

3. **Apply Migrations**  
   Run the following command to set up the database:
```bash
   dotnet ef database update
```

4. **Run the Project**  
   Execute the following command:
```bash
   dotnet run
```

5. **Done!** 🎉  
   Your API is now up and running!

---

## 📝 License

This project was created for educational purposes as part of a university class.

---

## 🤝 Contributing

Feel free to fork this repository and submit pull requests with improvements!

---

## 📧 Contact

If you have any questions or suggestions, feel free to reach out!

---

**Made with 💚 for learning and growth**
