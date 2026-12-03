Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine(" Chương trình đoán số ");
Random random = new Random();
int targetNumber = random.Next(100, 1000);
string targetString = targetNumber.ToString();
int attempt = 1, MAX_GUESS = 7;
string guess, feedback = "";
while (feedback != "+++" && attempt < MAX_GUESS)
{
    Console.Write("Lần đoán thứ {0}: ", attempt);
    guess = Console.ReadLine();
    if (guess == null   || guess.Length != 3 || !int.TryParse(guess, out int soDoan) || soDoan < 100 || soDoan > 999)
    {
        Console.WriteLine("Nhập một số có 3 chữ số.");
        continue;
    }    
    feedback = GetFeedback(targetString, guess);
    Console.WriteLine("Phản hồi từ máy tính: {0}", feedback);
    attempt++;
}

if (feedback == "+++")
    Console.WriteLine("Người chơi đã đoán đúng sau {0} lần đoán.", attempt - 1);
else
    Console.WriteLine("Người chơi thua cuộc. Số cần đoán là: {0}", targetNumber);

static string GetFeedback(string target, string guess)
{
    string feedback = "";
    for (int i = 0; i < target.Length; i++)
    {
        if (target[i] == guess[i])
            feedback += "+";
        else if (target.Contains(guess[i].ToString()))
            feedback += "?";
    }
    return feedback;
}
