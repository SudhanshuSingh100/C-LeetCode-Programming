string RemoveChar(string s, char target)
{
    char[] arr = new char[s.Length];
    int idx = 0;
    foreach (char c in s)
        if (c != target) arr[idx++] = c;
    return new string(arr, 0, idx);
}
