using System.Reflection;

namespace _50_program;

public class car
{
    string make;
    string model;
    string year;
    public car(string a, string b , string c)
    {
        make = a;
        model = b;
        year = c;
    }
    public string printdetails()
    {
        string all = make + model + year ;
        return all;
    }

}
