using System.Text;
using wc;

var calculateBytes = false;
var calculateLines = false;
var calculateWords = false;
var calculateChars = false;

List<string> fileNames = [];

foreach (var arg in args)
{
    var isOption = arg.StartsWith('-') && arg.Length >= 2;
    if (!isOption)
    {
        fileNames.Add(arg);
        continue;
    }
    
    foreach (var flag in arg.Skip(1))
    {
        switch (flag)
        {
            case 'c': calculateBytes = true; break;
            case 'l': calculateLines = true; break;
            case 'w': calculateWords = true; break;
            case 'm': calculateChars = true; break;
            default:
                Console.Error.WriteLine($"wc: invalid option -- '{flag}'");
                return;
        }
    }
}

if (!calculateBytes && !calculateWords && !calculateChars && !calculateLines)
{
    calculateLines = true;
    calculateWords = true;
    calculateBytes = true;
}

var totalCountInfo =  new CountInfo();

foreach (var fileName in fileNames.Where(fileName => fileName != "-"))
{
    try
    {
        using Stream stream = File.OpenRead(fileName);
        var countInfo = ComputeCountInfo(stream);
        totalCountInfo = totalCountInfo.Add(countInfo);
        PrintCountInfo(countInfo, fileName); 
    } catch (Exception ex)
    {
        Console.Error.WriteLine($"wc: {fileName}: {ex.Message}");
    }
    
}

if (fileNames.Count == 0 || fileNames.Contains("-"))
{
    using var stream = Console.OpenStandardInput();
    var countInfo = ComputeCountInfo(stream);
    totalCountInfo = totalCountInfo.Add(countInfo);
    PrintCountInfo(countInfo, null);
}

if (fileNames.Count > 1)
{
    PrintCountInfo(totalCountInfo, "total");
}

return;

CountInfo ComputeCountInfo(Stream stream)
{
    var byteCount = 0L;
    var lineCount = 0L;
    var wordCount = 0L;
    var charCount = 0L;
    
    var encoding = Encoding.Default;
    var byteBuffer = new byte[1048576];
    var charBuffer = new char[encoding.GetMaxCharCount(byteBuffer.Length)];

    var inWord = false;
    var decoder = encoding.GetDecoder();
    
    int bytesRead;
    while ((bytesRead = stream.Read(byteBuffer, 0, byteBuffer.Length)) > 0)
    {
        byteCount += bytesRead;
        var charsDecoded = decoder.GetChars(byteBuffer, 0, bytesRead, charBuffer, 0, false);
        for (var index = 0; index < charsDecoded; index++)
        {
            charCount++;
            var currentChar = charBuffer[index];
            
            if (currentChar is '\n')
            {
                lineCount++;
            }

            if (char.IsWhiteSpace(currentChar))
            {
                inWord = false;
            } else if (!inWord)
            {
                inWord = true;
                wordCount++;
            }
        }
    }

    return new CountInfo {ByteCount = byteCount, LineCount = lineCount, CharCount = charCount, WordCount = wordCount};
}

void PrintCountInfo(CountInfo countInfo, string? displayText)
{
    var stringBuilder = new StringBuilder();
    if (calculateLines) stringBuilder.Append($"{countInfo.LineCount, 9}");
    if (calculateWords) stringBuilder.Append($" {countInfo.WordCount, 9}");
    if (calculateChars) stringBuilder.Append($" {countInfo.CharCount, 9}");
    if (calculateBytes) stringBuilder.Append($" {countInfo.ByteCount, 9}");
    if (!string.IsNullOrEmpty(displayText)) stringBuilder.Append($" {displayText}");
    Console.WriteLine(stringBuilder.ToString());
}