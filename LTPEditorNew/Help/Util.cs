using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTPEditorNew
{
    public class Util
    {
        //public static Util util;
        public static string[] GetTrimmedSplitString(string line)
        {
            if (line.Contains('"'))
            {
                string[] array = line.Split(new char[]
                {
                    '"'
                });
                string text = array[0];
                string text2 = array[1];
                string text3 = array[2];
                line = string.Concat(new string[]
                {
                    text,
                    "\"",
                    text2.Replace(" ", "$"),
                    "\"",
                    text3
                });
            }
            string[] array2 = line.Replace(" ", "\t").Split(new char[]
            {
                '\t'
            });
            List<string> list = new List<string>();
            for (int i = 0; i < array2.Length; i++)
            {
                if (array2[i].Length != 0)
                {
                    list.Add(array2[i]);
                }
            }
            if (list.Count == 0)
            {
                return null;
            }

            for (int j = 0; j < list.Count; j++)
            {
                if (list[j] == "*")
                {
                    list[j] = "-1";
                }
            }

            string[] array3 = new string[list.Count];
            for (int j = 0; j < list.Count; j++)
            {
                array3[j] = list[j];
            }
            return array3;
        }
    }
}
