Console.WriteLine(ReverseVowels("hello"));      // holle
Console.WriteLine(ReverseVowels("leetcode"));   // leotcede

static string ReverseVowels(string s)
{
    char[] chars = s.ToCharArray();
    string vowels = "aeiouAEIOU";
    int left = 0;
    int right = chars.Length - 1;

    while (left < right)
    {
        if (!vowels.Contains(chars[left]))
        {
            left++;                          // not a vowel: move left pointer in
        }
        else if (!vowels.Contains(chars[right]))
        {
            right--;                         // not a vowel: move right pointer in
        }
        else
        {
            char temp = chars[left];         // both are vowels: swap them
            chars[left] = chars[right];
            chars[right] = temp;
            left++;
            right--;
        }
    }
    return new string(chars);
}