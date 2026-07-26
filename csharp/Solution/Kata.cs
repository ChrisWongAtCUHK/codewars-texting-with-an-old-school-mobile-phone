using System;
using System.Collections.Generic;
using System.Text;

public class Kata
{
  public static string SendMessage(string message)
  {
    StringBuilder sb = new();
    Dictionary<char, List<char>> dict = new();
    dict['1'] = ['.', ',', '?', '!'];
    dict['2'] = ['a', 'b', 'c'];
    dict['3'] = ['d', 'e', 'f'];
    dict['4'] = ['g', 'h', 'i'];
    dict['5'] = ['j', 'k', 'l'];
    dict['6'] = ['m', 'n', 'o'];
    dict['7'] = ['p', 'q', 'r', 's'];
    dict['8'] = ['t', 'u', 'v'];
    dict['9'] = ['w', 'x', 'y', 'z'];
    dict['*'] = ['\'', '-', '+', '='];
    dict['0'] = [' '];

    bool capital = false;

    for (int i = 0; i < message.Length; i++)
    {
      foreach (var c in dict.Keys)
      {
        if (message[i] == c)
        {
          sb.Append($"{c}-");
        }
        else if (dict[c].Contains(message[i]))
        {
          string x = "";
          if (capital && !dict['1'].Contains(message[i]) && !dict['*'].Contains(message[i]) && !dict['0'].Contains(message[i]))
          {
            capital = false;
            x += "#";
          }
          for (int j = 0; j < dict[c].IndexOf(message[i]) + 1; j++)
          {
            x += c;
          }
          sb.Append(x);
          if (i < message.Length - 1)
          {
            if (dict[c].Contains(message[i + 1]) || message[i + 1] == c)
            {
              sb.Append(" ");
            }
          }
        }
        else if (dict[c].Contains(char.ToLower(message[i])))
        {
          string x = "";
          if (!capital)
          {
            capital = true;
            x += "#";
          }
          for (int j = 0; j < dict[c].IndexOf(char.ToLower(message[i])) + 1; j++)
          {
            x += c;
          }
          sb.Append(x);
          if (i < message.Length - 1)
          {
            if ((dict[c].Contains(char.ToLower(message[i + 1])) && message[i + 1] != char.ToLower(message[i + 1])) || message[i + 1] == c)
            {
              sb.Append(" ");
            }
          }
        }
      }
      if (message[i] == '#')
      {
        sb.Append("#-");
      }
    }
    return sb.ToString();
  }
}