static class WaitingTime
{
    // Условие: README.md, пункт 3.
    public static int LastFinish(List<int> arrivals, int length)
    {
        int time = 0;   // минута, когда преподаватель освободится

        foreach (int arrival in arrivals)
        {
            int start = Math.Max(time, arrival);   // ждём команду или преподавателя
            time = start + length;
        }

        return time;
    }

    // Условие: README.md, пункт 4.
    public static int LongestWait(List<int> arrivals, int length)
    {
        int time = 0;
        int longest = 0;

        foreach (int arrival in arrivals)
        {
            int start = Math.Max(time, arrival);
            longest = Math.Max(longest, start - arrival);   // сколько ждала эта команда
            time = start + length;
        }

        return longest;
    }
}