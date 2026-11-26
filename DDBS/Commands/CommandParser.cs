using System;
namespace DDBS.Parser;
using DDBS.Handler;

public class CommandParser
{
    public string[]? Parse(string intput)
    {
        if (string.IsNullOrWhiteSpace(intput))
        {
            return null;
        }

        return intput.Split(" ");
    }
}