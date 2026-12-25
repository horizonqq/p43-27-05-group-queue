static class AttemptQueue
{
    // Условие: README.md, пункт 1.
    public static List<int> DefenseOrder(List<int> teams, List<int> failFirst)
    {
        Queue<int> queue = new Queue<int>(teams);          // копия очереди, teams не меняется
        HashSet<int> willFail = new HashSet<int>(failFirst); // копия, failFirst не меняется
        List<int> order = new List<int>();

        while (queue.Count > 0)
        {
            int team = queue.Dequeue();   // берём первую команду
            order.Add(team);              // записываем попытку

            if (willFail.Remove(team))    // true только в первый раз
                queue.Enqueue(team);      // встаёт в конец очереди
        }

        return order;
    }
}