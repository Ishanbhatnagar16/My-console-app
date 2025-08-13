using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MyPracticeConsoleApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Max in array
            int[] arr = { 1, 23, 36, 47, 55, 34, 11 };
            int temp = arr[0];

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > temp)
                {
                    temp = arr[i];
                }
            }
            Console.WriteLine("Max in array is: " + temp);

            //reverse a string
            string s = "Hello World";
            char[] arr1 = s.ToCharArray();
            Array.Reverse(arr1);
            string reverse = new string(arr1);
            Console.WriteLine("Reversed string is: " + reverse);

            //Palindrome
            string str = "madam";
            for (int i = 0; i < str.Length / 2; i++)
            {
                if (str[i] != str[str.Length - 1 - i])
                {
                    Console.WriteLine("Not a palindrome");
                    return;
                }
            }
            bool palindrome = str == new string(str.Reverse().ToArray());
            Console.WriteLine(palindrome ? "Palindrome" : "Not a palindrome");

            //count of frequency of each element in array
            int[] arr2 = { 1, 2, 2, 3, 4, 4, 4, 5 };
            int counter = 0;
            Dictionary<int, int> d = new Dictionary<int, int>();
            for (int i = 0; i < arr2.Length; i++)
            {
                for (int j = 1; j < arr2.Length; j++)
                {
                    if (arr2[i] == arr2[j])
                    {
                        counter++;
                    }
                }
                if (counter > 0)
                {
                    if (d.ContainsKey(arr2[i]))
                    {
                        d[arr2[i]] = counter;
                    }
                    else
                    {
                        d.Add(arr2[i], counter);
                    }
                    counter = 0;
                }
            }
            foreach (var kvp in d)
                Console.WriteLine($"{kvp.Key} => {kvp.Value}");


            int[] arr8 = { 1, 2, 3, 4, 5, 6, 7 };
            int k = 3;
            for (int i = 0; i < arr8.Length - 1; i++)
            {
                for (int j = arr8.Length - 1; j > 0; j--)
                {

                }
            }

            //Second largest number in array

            int[] arr3 = { 1, 23, 36, 47, 55, 34, 11 };
            int first = int.MinValue;
            int second = int.MinValue;
            foreach (int num in arr3)
            {
                if (num > first)
                {
                    second = first;
                    first = num;
                }
                else if (num > second && num != first)
                {
                    second = num;
                }
            }
            Console.WriteLine("Second largest number is: " + second);


            //count v and c in string
            string str1 = "Hello World";
            int v = 0;
            int c = 0;
            char[] vowels = { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
            char[] chars = str1.ToCharArray();
            foreach (char n in chars)
            {
                if (vowels.Contains(n))
                {
                    v++;
                }
                else if (char.IsLetter(n))
                {
                    c++;
                }
            }
            Console.WriteLine($"vowels:{v}, Constansts: {c}");


            //palindrome using char array
            bool IsPalindrome(string input)
            {
                input = "NITIN";
                char[] arr4 = input.ToLower().ToCharArray();

                for (int i = 0; i < arr4.Length; i++)
                {
                    if (arr4[i] != arr4[arr4.Length - 1 - i])
                    {
                        Console.WriteLine("Not a palindrome");
                        return false;
                    }
                    else
                    {
                        Console.WriteLine("Palindrome");
                        return true;
                    }
                }
                return false;
            }

            //Given an array containing n - 1 distinct numbers in the range 1 to n, find the missing number.
            //Input: [1, 2, 4, 6, 3, 7, 8]
            //Output: 5
            int[] arr5 = { 8, 3, 2, 1, 5, 6, 9 };
            Array.Sort(arr5);
            int temp1 = arr5[0];
            for (int i = 0; i < arr5.Length; i++)
            {
                if (arr5[i] != temp1)
                {
                    Console.WriteLine("Missing number is: " + (i + 1));
                    break;
                }
                else
                {
                    temp1 = temp1 + 1;
                }
            }

            string st3 = "Mississippi";
            Dictionary<char, int> d1 = new Dictionary<char, int>();
            for (int i = 0; i < st3.Length; i++)
            {
                if (d1.ContainsKey(st3[i]))
                {
                    d1[st3[i]]++;
                }
                else
                {
                    d1.Add(st3[i], 1);
                }
            }
            foreach (var kvp in d1)
            {
                Console.WriteLine($"{kvp.Key} => {kvp.Value}");
            }

            string st4 = "A man, a plain, a canal: Panama";
            char[] sc = { ' ', ',', ':' };
            StringBuilder cleanedString = new StringBuilder();

            foreach (char ch in st4)
            {
                if (!sc.Contains(ch))
                {
                    cleanedString.Append(ch);
                }
            }
            st4 = cleanedString.ToString();
            sentencePalindrome();

            bool sentencePalindrome()
            {
                char[] c1 = st4.ToCharArray();
                bool pali1 = false;
                for (int i = 0; i < c1.Length; i++)
                {
                    if (c1[i] != c1[c1.Length - i - 1])
                    {
                        Console.WriteLine("Not a palindrome");
                        return false;
                    }
                    else
                    {
                        Console.WriteLine("palindrome");
                        return true;
                    }
                }
                return false;
            }

            //first not repeated character in string

            //string str2 = "swiss";
            //for (int i = 0; i < str2.Length; i++)
            //{
            //    for (int j = 0; j < str2.Length; j++)
            //    {
            //        if (i != j && str2[i] == str2[j])
            //        {
            //            break;
            //        }
            //        else if (j == str2.Length - 1)
            //        {
            //            Console.WriteLine("First not repeated character is: " + str2[i]);
            //            return;
            //        }
            //    }

            //}

            //Isomorphic
            //string st5 = "egg";
            //string st6 = "add";
            //string st7 = "";
            //if (st5.Length != st6.Length)
            //{
            //    Console.WriteLine("Not isomorphic");
            //    return;
            //}
            //for (int i = 0; i < st5.Length; i++)
            //{
            //    char c1 = st5[i];
            //    char c2 = st6[i];
            //    for (int j = 0; j < st7.Length; j++)
            //    {
            //        if (st5[j] == c1)
            //        {
            //            if (st6[i] != c2)
            //            {
            //                Console.WriteLine("Not isomorphic");
            //                return;
            //            }
            //        }

            //        if (st6[j] == c2)
            //        {
            //            if (st5[i] != c1)
            //            {
            //                Console.WriteLine("Not isomorphic");
            //                return;
            //            }
            //        }
            //    }
            //}
            //Console.WriteLine("Isomorphic");

            //pattern
            int no = 4;
            int count = 1;
            for (int i = 0; i <= no; i++)
            {
                for (int j = 1; j <= count; j++)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
                count++;
            }



            string sq = "swiss";
            Dictionary<char, int> dq = new Dictionary<char, int>();

            foreach (char ch in sq)
            {
                if (dq.ContainsKey(ch))
                {
                    dq[ch]++;
                }
                else
                {
                    dq[ch] = 1;
                }
            }

            for (int i = 0; i < sq.Length; i++)
            {
                if (dq[sq[i]] == 1)
                {
                    Console.WriteLine("First non-repeating character is: " + sq[i]);
                    break;
                }
            }
            Console.WriteLine();

            //Missing number
            int[] num9 = { 3, 0, 1 };
            Array.Sort(num9);
            for (int i = 0; i < num9.Length; i++)
            {
                if (num9[i] != i)
                {
                    Console.WriteLine("Missing number is: " + i);
                }
            }

            //frequesncy of Word
            string sen = "this is a test this is only a test";
            Dictionary<string, int> wordCount = new Dictionary<string, int>();
            string[] strings = sen.Split(' ');
            foreach (string word in strings)
            {
                if (wordCount.ContainsKey(word))
                {
                    wordCount[word]++;
                }
                else
                {
                    wordCount[word] = 1;
                }
            }

            for (int i = 0; i < strings.Length - 1; i++)
            {
                if (wordCount.ContainsKey(strings[i]))
                {
                    Console.WriteLine($"{strings[i]}: {wordCount[strings[i]]}");
                    wordCount.Remove(strings[i]); // To avoid printing duplicates
                }

            }

            // first non repeating char in a string 
            String a = "teeter";
            Dictionary<char, int> cc = new Dictionary<char, int>();

            foreach (char ch in a)
            {
                if (cc.ContainsKey(ch))
                {
                    cc[ch]++;
                }
                else
                {
                    cc[ch] = 1;
                }
            }
            for (int i = 0; i < a.Length; i++)
            {
                if (cc[a[i]] == 1)
                {
                    Console.WriteLine("First non-repeating character is: " + a[i]);
                    break;
                }
            }
            Console.WriteLine();
            //All Pairs With a Given Sum
            int[] arr10 = { 1, 5, 7, -1, 5, 1, 6 };
            int targent = 6;
            for (int i = 0; i < arr10.Length; i++)
            {
                for (int j = i; j < arr10.Length - 1; j++)
                {
                    if (arr10[j] + arr10[j + 1] == targent)
                    {
                        Console.WriteLine($"Pair with sum {targent} is: ({arr10[j]}, {arr10[j + 1]})");
                    }
                    break;
                }
            }

            Console.WriteLine();
            //check If a number is a power of two.
            int nu = 16;
            int nu2 = 2;
            int check = nu / 2;
            bool tempi = false;
            for (int i = 0; i < check; i++)
            {

                if (nu2 * 2 == nu)
                {
                    tempi = true;
                    break;
                }
                else
                {
                    nu2 = nu2 * 2;
                }
            }
            if (tempi == true)
            {
                Console.WriteLine(true);
            }
            else
            {
                Console.WriteLine(false);
            }

            //Reverse words in string
            string[] sentence = "The sky is blue".Split(' ');
            string ans1 = "";
            for (int i = sentence.Length - 1; i > 0; i--)
                ans1 = ans1 + sentence[i] + " ";
            Console.Write(ans1.Substring(0,
                          ans1.Length - 1));

            //group Anagrams
            //string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };
            //char[] sortedArray = new char[words.Length];
            //Array.Sort(words, (x, y) => x.Length.CompareTo(y.Length));
            //for (int i = 0; i < words.Length; i++)
            //{
            //    char[] temp9 = words[i].ToCharArray();
            //    sortedArray[i] = Array.Sort(temp9)
            //    Console.WriteLine(words[i]);
            //}
            Console.WriteLine();
            Console.WriteLine();


            //Anagram
            string st1 = "listen";
            string st2 = "silent";
            char[] arr6 = st1.ToCharArray();
            char[] arr7 = st2.ToCharArray();
            Array.Sort(arr6);
            Array.Sort(arr7);
            for (int i = 0; i < arr6.Length; i++)
            {
                if (arr6[i] != arr7[i])
                {
                    Console.WriteLine("Not anagram");
                }
            }
            Console.WriteLine("Anagram");

            //Second largest number in an array
            int[] arr11 = { 12, 35, 1, 10, 34, 1 };
            Array.Sort(arr11);
            Console.WriteLine("Second Largest number" + arr11[arr11.Length - 2]);

            //function for palindrome
            var result = Palindrome("Madam");
            Console.WriteLine(result);
            result = Palindrome("hello");
            Console.WriteLine(result);

            //first repeating charecter of the string
            String a1 = "abca";
            Dictionary<char, int> cd = new Dictionary<char, int>();

            foreach (char ch in a1)
            {
                if (cd.ContainsKey(ch))
                {
                    cd[ch]++;
                }
                else
                {
                    cd[ch] = 1;
                }
            }
            for (int i = 0; i < a1.Length; i++)
            {
                if (cc[a[i]] > 1)
                {
                    Console.WriteLine("First repeating charecter of the string: " + a1[i]);
                    break;
                }
            }
            Console.WriteLine();
            //longest Sub string without repeating char
            string si = "abcabcbb";
            int n1 = si.Length;
            int res = 0;

            for (int i = 0; i < n1; i++)
            {
                bool[] vis = new bool[26];
                for (int j = i; j < n1; j++)
                {
                    if (vis[si[j] - 'a'] == true)
                    {
                        break;
                    }
                    else
                    {
                        res = Math.Max(res, j - i + 1);
                        vis[si[j] - 'a'] = true;
                    }
                }
            }
            Console.WriteLine("result" + res);


            int[] i1 = { 2, 2, 1, 1, 2, 2 };
            Dictionary<int, int> du = new Dictionary<int, int>();

            for (int i = 0; i < i1.Length; i++)
            {
                if (du.ContainsKey(i1[i]))
                {
                    du[i1[i]]++;
                }
                else
                {
                    du[i1[i]] = 1;
                }
            }
            var re = du.Values.Max();
            if (re > i1.Length / 2)
            {
                Console.WriteLine("output" + du.Values.Max());
            }
            else
            {
                Console.WriteLine("-1");
            }

            Console.WriteLine();
            var res1 = ValidParentheses("({[]})");
            Console.WriteLine(res1);
            var res2 = ValidParentheses("({])");
            Console.WriteLine(res2);

            //Number occurring more than once in an array
            int[] i2 = { 4, 3, 2, 7, 8, 2, 3, 1 };
            Dictionary<int, int> du1 = new Dictionary<int, int>();

            for (int i = 0; i < i2.Length; i++)
            {
                if (du1.ContainsKey(i2[i]))
                {
                    du1[i2[i]]++;
                }
                else
                {
                    du1[i2[i]] = 1;
                }
            }

            for (int i = 0; i <= i2.Length; i++)
            {
                if (du1.ContainsKey(i) && du1[i] > 1)
                {
                    Console.WriteLine("Number occurring more than once: " + i);
                    break;
                }
            }

            //Duplicate in an array 
            int[] da = { 4, 3, 2, 7, 8, 2, 3, 1 };
            HashSet<int> seen = new HashSet<int>();
            for (int i = 0; i < da.Length; i++)
            {
                if (seen.Contains(da[i]))
                {
                    Console.WriteLine("Duplicate number is: " + da[i]);
                    break;
                }
                seen.Add(da[i]);
            }

            // Implement a Stack with GetMin()

            Stack<int> st = new Stack<int>();
            for (int i = 0; i < 10; i++)
            {
                st.Push(i);
            }
            Console.WriteLine("Stack pop Emement" + st.Pop());
            Console.WriteLine("Stack top Emement" + st.Peek());
            Console.WriteLine("Minimum in Stack" + st.Min());

            //Longest palindrome Substring
            string s9 = "babad";
            List<string> res12 = new List<string>();
            for (int i = 0; i < s9.Length; i++)
            {
                for (int j = i; j < s9.Length; j++)
                {
                    res12.Add(s.Substring(i, j - i + 1));
                }
            }

            for (int i = 0; i < res12.Count(); i++)
            {
                if (Palindrome(res12[i]))
                {
                    break;
                }
                else
                {
                    res12.RemoveAt(i);
                }
            }

            var longest = res12.Max(w => w.Length);
            Console.WriteLine("Longest Palindrome Substring is: " + res12[longest]);

            //Triplate with sum zero.
            int[] ints = { -1, 0, 1, 2, -1, -4 };
            List<string> strings1 = new List<string>();
            Array.Sort(ints);
            for (int i = 0; i < ints.Length - 2; i++)
            {
                //string sub = ints[i].ToString().Substring(i, i + 3);
                if (ints[0] + ints[1] + ints[2] == 0)
                {
                    Console.WriteLine("Triplet with sum zero: [" + ints[0] + ints[1] + ints[2] + "]");
                }
            }
            for (int i = 0; i < strings1.Count; i++)
            {
                Console.WriteLine("Triplet with sum zero: " + strings1[i]);
            }

            string sp1 = "waterbottle".ToLower();
            string sp2 = "erbottlewat".ToLower();
            Array.Sort(sp1.ToCharArray());
            Array.Sort(sp2.ToCharArray());
            if (sp1 == sp2)
            {
                Console.WriteLine("Yes it is a rotaion");
            }

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
            var lo = numbers.Where(x => x % 2 == 0).ToList();
            var li = numbers.Where(x => x > 3).OrderByDescending(x => x).ToList();
            List<string> cities = new List<string> { "Delhi", "Mumbai", "Chennai", "Kolkata", "Delhi" };
            cities = cities.Distinct().ToList();

            string cityWithMaxChars = cities.OrderByDescending(c9 => c9.Length).FirstOrDefault();
            cities.FindAll(c9 => c9.StartsWith("C"));


            List<string> names = new List<string> { "Sam", "Alex", "John", "Jennifer", "Sara", "Amanda" };
            names = names.Where(n => n.StartsWith("A")).ToList();
            names = names.OrderByDescending(n => n).ToList();
            var x1 = names.Max(n => n.Length).ToString();

            List<int> scores = new List<int> { 95, 67, 89, 100, 74, 100, 89 };
            scores = scores.Where(s21 => s21 >= 80).ToList();
            int greatestScore = scores.Max();
            scores = scores.Distinct().OrderBy(s3 => s3).ToList();

            List<string> cities1 = new List<string> { "Delhi", "Mumbai", "Bangalore", "Chennai", "Delhi", "Mumbai" };
            cities1 = cities1.Distinct().ToList();
            cities1 = cities1.OrderByDescending(s3 => s3.Length).Skip(1).ToList();
            cities1 = cities1.Where(c2 => c2.StartsWith("a")).ToList();





            //Missing Number in a Sequence
            int[] we = { 1, 2, 4, 5 };
            Array.Sort(we);
            int temp2 = we[0];
            for (int i = 1; i < we.Length; i++)
            {
                if (we[i] != (temp2 + 1))
                {
                    Console.WriteLine("Missing number in sequence is: " + (i + 1));
                    break;
                }
                else
                {
                    temp2 = we[i];
                }
            }

            //check for balanced parentheses
            string st8 = "{[()]}";
            Stack<char> chars1 = new Stack<char>();

            for (int i = 0; i < st8.Length; i++)
            {
                if (st8[i] == '(' || st8[i] == '{' || st8[i] == '[')
                {
                    chars1.Push(st8[i]);
                }

                else
                {
                    if (chars1.Count > 0 && ((chars1.Peek() == '(' && st8[i] == ')') ||
                        (chars1.Peek() == '{' && st8[i] == '}') ||
                        (chars1.Peek() == '[' && st8[i] == ']')))
                    {
                        chars1.Pop();
                    }
                    else
                    {
                        break;
                    }
                }
            }
            Console.WriteLine(chars1.Count == 0 ? "true" : "false");

            //First Non-Repeating Character
            string su = "aabbccddeefg";
            Dictionary<char, int> charCount = new Dictionary<char, int>();

            for (int i = 0; i < su.Length; i++)
            {
                if (charCount.ContainsKey(su[i]))
                {
                    charCount[su[i]]++;
                }
                else
                {
                    charCount[su[i]] = 1;
                }
            }

            for (int i = 0; i < su.Length; i++)
            {
                if (charCount[su[i]] == 1)
                {
                    Console.WriteLine(su[i]);
                }

            }

            //longest common prefix
            string[] strings2 = { "flower", "flow", "flight" };
            string res3 = strings2[0];
            int o = res3.Length;

            foreach (string word in strings2)
            {
                int j = 0;
                foreach (char ch in word)
                {
                    if (j > o || res3[j] != ch)
                    {
                        break;
                    }
                    j += 1;
                }
                o = Math.Min(o, j);
            }

            Console.WriteLine("Longest common prefix is: " + strings2[0].Substring(0, o));

            //Find all pairs with Given Sum
            int[] it = { 1, 2, 3, 4, 5 };
            int res4 = 6;
            for (int i = 0; i < it.Length; i++)
            {
                for (int j = i; j < it.Length; j++)
                {
                    if (it[i] + it[j] == res4)
                    {
                        Console.WriteLine($"Pair with sum {res4} is: ({it[i]}, {it[j]})");
                    }
                }
            }

            //alternate approach to all the pair with given sum
            HashSet<int> seenNumbers = new HashSet<int>();
            for (int i = 0; i < it.Length; i++)
            {
                int com = res4 - it[i];
                if (seenNumbers.Contains(com))
                {
                    Console.WriteLine($"Pair with sum {res4} is: ({it[i]}, {com})");
                }
                else
                {
                    seenNumbers.Add(it[i]);
                }
            }

            //Count charecter in a string
            string g = "programming";
            Dictionary<char, int> charFrequency = new Dictionary<char, int>();

            for (int i = 0; i < g.Length; i++)
            {
                if (charFrequency.ContainsKey(g[i]))
                {
                    charFrequency[g[i]]++;
                }
                else
                {
                    charFrequency[g[i]] = 1;
                }
            }
            for (int i = 0; i < g.Length; i++)
            {
                Console.WriteLine($"{g[i]}: {charFrequency[g[i]]}");
            }

            //Arrange zeros at the end of an array
            //int[] q = { 0, 1, 0, 3, 12 };
            //int countZeros = 0;
            //List<int> resultList = new List<int>();
            //Stack<int> sm = new Stack<int>();
            //for (int i = 0; i < q.Length; i++)
            //{
            //    if (q[i] != 0)
            //    {
            //        sm.Push(q[i]);
            //    }
            //    else
            //    {
            //        countZeros++;
            //    }
            //}

            //for (int i = 0; i < q.Length; i++)
            //{
            //    if (sm.Count > 0)
            //    {
            //        resultList.Add(sm.Pop());
            //    }
            //}
            //resultList.Sort();
            //for (int i = q.Length - countZeros; i < q.Length; i++)
            //{
            //    resultList.Add(0);
            //}
            //for (int i = 0; i < q.Length; i++)
            //{
            //    Console.Write(resultList.ElementAt(i) + " ");
            //}


            //Check if the no is a power of 2 
            //int nu1 = 8;
            //bool re1 = false;
            //for (int i = 0; i < nu1; i = i * 2)
            //{
            //    if (i == nu1)
            //    {
            //        re1 = true;
            //        Console.WriteLine("True");
            //    }
            //}
            //if (!re1)
            //{
            //    Console.WriteLine("False");
            //}

            //Find the first positive Integer
            int[] arr12 = { 3, 4, -1, 1 };
            int possitiveValues = 1;
            int tot = 0;
            int comptot = 0;
            for (int i = 0; i < arr12.Length; i++)
            {
                if (arr12[i] > 0)
                {
                    possitiveValues++;
                    tot += i;
                    comptot += arr12[i];
                }
            }
            Console.WriteLine("First positive integer is: " + (tot - comptot));

            //return all elements that appear more than ⌊ n/3 ⌋ times.
            int[] arr13 = { 3, 2, 3, 2, 2 };
            Dictionary<int, int> frequencyMap = new Dictionary<int, int>();

            for (int i = 0; i < arr13.Length; i++)
            {
                if (frequencyMap.ContainsKey(arr13[i]))
                {
                    frequencyMap[arr13[i]]++;
                }
                else
                {
                    frequencyMap[arr13[i]] = 1;
                }
            }
            //for (int i = 0; i < arr13.Length; i++)
            //{
            //    if (frequencyMap[arr13[i]] > arr13.Length / 3)
            //    {
            //        Console.WriteLine("Element appearing more than n/3 times: " + arr13[i]);
            //        frequencyMap.Remove(arr13[i]);
            //    }
            //}

            //Consecutive duplicated from a string
            string inp = "aaabbccddeee";
            Stack<char> stack = new Stack<char>();
            for (int i = 0; i < inp.Length; i++)
            {
                if (stack.Count == 0 || stack.Peek() != inp[i])
                {
                    stack.Push(inp[i]);
                }
            }
            foreach (char c4 in stack)
            {
                Console.Write(c4);
            }

            //Longest Palindrome Substring

            string st5 = "babad";
            int len = st5.Length;
            List<string> substrings = new List<string> { };
            for (int i = 0; i < len; i++)
            {
                for (int j = 1; j <= len - i; j++)
                {
                    if (st5.Substring(i, j).Length > 2)
                    {
                        string te = st5.Substring(i, j);
                        substrings.Add(te);
                    }
                }
            }
            for (int i = 0; i < substrings.Count; i++)
            {
                if (Palindrome(substrings[i]))
                {
                    Console.WriteLine(substrings[i]);
                }
            }

            //Element that Appears Once (All Other Twice)
            int[] arr14 = { 2, 3, 5, 4, 5, 3, 4 };
            bool flag = true;
            for (int i = 0; i < arr14.Length; i++)
            {
                for (int j = 1; j < arr14.Length; j++)
                {
                    if (arr14[i] == arr14[j])
                    {
                        flag = false;
                        break;
                    }
                }
                if (flag == true)
                    Console.WriteLine(arr14[i]);
            }

            //same question with complexity.
            Array.Sort(arr14);
            bool flag1 = true;
            for (int i = 0; i < arr14.Length - 1; i++)
            {
                if (arr14[i] != arr14[i + 1])
                {
                    Console.WriteLine("Element that appears once: " + arr14[i]);
                }
                else
                {
                    i++;
                }
            }

            List<int> nums = new List<int> { 10, 25, 33, 40, 15, 33, 25, 60 };
            nums = nums.Distinct().Where(x => x > 30).ToList();
            nums = nums.OrderByDescending(x => x).Skip(1).ToList();
            var frequency = nums.GroupBy(n => n)
                                   .Select(group => new { Number = group.Key, Count = group.Count() });


            //Find the missing and repeating number
            int[] ints1 = { 3, 1, 2, 5, 3 };
            Array.Sort(ints1);
            int count1 = ints[0];
            for (int i = 0; i < ints1.Length - 1; i++)
            {
                if (ints[i] + 1 != ints[i + 1])
                {
                    Console.WriteLine("Missing number is: " + (ints1[i] + 1));
                    break;
                }
            }
            for (int i = 0; i < ints1.Length - 1; i++)
            {
                if (ints1[i] == ints1[i + 1])
                {
                    Console.WriteLine("Repeating number is: " + ints1[i]);
                    break;
                }
            }

            //Group Amnangrams Together
            string[] anagrams = { "eat", "tea", "tan", "ate", "nat", "bat" };
            Dictionary<string, List<string>> anagramGroups = new Dictionary<string, List<string>>();

            foreach (string word in anagrams)
            {
                char[] charArray = word.ToCharArray();
                Array.Sort(charArray);
                string sortedWord = new string(charArray);
                if (!anagramGroups.ContainsKey(sortedWord))
                {
                    anagramGroups[sortedWord] = new List<string>();
                }
                anagramGroups[sortedWord].Add(word);
            }

            foreach (var group in anagramGroups)
            {
                Console.WriteLine($"Anagrams: {string.Join(", ", group.Value)}");
            }

            List<string> words = new List<string> { "apple", "banana", "cherry", "apple", "banana", "date" };
            List<int> numbs = new List<int> { 5, 12, 7, 5, 20, 25, 12 };

            words = words.Distinct().ToList();
            numbs = numbs.Distinct().ToList();

            words = words.OrderByDescending(x => x.Length).Skip(1).ToList();
            numbs = numbs.OrderByDescending(x => x).Skip(1).ToList();

            numbs = numbs.Where(x => x % 1 == 0).ToList();

            var sum = numbs.Where(x => x % 2 == 0).Sum();
            numbs = numbs.Where(x => x > 0).ToList();

            string shortest = words.OrderBy(x => x.Length).FirstOrDefault();
            var wors = words.GroupBy(n => n[1])
                                   .Select(group => new { Number = group.Key, Count = group.Count() });

            //longestSubstringLength
            string st9 = "1100011110";
            int count0s = 0;
            int counts1 = 0;

            for (int i = 0; i < st9.Length; i++)
            {
                if (st9[i] == '0')
                {
                    count0s++;
                }
                else if (st9[i] == '1')
                {
                    counts1++;
                }
            }
            int longestSubstringLength = 0;
            if (count0s > counts1)
            {
                longestSubstringLength = count0s - counts1;
            }
            else if (counts1 > count0s)
            {
                longestSubstringLength = counts1 - count0s;
            }
            Console.WriteLine("longestSubstringLength" + ((st9.Length - 1) - longestSubstringLength));

            //Check If Array Can Be Divided into Pairs with Equal Sum  
            //int[] in1 = { 1, 5, 3, 3, 4, 2 };
            //int targetSum = in1.Sum() / (in1.Length / 2);
            //if (in1.Length % 2 != 0 || in1.Sum() % (in1.Length / 2) != 0)
            //{
            //    Console.WriteLine("Cannot be divided into pairs with equal sum.");
            //}
            //else
            //{
            //    Dictionary<int, int> frequencyMap1 = new Dictionary<int, int>();
            //    foreach (int num in in1)
            //    {
            //        if (frequencyMap1.ContainsKey(num))
            //        {
            //            frequencyMap1[num]++;
            //        }
            //        else
            //        {
            //            frequencyMap1[num] = 1;
            //        }
            //    }

            //    bool canDivide = true;
            //    foreach (int num in in1)
            //    {
            //        int complement = targetSum - num;
            //        if (frequencyMap1.ContainsKey(num) &&
            //            frequencyMap1.ContainsKey(complement))
            //        {
            //            frequencyMap1[num]--;
            //            frequencyMap1[complement]--;
            //        }
            //        else
            //        {
            //            canDivide = false;
            //            break;
            //        }
            //    }

            //    Console.WriteLine(canDivide ? "Can be divided into pairs with equal sum." : "Cannot be divided into pairs with equal sum.");
            //}

            List<int> data = new List<int> { 10, 5, 15, 10, 20, 25, 5, 30 };
            List<string> nam = new List<string> { "Alice", "Bob", "Charlie", "David", "Alex", "Albert" };

            data = data.Where(x => x > 15).ToList();
            data = data.Distinct().OrderBy(x => x).ToList();
            data = data.OrderByDescending(x => x).Skip(1).ToList();
            var ag = data.Where(x => x % 5 == 0).Average(xt => xt);
            var frequencyMap2 = numbers.GroupBy(n => n)
                                   .ToDictionary(g1 => g1.Key, g1 => g1.Count());
            nam = nam.Where(n => n.StartsWith("A")).ToList();
            var maxnam = nam.Max(n => n.Length);
            var ns = nam.GroupBy(n => n[0]);

            //One String is a Subsequence of Another
            string s1 = "abc";
            string s2 = "aecdb";
            counter = 0;
            bool isSubsequence = false;
            for (int i = 0; i < s1.Length; i++)
            {
                for (int j = counter; j < s2.Length; j++)
                {
                    if (s1[i] == s2[j])
                    {
                        counter = j;
                        isSubsequence = true;
                        break;
                    }
                }
                if (!isSubsequence)
                {
                    Console.WriteLine("Not a subsequence");
                }
                isSubsequence = false;
            }
            if (!isSubsequence)
            {
                Console.WriteLine("Is a subsequence");
            }


            //Compress a String
            string st10 = "aaabbc";
            Dictionary<char, int> resultset = new Dictionary<char, int>();
            for (int i = 0; i < st10.Length; i++)
            {
                if (resultset.ContainsKey(st10[i]))
                {
                    resultset[st10[i]]++;
                }
                else
                {
                    resultset[st10[i]] = 1;
                }
            }
            foreach (var pair in resultset)
            {
                Console.Write(pair.Key.ToString() + pair.Value);
            }

            //Find Majority Element (> n/2 times)
            int[] ints2 = { 3, 3, 4, 2, 3, 3, 3 };
            Dictionary<int, int> frequencyMap3 = new Dictionary<int, int>();

            foreach (var i in ints2)
            {
                if (frequencyMap3.ContainsKey(i))
                {
                    frequencyMap3[i]++;
                }
                else
                {
                    frequencyMap3[i] = 1;
                }
            }

            var v1 = frequencyMap3.Max(kvp => kvp.Value > ints2.Length / 2 ? kvp.Key : -1);
            Console.WriteLine(v1);

            List<int> values = new List<int> { 5, 10, 15, 20, 25, 5, 15, 30 };
            List<string> nams = new List<string> { "Anna", "Brian", "Clara", "Daniel", "Albert", "Bob", "Cindy" };

            //Task 1: Get all even numbers from values.
            values = values.Where(x => x % 2 == 0).ToList();
            //Task 2: Find the highest value that is divisible by 5.
            var tt = values.Where(x => x % 5 == 0).Max();
            //Task 3: Filter distinct values and order them in ascending order.
            values = values.Distinct().OrderBy(x => x).ToList();
            //Task 4: Group values by number and get their frequencies.
            values = values.GroupBy(x => x)
                .Select(gq => new { Number = gq.Key, Count = gq.Count() })
                .ToList()
                .Select(x => x.Number)
                .ToList();
            //Task 5: Get names starting with B or C.
            nams = nams.Where(n => n.StartsWith("B") || n.StartsWith("A")).ToList();
            //Task 6: Find the longest name.
            var longestName = nams.OrderByDescending(n => n.Length).FirstOrDefault();
            //Task 7: Return names that contain the letter a(case -insensitive).
            nams = nams.Where(n => n.Contains("a") || n.Contains("A")).ToList();
            //Task 8: Count how many names have more than 5 characters.
            int countLongNames = nams.Count(n => n.Length > 5);
            values = values.OrderByDescending(n => n).Take(3).ToList();
            var ac = values.SingleOrDefault(x => x == 20);



            //longest consecutive sequence
            int[] arr15 = { 1, 2, 15, 16, 17, 45 };
            HashSet<int> numSet = new HashSet<int>(arr15);
            int maxLength = 0;
            List<int> longestSequence = new List<int>();

            foreach (int num in numSet)
            {
                if (!numSet.Contains(num - 1)) // Check if it's the start of a sequence  
                {
                    int currentNum = num;
                    int currentLength = 1;
                    List<int> currentSequence = new List<int> { currentNum };

                    while (numSet.Contains(currentNum + 1))
                    {
                        currentNum++;
                        currentLength++;
                        currentSequence.Add(currentNum);
                    }

                    if (currentLength > maxLength)
                    {
                        maxLength = currentLength;
                        longestSequence = currentSequence;
                    }
                }
            }

            Console.WriteLine($"Longest consecutive sequence length: {maxLength}");
            Console.WriteLine("Sequence: " + string.Join(", ", longestSequence));

            //string input = "hello";
            //var freques = input.GroupBy(c2 => c2).Select(g2 => new { Char = g2.Key, Cou1 = g2.Count() });

            //count substring with Given Sum(k)
            int[] num10 = { 1, 1, 1 };
            int k1 = 2;
            int outputcounter = 0;
            for (int i = 0; i < num10.Length; i++)
            {
                for (int j = i + 1; j < num10.Length; j++)
                {
                    if (num10[i] + num10[j] == k1)
                    {
                        outputcounter++;
                    }
                }
            }
            Console.WriteLine("Number of pairs with sum " + k1 + ": " + outputcounter);

            //All Duplicates in an Array
            int[] num11 = { 4, 3, 2, 7, 8, 2, 3, 1 };
            List<int> nonDup = new List<int>();
            List<int> duplicate = new List<int>();
            for (int i = 0; i < num11.Length; i++)
            {
                if (!nonDup.Contains(num11[i]))
                {
                    nonDup.Add(num11[i]);
                }
                else
                {
                    duplicate.Add(num11[i]);
                }
            }

            for (int i = 0; i < duplicate.Count; i++)
            {
                Console.WriteLine("Duplicate number is: " + duplicate[i]);
            }

            List<int> val = new List<int> { 10, 15, 20, 25, 10, 35, 40, 25 };
            List<string> ns1 = new List<string> { "Ravi", "Ankit", "Neha", "Bhavya", "Chirag", "Ananya" };

            //val = val.Where(x => x % 10 == 0).ToList();
            //val = val.Distinct().OrderByDescending(x => x).Skip(1).ToList();
            //var av = val.Where(x => x % 2 != 0).Average();
            //var fuy = val.GroupBy(x => x).Select(z => new { Char = z.Key, Cou1 = z.Count() });

            //ns1 = ns1.Where(n => n.EndsWith("a")).ToList();
            //int cou = ns1.Where(n => n.Contains('i')).Count();
            //var sotest = ns1.OrderBy(x => x.Length).FirstOrDefault();
            //var fuy1 = ns1.GroupBy(n => n[0])
            //                       .Select(group => new { Char = group.Key, Count = group.Count() });

            //Check if a Number is Palindrome Without Using String Conversion
            var int3 = 12321;
            List<int> pali = new List<int>(5);
            flag = true;
            for (int i = 0; i < 5; i++)
            {
                var temp3 = int3 % 10;
                pali.Add(temp3);
                int3 /= 10;
            }
            for (int i = 0; i < pali.Count / 2; i++)
            {
                if (pali[i] != pali[pali.Count - 1])
                {
                    flag = false;
                    Console.WriteLine("Not a Palindrome");
                }
            }
            if (flag == true)
            {
                Console.WriteLine("Is a Palindrome");
            }

            //Find the first non repeating integer in an array
            int[] num12 = { 4, 5, 1, 2, 0, 4, 5, 2 };
            Dictionary<int, int> dic = new Dictionary<int, int>();

            for (int i = 0; i < num12.Length; i++)
            {
                if (dic.ContainsKey(num12[i]))
                {
                    dic[num12[i]]++;
                }
                else
                {
                    dic[num12[i]] = 1;
                }
            }

            for (int i = 0; i < num12.Length; i++)
            {
                if (dic[num12[i]] == 1)
                {
                    Console.WriteLine("First non-repeating integer is: " + num12[i]);
                    break;
                }
            }

            //Find all pairs with a specific Difference
            int[] num13 = { 4, 5, 1, 2, 0, 4, 5, 2 };
            int k2 = 1;
            for (int i = 0; i < num13.Length; i++)
            {
                for (int j = i + 1; j < num13.Length; j++)
                {
                    if (((num13[i] - num13[j]) > 0) && ((num13[i] - num13[j]) == 0))
                    {
                        Console.WriteLine($"Pair with difference {k2} is: ({num13[i]}, {num13[j]})");
                    }
                    else if (((num13[j] - num13[i]) > 0) && ((num13[j] - num13[i]) == 0))
                    {
                        Console.WriteLine($"Pair with difference {k2} is: ({num13[j]}, {num13[i]})");
                    }
                }
            }

            List<int> va = new List<int> { 10, 20, 30, 10, 40, 50, 20 };
            List<string> na = new List<string> { "Alex", "John", "Amanda", "Charlie", "Alice", "Amit" };

            //Get all values that are multiples of 10.
            va = va.Where(x => x % 10 == 0).ToList();

            // Find the second highest unique value.
            var secHigVal = va.OrderByDescending(x => x).Skip(1).ToList();

            //Count how many values are greater than 25.
            var count5 = va.Where(x => x > 25).Count();

            //Group numbers and get their frequencies.
            var ks = va.GroupBy(x => x).Select(m => new { key = m.Key, value = m.Count() });

            //Find all names that start with "A" and are longer than 4 characters.
            na = na.Where(x => x.StartsWith("A") && x.Length > 4).ToList();

            //Get the average length of names.
            var avgLengthna = na.Average(x => x.Length);

            //Return names ordered by their second character.
            na = na.OrderBy(x => x[1]).ToList();

            //Group names by length and count how many names fall in each group.
            var ks1 = na.GroupBy(x => x.Length).Select(m => new { key = m.Key, value = m.Count() });

            //Max product of two Integer in an Array.
            int[] arr17 = { -10, -3, 5, 6, -2 };
            Array.Sort(arr17);
            int maxProduct = Math.Max(arr17[0] * arr17[1], arr17[arr17.Length - 1] * arr17[arr17.Length - 2]);
            Console.WriteLine(maxProduct);
            int negcounter = 0;


            //Rearrange Array Alternating Positive and Negative
            int[] arr16 = { 1, 2, 3, -4, -1, 4 };
            Array.Sort(arr16);
            counter = 0;
            for (int i = 0; i < arr16.Length - 1; i++)
            {
                if (arr16[i] > 0)
                {
                    counter = i;
                    break;
                }
            }

            for (int i = counter; i < arr16.Length; i++)
            {
                if (negcounter < counter)
                {
                    Console.Write(arr16[i] + ",");
                    Console.Write(arr16[negcounter] + ",");
                    negcounter++;
                }
                else
                {
                    Console.Write(arr16[i] + ",");
                }
            }

            List<int> num1 = new List<int> { 5, 12, 8, 21, 14, 8, 7, 21, 28 };
            List<string> names1 = new List<string> { "Arjun", "Bhavya", "Chetan", "Anika", "Amit", "Rhea", "Zoya" };

            //Task 1: Get all numbers that are divisible by 4 or 7 but not both.
            num1 = num1.Where(x => x % 4 == 0 && x % 7 == 0).ToList();

            //Task 2: Find the second most frequent number.
            var secondmostfreq = num1
                .GroupBy(x => x).OrderByDescending(g2 => g2.Count()).Skip(1)
                .Select(g2 => g2.Key)
                .FirstOrDefault();
            //Task 3: Calculate moving average over a window size of 3.
            //not able to solve please help 
            //Task 4: Group numbers by whether they're prime or composite.
            //not able to solve please help 
            //Task 5: Get all names that contain exactly 2 vowels.
            names1 = names1.Where(x => x.Count(xc => "aeiouAEIOU".Contains(xc)) == 2).ToList();

            //Task 6: Return the names grouped by length, ordered by group size descending.
            names1 = names.GroupBy(x => x.Length)
                .OrderByDescending(g2 => g2.Count())
                .SelectMany(g2 => g2)
                .ToList();

            //Task 7: Find palindromic names.
            names1 = names1.Where(n => Palindrome(n)).ToList();

            //Task 8: Select names where the sum of character positions(A= 1, B= 2, ...) is even.
            //not able to solve. 



            string s90 = "ishaaan";
            char[] ar = s90.ToCharArray();
            var ans = ar.Distinct().OrderBy(x=> x);
            Console.WriteLine("Result"+ ans);







        }

        public static bool Palindrome(string st)
        {
            char[] arr = st.ToLower().ToCharArray();
            int n = arr.Length;
            bool isPalindrome = true;
            for (int i = 0; i < (n-1) / 2; i++)
            {
                if (arr[i] != arr[(n-1) - i])
                {
                    isPalindrome = false;
                }
            }
            return isPalindrome;
        }

       //String brackets in sequence
       public static bool ValidParentheses(string s)
       {
            Stack<char> st = new Stack<char>();

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '(' || s[i] == '{' || s[i] == '[')
                {
                    st.Push(s[i]);
                }
                else
                {
                    if (st.Count > 0 && ((st.Peek() == '(' && s[i] == ')') ||
                        (st.Peek() == '{' && s[i] == '}') ||
                        (st.Peek() == '[' && s[i] == ']')))
                    {
                        st.Pop();
                    }
                    else
                    {
                        return false;
                    }

                }
            }
            return st.Count == 0;
        }

        public string LongestWord()
        {
            string str = "I Am preparing for my backend developer interview";
            string[] words = str.Split(' ');
            string longestword = "";
            foreach (string word in words)
            {
                if (word.Length > longestword.Length)
                {
                    longestword = word;
                }

            }
            return longestword;
        }

        public bool Isomorphic(string s1, string s2)
        {
            if (s1.Length != s2.Length)
            {
                return false;
            }
            Dictionary<char, char> mapping = new Dictionary<char, char>();
            HashSet<char> usedChars = new HashSet<char>();
            for (int i = 0; i < s1.Length; i++)
            {
                char c1 = s1[i];
                char c2 = s2[i];
                if (mapping.ContainsKey(c1))
                {
                    if (mapping[c1] != c2)
                    {
                        return false;
                    }
                }
                else
                {
                    if (usedChars.Contains(c2))
                    {
                        return false;
                    }
                    mapping[c1] = c2;
                    usedChars.Add(c2);
                }
            }
            return true;
        }
    }
}
