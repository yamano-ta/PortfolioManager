using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Loghelper;

namespace PortfolioManager.Services
{
    internal class PasswordService
    {
        public static string GenerateSecurePassword()
        {
            // Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // 各グループの文字定義
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";
            const string symbols = "!@#$%^&*()_+-=[]{}|;:,.<>?";
            const string allStr = lower + upper + digits + symbols;

            int length = RandomNumberGenerator.GetInt32(15, 21);
            var password = new char[length];

            // 必須の条件（大・小・数・記）から1文字ずつ選択
            string[] requiredSets = { lower, upper, digits, symbols };
            for (int i = 0; i < requiredSets.Length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(0, requiredSets[i].Length);
                password[i] = requiredSets[i][index];
            }

            // 残りの文字数をすべての文字リストからランダムに選択
            for (int i = requiredSets.Length; i < length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(0, allStr.Length);
                password[i] = allStr[index];
            }

            // 文字全体をシャッフル（Fisher-Yates法）
            for (int i = password.Length - 1; i > 0; i--)
            {
                // 0 から i までのインデックスを取得
                int j = RandomNumberGenerator.GetInt32(0, i + 1);

                // 文字を入れ替える
                char temp = password[i];
                password[i] = password[j];
                password[j] = temp;
            }

            return new string(password);
        }
    }
}
