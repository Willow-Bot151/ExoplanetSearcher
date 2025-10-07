using System.Reflection;
using System.Text;
using System;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Net;

namespace ExoplanetSearcher
{
    public class Searcher
    {
        public bool Search(string readings)
        {
            return true;
        }
        public bool RecogNum(char character)
        {
            return char.IsNumber(character);
        }
        public bool RecogAlpha(char character)
        {
            return char.IsLetter((Convert.ToChar(character)));
        }
        public int ConvertAlphaToNumber(char character)
        {
            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            for (int i = 0; i < alphabet.Length; i++)
            {
                if (char.ToLower(character) == alphabet[i])
                {
                    return i + 10;
                }
            }
            return 0;
        }
        public List<int> ConvertStringToNumArray(string readings)
        {
            List<int> readingsNumArray = new List<int>();
            foreach (char character in readings)
            {
                if (RecogNum(character))
                {
                    readingsNumArray.Add(character - '0');
                }
                else if (RecogAlpha(character))
                {
                    int num = ConvertAlphaToNumber(character);
                    readingsNumArray.Add(num);
                }
                else
                {
                    continue;
                }
            }
            return readingsNumArray;
        }
        public int FindAverage(List<int> Numreadings)
        {
            double average = Numreadings.Average();
            return Convert.ToInt32(average);
        }
    }

}

