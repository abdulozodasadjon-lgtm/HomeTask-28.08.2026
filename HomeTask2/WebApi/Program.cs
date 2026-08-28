using Infrastructure;

Zoo zoo = new Zoo(){};
Sparrow sparrow = new Sparrow("Bird", 12){};
Duck duck = new Duck("duck", 14);
Dog dog = new Dog("dog", 27);
Fish fish = new Fish("fish", 1);
zoo.AddAnimal(sparrow);
zoo.AddAnimal(duck);
zoo.AddAnimal(dog);
zoo.AddAnimal(fish);

zoo.PrintCapabilityReport(1);