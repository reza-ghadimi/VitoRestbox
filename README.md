
---

# 📘 VitoRestbox

**VitoRestbox** is a clean, expressive HTTP request builder for .NET, designed to simplify REST API calls and enrich your application's communication with external services. Inspired by the name Vito—derived from the Latin word *vita*, meaning “life”—this library brings clarity, vitality, and composability to your HTTP interactions.

---

## ✨ Features

✅ Fluent, sentence-like API for building HTTP requests  
✅ Supports all HTTP verbs: `GET`, `POST`, `PUT`, `PATCH`, `DELETE`  
✅ Built-in JSON serialization with customizable options  
✅ Header and authentication injection  
✅ Flexible `.WithHeaders(...)` builder pattern  
✅ Lifecycle hooks:
- `BeforeSend` for request inspection
- `AfterSend` for response handling
- `OnFailure` for error tracking
- `OnException` for graceful fallback  
✅ Timeout configuration with `.WithTimeout(...)`  
✅ Exception control with `.SuppressExceptions(...)`  
✅ Sync and async execution support  
✅ Works seamlessly with `HttpClient` and DI containers

---

## 🚀 Quick Start

```csharp
var result = await VitoRestboxRequest
    .New(httpClient)
    .To("https://api.example.com/users")
    .WithBearerToken("your-token")
    .WithHeader("X-Custom", "value")
    .Post(new { name = "Reza" })
    .WithTimeout(10)
    .SuppressExceptions()
    .BeforeSend(req => Console.WriteLine($"Sending: {req.RequestUri}"))
    .AfterSend(res => Console.WriteLine($"Status: {res.StatusCode}"))
    .OnFailure(res => Console.WriteLine($"Failed: {res.StatusCode}"))
    .OnException(ex => Console.WriteLine($"Error: {ex.Message}"))
    .SendAsync<UserResponse>();
```

---

## 🧠 Fluent Header Builder

You can inject multiple headers using chained or multiple lambdas:

```csharp
.WithHeaders
(
    h => h.Add("Authorization", "Bearer xyz"),
    h => h.Add("X-Request-ID", Guid.NewGuid().ToString())
)
```

Or use a single chained builder:

```csharp
.WithHeaders(h => h.Add("Authorization", "Bearer xyz").Add("X-Request-ID", Guid.NewGuid().ToString()))
```

---

## ⏱ Timeout & Exception Control

### Set a timeout for the request:

```csharp
.WithTimeout(15) // Timeout after 15 seconds
```

### Suppress exceptions and handle failures manually:

```csharp
.SuppressExceptions() // Prevents exceptions from being thrown
```

---

## 📦 Installation

```bash
dotnet add package VitoRestbox
```

Or via NuGet Package Manager:

```powershell
Install-Package VitoRestbox
```

---

## 🧪 Testing

VitoRestbox is fully testable with `xUnit`, `FluentAssertions`, and custom `HttpMessageHandler` mocks. See `VitoRestboxRequestTests.cs` for examples.

---

## 📖 Philosophy

In Latin, *vita* means "life"—and VitoRestbox aims to bring life to your API calls by making HTTP communication readable, composable, and expressive. Whether you're building microservices, SDKs, or internal tools, this library helps you express intent and outcome with precision.

---

## 👤 Author

**Reza Ghadimi**  
🔗 [LinkedIn](https://www.linkedin.com/in/rezaghadimi)  
🐙 [GitHub Profile](https://github.com/reza-ghadimi)  
📦 [VitoRestbox Repository](https://github.com/reza-ghadimi/VitoRestbox)

---

## 📄 License

MIT License

---
