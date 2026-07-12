using System;

public class MyClass
{
    
    private string _storedString;

   
    public MyClass()
    {
        _storedString = "Hello"; 
    }

    
    public void Space()
    {
        if (string.IsNullOrEmpty(_storedString)) return;
        Console.WriteLine(string.Join("_", _storedString.ToCharArray()));
    }


    public void Reverse()
    {
        if (string.IsNullOrEmpty(_storedString)) return;
        char[] charArray = _storedString.ToCharArray();
        Array.Reverse(charArray);
        Console.WriteLine(new string(charArray));
    }
}

class Program
{
    static void Main()
    {
        
        MyClass obj = new MyClass();

        
        obj.Space();  
        obj.Reverse(); 
    }
}