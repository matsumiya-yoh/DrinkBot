using System;

Console.WriteLine("--- 🍺 ドリンク注文Bot ---");

Console.Write("お名前を教えてください: ");
string? name = Console.ReadLine();

Console.Write("年齢を入力してください: ");
string? ageInput = Console.ReadLine();

if (int.TryParse(ageInput, out int age))
{
    // お酒かジュースか判定
    string drink = (age >= 20) ? "ビール" : "コーラ";
    double price = (age >= 20) ? 500 : 150;
    
    // 消費税計算 (10%)
    double taxRate = 1.1;
    double totalPrice = price * taxRate;

    Console.WriteLine($"\n{name}さん（{age}歳）ですね。");
    Console.WriteLine($"おすすめは【{drink}】です！");
    Console.WriteLine($"お会計は税込 {totalPrice} 円になります。");
}
else
{
    Console.WriteLine("⚠️ 年齢は数字で入れてくださいね！");
}