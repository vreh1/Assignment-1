using System;
using System.Collections.Generic;

public class PostFixExpression
{
    // L holds the tokens:
    //   - int for numbers
    //   - char for operators and parentheses
    private List<object> L;

    public PostFixExpression(string s)
    {
        L = new List<object>(); // Initialize our list 
        Analyzer(s);   // fill L with tokens (infix)
        // Convert();   // your existing convert code goes here
    }

    // Analyzer
    // Some Assignment Task Stuff (NEEDED DO NOT SLACK): 
    // 1.  Need to Group consecutive digits into an integer token (L in my case)
    // 2. Accepts operators: + - * / ^
    // 3. Accepts parentheses: ( )
    // 4. Ignores spaces 
    // 5. Anything else -> throws ArgumentException (My defence)
    //
    // Note:
    //    
    //   I need to make sure it is integers only (no unary minus here; all operators are binary)
    //   as well with no decimal points
    //   and DO NOT forget no scientific notation
    private void Analyzer(string s)
    {
        int i = 0;

        while (i < s.Length)
        {
            char c = s[i];

            // skip spaces
            if (char.IsWhiteSpace(c))
            {
                i++;
                continue; // Love this.
            }

            // this reads a whole number (one or more digits)
            if (char.IsDigit(c))
            {
                int start = i;

                // move i forward while we keep seeing digits
                while (i < s.Length && char.IsDigit(s[i]))
                {
                    i++;
                }

                // substring of digits [start, i)
                string numText = s.Substring(start, i - start);

                // try parse (should succeed since we only kept digits)
                int value;
                if (!int.TryParse(numText, out value))
                {
                    // For 'Defence' ; This will sure this ONLY happens with digits, nothing else. 
                    throw new ArgumentException("Invalid integer: " + numText);
                }

                L.Add(value);
                // continue (we already advanced i within the loop)
                continue;
            }

            // operators and parentheses
            if (IsOperator(c) || c == '(' || c == ')')
            {
                L.Add(c);
                i++;
                continue;
            }

            // if we reach here, then that means the character isn't valid (u can confirm using breakpoints)
            throw new ArgumentException("Invalid character in expression: '" + c + "'");
        }
    }

    // simple helper. Just a quick check to end with.
    private bool IsOperator(char c)
    {
        return c == '+' || c == '-' || c == '*' || c == '/' || c == '^';
    }

    public void Convert()
    {

        var output = new List<object>(); // Initilize output list, since I need to return it later
        var opStack = new Stack<char>();

        foreach (var token in L)
        {
            if (token is int n)
            {
                output.Add(n); // Verify the token is a number (integer) add it into 'output'
                continue;
            }


            // Need logic here for when its a char (op or parenthesis) because I already handled the int case.
            char cT = (char)token;

            // In theory now I can set if and else conditional statements to handle the operators and parentheses.

            
        }


    }
}
