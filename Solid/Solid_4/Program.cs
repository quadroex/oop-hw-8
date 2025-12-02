using System;

/*Даний інтерфейс поганий тим, що він включає занадто багато методів.
 А що, якщо наш клас товарів не може мати знижок або промокодом, або для нього немає сенсу встановлювати матеріал з 
 якого зроблений (наприклад, для книг). Таким чином, щоб не реалізовувати в кожному класі невикористовувані в ньому методи, краще 
розбити інтерфейс на кілька дрібних і кожним конкретним класом реалізовувати потрібні інтерфейси.
Перепишіть, розбивши інтерфейс на декілька інтерфейсів, керуючись принципом розділення інтерфейсу. 
Опишіть класи книжки (розмір та колір не потрібні, але потрібна ціна та знижки) та верхній одяг (колір, розмір, ціна знижка),
які реалізують притаманні їм інтерфейси.*/

//Порушено Interface Segregation Principle, інтерфейс потрібно розділювати,
//щоб не змушувати об'єкти реалізовувати методи, які вони не мають використовувати.

interface IPriceable
{
    void SetPrice(double price);
}

interface IDiscountable
{
    void ApplyDiscount(String discount);
    void ApplyPromocode(String promocode);
}

interface IShapeable
{
    void SetColor(byte color);
    void SetSize(byte size);
}

class Book : IPriceable, IDiscountable
{
    public void SetPrice(double price) {/*...*/}
    public void ApplyDiscount(String discount) {/*...*/}
    public void ApplyPromocode(String promocode) {/*...*/}
}

class Outerwear : IPriceable, IDiscountable, IShapeable
{
    public void SetPrice(double price) {/*...*/}
    public void ApplyDiscount(String discount) {/*...*/}
    public void ApplyPromocode(String promocode) {/*...*/}
    public void SetColor(byte color) {/*...*/}
    public void SetSize(byte size) {/*...*/}
}

class Program
{
    static void Main(string[] args)
    {
        Console.ReadKey();
    }
}