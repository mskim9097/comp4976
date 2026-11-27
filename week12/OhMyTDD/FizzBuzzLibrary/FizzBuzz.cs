namespace FizzBuzzLibrary;

public class FizzBuzz
{
    /*
    public string GetResult(int nmbr)
    {
        if (nmbr > 1000)
        {
            throw new Exception("Number is greater than 1000");
        }

        if (nmbr < 0)
        {
            throw new Exception("Number is less than 0");
        }

        string result = "";
        if (nmbr % 3 == 0 && nmbr % 5 == 0)
        {
            result += "FizzBuzz";
        }
        else if (nmbr % 3 == 0)
        {
            result += "Fizz";
        }
        else if (nmbr % 5 == 0)
        {
            result += "Buzz";
        }
        else
        {
            result = nmbr.ToString();
        }

        return result;
    }
*/
    public string GetResult(object o)
    {
        if (o is int nmbr && nmbr > 1000)
        {
            throw new Exception("Number is greater than 1000");

        }
        if (o is int nmbr1 && nmbr1 < 0)
        {
            throw new Exception("Number is less than 0");
        }
        switch (o)
        {
            case string s when s.Contains("Fizz") || s.Contains("Buzz"):
                return s;
            case int n when n % 5 == 0 && n % 3 == 0:
                return "FizzBuzz";
            case int n when n % 5 == 0:
                return "Buzz";
            case int n when n % 3 == 0:
                return "Fizz";
            case int n:
                return n.ToString();
            default:
                throw new ArgumentException("Invalid input type");
        }
    }

}
