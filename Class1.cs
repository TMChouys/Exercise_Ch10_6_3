using System;

class Person
{   // Person類別宣告
    public string Name;    // 姓名
    public string Address; // 地址
    // 成員方法
    public virtual string GetName() { return ""; }
    public virtual string GetAddress() { return ""; }
    public virtual void SetName(string n) { }
    public virtual void SetAddress(string a) { }
}
class User : Person
{  // User類別宣告
    public sealed override string GetName()
    { return Name; }
    public sealed override string GetAddress()
    { return Address; }
    public sealed override void SetName(string n)
    { Name = n; }
    public sealed override void SetAddress(string a)
    { Address = a; }
}
sealed class Customer : User  // Customer類別宣告
{
    public string ShippingAddress;  // 送貨地址
    // 建構子
    public Customer(string n, string a, string shipping)
    {
        SetName(n);
        SetAddress(a);
        ShippingAddress = shipping;
    }
    // 成員方法
    public string GetCustomerInfo()
    {
        return "姓名: " + GetName() +
               "\n地址: " + GetAddress() +
               "\n送貨地址: " + ShippingAddress;
    }
}

