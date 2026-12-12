var part2Add = 100000000000000;

//var seed = "abcde";
//var passwordStart = part2Add + 60;
//var passwordLength = 8;
var seed = "mjncshkq";
var passwordStart = part2Add + 1405;
var passwordLength = 16;

var chars = Enumerable.Range(passwordStart-1, passwordLength).Select(i => Finder.GetStartIndex(seed.Length, i)).Select(i => seed[i]);
Console.WriteLine(String.Concat(chars));
