public static class Bob
{
    public static string Response(string statement)
    {
        if (string.IsNullOrWhiteSpace(statement))
        {
            return "Fine. Be that way!";
        }

        statement = statement.Trim();

        bool isQuestion = statement.EndsWith("?");
        bool hasLetters = false;
        bool allCaps = true;

        foreach (char c in statement)
        {
            if (char.IsLetter(c))
            {
                hasLetters = true;
                if (!char.IsUpper(c))
                {
                    allCaps = false;
                }
            }
        }

        if (isQuestion && hasLetters && allCaps)
        {
            return "Calm down, I know what I'm doing!";
        }
        else if (isQuestion)
        {
            return "Sure.";
        }
        else if (hasLetters && allCaps)
        {
            return "Whoa, chill out!";
        }
        else
        {
            return "Whatever.";
        }
    }
}
