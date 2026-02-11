static bool IsPalindrome(string word)
{
        Stack<char> st = new Stack<char>();
        foreach (char c in word)
        {
            st.Push(c);
        }

        foreach (char c in word)
        {
            if (c != st.Pop())
                return false;
        }

        return true;
}

Console.WriteLine("** Palindrome Checker **");
Console.WriteLine("Enter a string : ");
string word;
word = Console.ReadLine();
Console.WriteLine(IsPalindrome(word));
    
