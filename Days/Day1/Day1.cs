static class Day1
{
  private static int GetSmallest(Dictionary<int, int> dict) => dict.MinBy(x => x.Value).Key;
  private static int GetHighest(Dictionary<int, int> dict) => dict.MaxBy(x => x.Value).Key;
  private static readonly string[] fileLines = File.ReadAllLines("Days/Day1/input.txt");
  const int MAX_CANDIDATES = 3;
  public static int Part1()
  {

    var allIDs = new Dictionary<int, int>();
    var highestCandidates = new Dictionary<int, int>();
    foreach (var line in fileLines)
    {
      int id = int.Parse(line);
      allIDs.TryAdd(id, 0);
      allIDs[id]++;
      highestCandidates[id] = allIDs[id];
      if (highestCandidates.Count > MAX_CANDIDATES)
        highestCandidates.Remove(GetSmallest(highestCandidates));
    }
    int mul = 1;
    foreach (var num in highestCandidates)
      mul *= num.Key;

    return mul;
  }
  public static int Part2()
  {
    var allIDs = new Dictionary<int, int>();
    var lowestCandidates = new Dictionary<int, int>();

    foreach (var line in fileLines)
    {
      int id = int.Parse(line);
      allIDs.TryAdd(id, 0);
      allIDs[id]++;
    }

    foreach (var num in allIDs)
    {
      lowestCandidates[num.Key] = num.Value;
      if (lowestCandidates.Count > MAX_CANDIDATES)
        lowestCandidates.Remove(GetHighest(lowestCandidates));
    }
    int mul = 1;
    foreach (var num in lowestCandidates)
      mul *= num.Key;
    return mul;
  }
}
