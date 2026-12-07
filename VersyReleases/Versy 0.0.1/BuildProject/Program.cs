using System;
using System.Text;
using System.Collections.Generic;
Console.OutputEncoding = Encoding.UTF8;
const double pi = (double) 3.14159;
 int radius = (int) 15;
 double area = (double) radius ^ 2 * pi;
 double circumference = (double) 2 * radius * pi;
 bool isGreaterThan30 = (bool) circumference > 30;
 string result;
if (isGreaterThan30)
{
    result = "The circumference is greater than 30.";
}
else
if (circumference >= 15)
{
    result = "The circumference is greater or equal to 15.";
}
else
{
    result = "The circumference isn't bigger than 15.";
}
string tolower(string @string) { return @string.ToLower(); }
string toupper(string @string) { return @string.ToUpper(); }
