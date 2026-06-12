// using CSharpDesignPatterns.OopPrinciples.Encapsulation;


// BankAccount bankAccount = new BankAccount(100);

// Console.WriteLine($"Initial Balance: {bankAccount.GetBalance()}");

// bankAccount.Deposit(50);

// Console.WriteLine($"Balance after deposit: {bankAccount.GetBalance()}");

// bankAccount.Withdraw(100);

// Console.WriteLine($"Balance after withdrawal: {bankAccount.GetBalance()}");

// using CSharpDesignPatterns.OopPrinciples.Abstraction;

// EmailService emailService = new EmailService();

// emailService.SendEmail(); 

// using CSharpDesignPatterns.OopPrinciples.Inheritance;

// var car = new Car();

// car.Brand = "Ford";
// car.Start();
// car.Stop();

// car.NumberOfDoors = 5;
// car.NumberOfWheels = 4;

// using CSharpDesignPatterns.OopPrinciples.Polymorphism;

// List<Vehicle> vehicles = new List<Vehicle>();
// vehicles.Add(new Car { Brand = "Toyota", Model = "Camry", Year = 2020, NumberOfDoors = 4 });
// vehicles.Add(new Motorcycle { Brand = "Harley-Davidson", Model = "Street 750", Year = 2019 });

// foreach (var vehicle in vehicles)
// {
//     vehicle.Start();
//     vehicle.Stop(); 
// }


// using CSharpDesignPatterns.OopPrinciples.Coupling;


// var order = new Order(new EmailSender());

// order.PlaceOrder();

// var order02 = new Order(new SmsSender());

// order02.PlaceOrder();

// using CSharpDesignPatterns.OopPrinciples.Composition;

// var car = new Car();

// car.StartCar();

// using CSharpDesignPatterns.src.SOLID.L;

// var rect = new Rectangle();

// rect.Height = 10;
// rect.Width = 5;

// Console.WriteLine("Expected area should be 50");
// Console.WriteLine($"Area of rectangle: {rect.Area}");

// using CSharpDesignPatterns.src.SOLID.L;

// Shape rectangle = new Rectangle { Width = 5, Height = 4 };
// Console.WriteLine($"Area of rectangle: {rectangle.Area}");

// Shape square = new Square { SideLength = 5 };
// Console.WriteLine($"Area of square: {square.Area}");

// using CSharpDesignPatterns.src.SOLID.I;

// var circle = new Circle();
// circle.Radius = 10;
// Console.WriteLine($"Circle area: {circle.Area()}");

using CSharpDesignPatterns.src.SOLID.D;

var car = new Car(new Engine());
