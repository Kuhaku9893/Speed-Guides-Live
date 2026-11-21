using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LiveSplit.SpeedGuidesLive;

public static class IOHelper
{
    private static int CountChar(string str, char c)
    {
        return str.Length - str.Replace(c.ToString(), "").Length;
    }
    private static bool CheckDoubleQuote(int lineCount, string str)
    {
        string delTwinDoubleQuote = str.Replace("\"\"", "");
        if (delTwinDoubleQuote.Contains("\""))
        {
            throw new FormatException($"Line: {lineCount}. The number of double quotes are incorrect.");
        }

        return true;
    }
    static string ChangeDoubleQuoteAndNewline(string s)
    {
        return s.Replace("\n", "\r\n")
                .Replace("\"\"", "\"");
    }
    private static IEnumerable<string[]> RecordAnalyser(Stream fs, char separator)
    {
        // 標準ライブラリの TextFieldParser は空白行に対応できないので不採用
        // すでに世の中には csv の便利なライブラリがあるけど、勉強のために自作する

        using StreamReader reader = new(fs);
        bool isInDoubleQuote = false;
        bool isContinuousLine = false;
        StringBuilder sb = new();
        List<string> fields = [];
        int lineCount = 0;
        while (!reader.EndOfStream)
        {
            string line = reader.ReadLine();
            lineCount++;

            string[] splitedLine = line.Split(separator);
            foreach (string tempField in splitedLine)
            {
                if (isInDoubleQuote)
                {
                    string separatorStr = isContinuousLine ? "" : separator.ToString();
                    isContinuousLine = false;
                    if (Regex.IsMatch(tempField, "\"$") && (CountChar(tempField, '\"') % 2 == 1))
                    {
                        // " で閉じる場合
                        string delEndQuote = Regex.Replace(tempField, "^(.*)\"$", "$1");
                        sb.Append(separatorStr + ChangeDoubleQuoteAndNewline(delEndQuote));
                        fields.Add(sb.ToString());
                        sb.Clear();

                        isInDoubleQuote = false;
                    }
                    else
                    {
                        // " をまだ閉じない場合
                        sb.Append(separatorStr + ChangeDoubleQuoteAndNewline(tempField));
                    }
                }
                else
                {
                    if (Regex.IsMatch(tempField, "^\".*\"$") && (CountChar(tempField, '\"') % 2 == 0))
                    {
                        // "" で囲まれている場合
                        string delStartEndQuote = Regex.Replace(tempField, "^\"(.*)\"$", "$1");
                        CheckDoubleQuote(lineCount, delStartEndQuote);

                        fields.Add(ChangeDoubleQuoteAndNewline(delStartEndQuote));
                    }
                    else if (Regex.IsMatch(tempField, "^\""))
                    {
                        // " で始まってまだ閉じていない場合
                        string delStartQuote = Regex.Replace(tempField, "^\"(.*)$", "$1");
                        CheckDoubleQuote(lineCount, delStartQuote);

                        sb.Append(ChangeDoubleQuoteAndNewline(delStartQuote));
                        isInDoubleQuote = true;
                    }
                    else
                    {
                        // " が関係していない場合
                        if (tempField.Contains("\""))
                        {
                            if (separator.Equals(','))
                            {
                                throw new FormatException($"Line: {lineCount}. It is not enclosed in double quotes.");
                            }
                        }

                        fields.Add(ChangeDoubleQuoteAndNewline(tempField));
                    }
                }
            }

            if (!isInDoubleQuote)
            {
                string[] returnValue = fields.ToArray();
                fields.Clear();
                yield return returnValue;
            }
            else
            {
                sb.AppendLine();
                isContinuousLine = true;
            }
        }

        if (isInDoubleQuote)
        {
            throw new FormatException("There is no closing double quote.");
        }
    }

    private static Stream StringToStream(string str)
    {
        byte[] b = Encoding.UTF8.GetBytes(str);
        return new MemoryStream(b);
    }

    public static IEnumerable<string[]> ReadTsvRecord(string tsv)
    {
        return RecordAnalyser(StringToStream(tsv), '\t');
    }
    public static IEnumerable<string[]> ReadTsvRecord(Stream fs)
    {
        return RecordAnalyser(fs, '\t');
    }

    public static IEnumerable<string[]> ReadCsvRecord(string csv)
    {
        return RecordAnalyser(StringToStream(csv), ',');
    }
    public static IEnumerable<string[]> ReadCsvRecord(Stream fs)
    {
        return RecordAnalyser(fs, ',');
    }

    public static string strToTsvField(string str)
    {
        // Excel でのセルのコピー、tsv 出力の挙動に合わせる
        Regex regex = new(@"\r?\n|\t|""");

        string doubleQuote = "";
        if (regex.IsMatch(str))
        {
            doubleQuote = "\"";
        }

        string replacedStr = str.Replace("\r\n", "\n")
                                .Replace("\"", "\"\"");
        return $"{doubleQuote}{replacedStr}{doubleQuote}";
    }
    public static string BuildTsvRecord(string name, string note)
    {
        if (name.Contains('\t'))
        {
            throw new FormatException("You have a split name with a tab in it and cannot export...\nPlease remove any tabs from your split names, and try again\nSplit Name: \"" + name + "\"");
        }

        return $"{strToTsvField(name)}\t{strToTsvField(note)}";
    }

    public static string strToCsvField(string str)
    {
        Regex regex = new(@"\r?\n|,|""");

        string doubleQuote = "";
        if (regex.IsMatch(str))
        {
            doubleQuote = "\"";
        }

        return $"{doubleQuote}{str.Replace("\"", "\"\"")}{doubleQuote}";
    }
    public static string BuildCsvRecord(string name, string note)
    {
        return $"{strToCsvField(name)},{strToCsvField(note)}";
    }
}
