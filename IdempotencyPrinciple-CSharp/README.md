# Idempotency Principle in C# - Complete Code Examples

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)
![C#](https://img.shields.io/badge/C%23-12.0-green.svg)

This repository contains comprehensive code examples demonstrating the **Idempotency Principle** in C#, created for the C# Corner article series.

## 🎯 What is Idempotency?

**Idempotency** ensures that performing the same operation multiple times produces the same result as performing it once. This is crucial for:

- 💳 Payment processing systems
- 🛒 E-commerce order management
- 📨 Message queue consumers
- 🌐 Distributed microservices
- 🔄 API retry mechanisms

## 📁 Repository Structure

```
IdempotencyPrinciple-CSharp/
├── BadExamples/                    # Anti-patterns (what NOT to do)
│   ├── NonIdempotentPayment/       # Duplicate charges
│   ├── NonIdempotentOrder/         # Duplicate orders
│   └── NonIdempotentMessageConsumer/ # Duplicate processing
│
├── GoodExamples/                   # Correct implementations
│   ├── IdempotentPaymentWithKeys/  # Using idempotency keys
│   ├── IdempotentOrderWithConstraints/ # Database constraints
│   └── IdempotentMessageConsumer/  # Message deduplication
│
├── IdempotencyFramework/           # Reusable components
│   ├── Core/                       # Core idempotency logic
│   ├── Storage/                    # Storage implementations
│   └── AspNetCore/                 # ASP.NET Core integration
│
└── Tests/                          # Unit and integration tests
    └── IdempotencyTests/
```

## 🚀 Quick Start

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Visual Studio 2022, VS Code, or Rider
- (Optional) Docker for Redis storage

### Running Examples

1. Clone the repository:
```bash
git clone https://github.com/yourusername/IdempotencyPrinciple-CSharp.git
cd IdempotencyPrinciple-CSharp
```

2. Navigate to any example:
```bash
cd GoodExamples/IdempotentPaymentWithKeys
```

3. Run the example:
```bash
dotnet restore
dotnet build
dotnet run
```

## 💡 Key Concepts Demonstrated

### 1. Idempotency Keys
Generate unique identifiers for each request to track and deduplicate operations.

### 2. Response Caching
Store the result of operations and return cached responses for duplicate requests.

### 3. Database Constraints
Use unique indexes and constraints to prevent duplicates at the data layer.

### 4. Message Tracking (PROCESSED_MESSAGES Pattern)
Track processed message IDs in distributed systems.

### 5. Transactional Safety
Ensure atomic operations with proper transaction management.

## 📚 Learning Path

**Start here if you're new to idempotency:**

1. Read `BadExamples/NonIdempotentPayment` - See what can go wrong
2. Compare with `GoodExamples/IdempotentPaymentWithKeys` - Learn the solution
3. Study `IdempotencyFramework/Core` - Understand reusable patterns
4. Build your own implementation using the framework

## 🎓 Article Series

This repository accompanies the C# Corner article:
**"Idempotency in C#: Write APIs That Never Break, No Matter How Many Times They're Called"**

Related articles:
- [KISS Principle](https://www.c-sharpcorner.com/article/keep-it-simple-stupid-kiss-write-less-achieve-more-in-c-sharp/)
- [DRY Principle](https://www.c-sharpcorner.com/article/dont-repeat-yourself-dry-write-code-once-use-it-everywhere/)
- [SOLID Principles](https://www.c-sharpcorner.com/article/solid-principles-in-c-sharp-building-software-that-lasts/)
- [YAGNI Principle](https://www.c-sharpcorner.com/article/the-yagni-principle-you-arent-gonna-need-it/)

## 🔧 Framework Usage

The `IdempotencyFramework` provides production-ready components:

```csharp
// Configure idempotency in ASP.NET Core
builder.Services.AddIdempotency(options =>
{
    options.Storage = StorageType.Redis;
    options.ExpirationHours = 24;
    options.KeyHeaderName = "X-Idempotency-Key";
});

// Use in controllers
[HttpPost("payments")]
[Idempotent(ExpireHours = 24)]
public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequest request)
{
    // Your payment logic here
    return Ok(result);
}
```

## ✅ Testing

Run all tests:
```bash
dotnet test
```

Run specific test category:
```bash
dotnet test --filter Category=Idempotency
```

## 🐛 Common Pitfalls (Covered in Examples)

- ❌ Not generating idempotency keys
- ❌ Storing keys forever (memory leaks)
- ❌ Not handling concurrent requests
- ❌ Missing expiration policies
- ❌ Ignoring database constraints

## 📖 Real-World Use Cases

- **Stripe**: Payment processing with idempotency keys
- **AWS**: API operations with ClientRequestToken
- **Azure**: ARM template deployments
- **Banking**: Prevent duplicate transactions
- **E-commerce**: Avoid duplicate orders

## 🤝 Contributing

Found an issue or want to add an example? Contributions are welcome!

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/NewExample`
3. Commit changes: `git commit -m 'Add new example'`
4. Push to branch: `git push origin feature/NewExample`
5. Submit a pull request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👤 Author

**Your Name**
- C# Corner Profile: [Link]
- LinkedIn: [Link]
- Twitter: [@handle]

## 🌟 Show Your Support

Give a ⭐️ if this project helped you understand idempotency better!

## 📞 Support

Have questions? Reach out:
- Open an issue on GitHub
- Comment on the C# Corner article
- Connect on LinkedIn

---

**Happy Coding! 🚀**

Remember: "The best code is idempotent code - it just works, no matter what!"
