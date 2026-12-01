var testdata = File.ReadAllLines("data.txt");
var numbers = testdata.Select(int.Parse).ToList();


var groups = numbers.GroupBy(v => v).Select(group => (group.Key, group.Count()));
var result1 = groups.OrderByDescending(group => group.Item2).Take(3).Aggregate(1, (product, group) => product * group.Key);
Console.WriteLine(result1);
var result2 = groups.OrderBy(group => group.Item2).Take(3).Aggregate(1, (product, group) => product * group.Key);
Console.WriteLine(result2);