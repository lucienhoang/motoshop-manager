using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.BLL
{
    public static class VietnameseMoney
    {
        private static readonly string[] Digits =
            ["không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín"];

        private static readonly (long Value, string Name)[] Units =
            [(1_000_000_000, "tỷ"), (1_000_000, "triệu"), (1_000, "nghìn")];

        public static string ToWords(decimal amount)
        {
            if (amount == 0) return "Không đồng";

            string text = Read((long)amount, false);
            return char.ToUpper(text[0]) + text[1..] + " đồng";
        }

        private static string Read(long number, bool full)
        {
            foreach (var (value, name) in Units)
            {
                if (number < value) continue;

                string text = Read(number / value, full) + " " + name;
                long rest = number % value;
                return rest == 0 ? text : text + " " + Read(rest, true);
            }
            return ReadGroup((int)number, full);
        }

        private static string ReadGroup(int number, bool full)
        {
            int hundred = number / 100, ten = number / 10 % 10, one = number % 10;
            var words = new List<string>();

            if (full || hundred > 0) words.Add(Digits[hundred] + " trăm");

            if (ten > 1) words.Add(Digits[ten] + " mươi");
            else if (ten == 1) words.Add("mười");
            else if (one > 0 && words.Count > 0) words.Add("linh");

            if (one == 1 && ten > 1) words.Add("mốt");
            else if (one == 5 && ten > 0) words.Add("lăm");
            else if (one > 0) words.Add(Digits[one]);

            return string.Join(" ", words);
        }

    }
}
