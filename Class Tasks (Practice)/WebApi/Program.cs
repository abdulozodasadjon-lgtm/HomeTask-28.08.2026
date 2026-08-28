using Domain;
using Infrastructure;
//                      Home Task 1 \\




// Rectangle rectangle = new Rectangle("description", 123, 123);
// Circle circle = new Circle("desc", 10);
// rectangle.CalculateArea();
// System.Console.WriteLine(rectangle.PrintDescription());
// circle.CalculateArea();
// System.Console.WriteLine(circle.PrintDescription());



//                      Home Task 2 \\


// Car car = new Car("black", 12345, "BMW"){};
// Bus bus = new Bus("Yellow", 11234567, "Mersedes"){};
// car.MoveLeft();
// car.MoveRight();
// bus.MoveLeft();
// bus.MoveRight();



//                      Home Task 3 \\



// BankAccount account = new BankAccount(939394955, 200, "Saad");

// account.ToUp(100);
// account.Withdraw(200);
// System.Console.WriteLine(account.PrintStatement());


//                      Home Task 4 \\



Library library = new Library("LIBRARY"){};

Book book1 = new Book("Titltltltlt", "me.me", 2020){};
Book book2 = new Book("Titanic", "J.Jons", 2013){};


library.AddBook(book1);
library.AddBook(book2);
library.RemoveBook(book1);
library.SearchBook("Titanic");
library.GetAllBooks(1);