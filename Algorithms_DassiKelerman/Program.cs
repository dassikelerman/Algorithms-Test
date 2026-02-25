using System;
using System.Collections.Generic;

//מבחן באלגוריתמים הדסה קלרמן 328470497

//תשובה 1
static void func1(int[] nums)
{
    int maxSum = nums[0], currentSum = nums[0];
    int start = 0, end = 0, tempStart = 0;

    for (int i = 1; i < nums.Length; i++)
    {
        if (currentSum < 0)
        {
            currentSum = nums[i];
            tempStart = i;
        }
        else
        {
            currentSum += nums[i];
        }

        if (currentSum > maxSum)
        {
            maxSum = currentSum;
            start = tempStart;
            end = i;
        }
    }

    Console.WriteLine("Maximum sum: " + maxSum);
    Console.Write("Subarray: ");
    for (int i = start; i <= end; i++)
        Console.Write(nums[i] + " ");
    Console.WriteLine();
}

/*
מצאתי תת־מערך עם סכום מקסימלי 
בכל צעד אני בודקת אם להמשיך את הרצף הנוכחי או להתחיל חדש
שומרת את הסכום המקסימלי ואת תחילת וסיום התת־מערך
*/


//תשובה 3
static LinkedList<int> func3(LinkedList<int> list)
{
    if (list.Count == 0) return new LinkedList<int>();
    List<LinkedListNode<int>> nodes = new List<LinkedListNode<int>>();
    LinkedListNode<int> current = list.First;
    while (current != null)
    {
        nodes.Add(current);
        current = current.Next;
    }
    int n = nodes.Count;
    int[] dp = new int[n];
    for (int i = 0; i < n; i++)
        dp[i] = 1;
    for (int i = 1; i < n; i++)
    {
        for (int j = 0; j < i; j++)
        {
            if (nodes[j].Value <= nodes[i].Value)
                dp[i] = Math.Max(dp[i], dp[j] + 1);
        }
    }

    int maxLength = 0;
    int maxIndex = 0;
    for (int i = 0; i < n; i++)
    {
        if (dp[i] >= maxLength)
        {
            maxLength = dp[i];
            maxIndex = i;
        }
    }

    LinkedList<int> result = new LinkedList<int>();
    int length = maxLength;
    int lastValue = int.MaxValue;

    for (int i = maxIndex; i >= 0; i--)
    {
        if (dp[i] == length && nodes[i].Value <= lastValue)
        {
            result.AddFirst(nodes[i].Value);
            lastValue = nodes[i].Value;
            length--;
        }
    }
    return result;
}

/*
חישבתי תת־רצף לא יורד ארוך ביותר בעזרת תכנון דינאמי
dp[i] שומר את אורך הרצף שמסתיים באינדקס i
בסוף שחזרתי את הרצף מהסוף להתחלה
*/


//תשובה 4
static int func4(int[] arr, int X)
{
    int count = 0;
    int tempSum = 0;
    Dictionary<int, int> map = new Dictionary<int, int>();
    map[0] = 1;

    for (int i = 0; i < arr.Length; i++)
    {
        tempSum += arr[i];

        if (map.ContainsKey(tempSum - X))
            count += map[tempSum - X];
        if (map.ContainsKey(tempSum))
            map[tempSum]++;
        else
            map[tempSum] = 1;
    }

    return count;
}

/*
השתמשתי בטבלת גיבוב
בכל צעד בדקתי כמה סכומים קודמים מאפשרים להגיע ל X 
כל התאמה מייצגת תת־מערך שסכומו X
*/


//תשובה 5
static int func5(int N, int S, int T)
{
    return Math.Max(N - S, N - T) + 1;
}

/*
חישבתי את המקרה הגרוע ביותר
אני מניחה שבוחרים קודם את כל האפשרויות הלא רצויות
מוסיפה 1 כדי להבטיח הצלחה בוודאות
*/


//תשובה 2
public class Question2
{
    private Dictionary<int, int> values = new Dictionary<int, int>();
    private Dictionary<int, int> times = new Dictionary<int, int>();
    private int globalValue;
    private int globalTime = -1;
    private int count = 0;

    public void Set(int key, int val)
    {
        count++;
        values[key] = val;
        times[key] = count;
    }
    public void SetAll(int val)
    {
        count++;
        globalValue = val;
        globalTime = count;
    }
    public int Get(int key)
    {
        if (times.ContainsKey(key))
        {
            long localTime = times[key];
            if (localTime > globalTime)
            {
                return values[key];
            }
        }

        return globalValue;
    }
}

/*
שומרת זמן עדכון ל setAll
שומרת זמן עדכון לכל מפתח ומונה כללי 
ב-Get משווה זמנים ומחליטה איזה ערך להחזיר
כל הפעולות בזמן O(1)
*/