// BÀI THỰC HÀNH 1 - GAME TUNG XÚC XẮC (Khuyến nghị)
// =========================================================
// --- BỐI CẢNH & LUẬT CHƠI ---
// Lập trình một mini game tung xúc xắc cho trò chơi 2D trên điện thoại.
// - Người chơi bắt đầu với 100 xu.
// - Mỗi lượt:
//   1. Chọn số muốn cược (1 -> 6)
//   2. Nhập số tiền cược
//   3. Tung xúc xắc
// - Nếu đoán đúng: Nhận số tiền gấp 5 lần.
// - Nếu sai: Mất tiền cược.
// - Game kết thúc khi: Hết tiền HOẶC Người chơi chọn thoát.
//
// --- VÍ DỤ GIAO DIỆN ---
// ========================
//      DICE GAME
// ========================
// Coins: 100
// 1. Play
// 2. Exit
// Choose: 
//
// [Sau khi chọn Play]
// Choose a number (1-6): 4
// Bet: 20
// Rolling...
//
// [Kết quả - Nếu thắng]
// Dice = 4
// Congratulations! You win 100 coins!
//
// [Kết quả - Nếu thua]
// Dice = 2
// You lose 20 coins.
//
// --- YÊU CẦU KỸ THUẬT ---
// Các hàm bắt buộc:
// - ShowMenu()
// - PlayGame()
// - RollDice()
// - CheckResult()
// - ShowPlayerInfo()
//
// Kiến thức sử dụng:
// - while, if, Random, Hàm, Biến.
//
// --- NÂNG CAO ---
// - Lưu lịch sử 10 lần chơi bằng mảng.
// - Thống kê: Thắng, Thua, Tổng tiền thắng, Tổng tiền thua.
// - Nếu thắng 3 lần liên tiếp, thưởng thêm 50 xu.
int coin = 100;
int chuoiWin = 0;
int[] lichSuChoi = new int[10];
void ShowMenu()
{
    Console.WriteLine("DICE GAME");
    Console.WriteLine("1. Play");
    Console.WriteLine("2. Exit");
    Console.WriteLine("3. Check result");
    Console.WriteLine("4. Show player info");
    Console.WriteLine("Choose:");
}

void PlayGame(int index)
{
    Console.WriteLine("Chon so muon cuoc:");
    int number =  int.Parse(Console.ReadLine());
    Console.WriteLine("Chon so tien muon cuoc:");
    int tienCuoc =  int.Parse(Console.ReadLine());
    int randomNumber = RollDice();
    if (number == randomNumber)
    {
        coin += tienCuoc * 5;
        Console.WriteLine($"Ban da doan dung nhan duoc {tienCuoc*5} !");
        if (index < 10)
        {
            lichSuChoi[index] = tienCuoc * 5;
        }
        chuoiWin++;
        if (chuoiWin >= 3)
        {
            coin += 50;
            Console.WriteLine("Ban nhan duoc them 50 coins do thang lien tiep 3 tran");
            if (index < 10)
            {
                lichSuChoi[index] += 50;
            }
        }
    }
    else
    {
        coin -= tienCuoc;
        if (index < 10)
        {
            lichSuChoi[index] =  -tienCuoc;
        }
        Console.WriteLine($"Ban da doan sai mat tien cuoc {tienCuoc} !");
        chuoiWin = 0;
    }
}

int RollDice()
{
    Random rnd = new Random();
    int roll = rnd.Next(1, 7);
    return roll;
}

void ShowPlayerInfo()
{
    Console.WriteLine($"Ban hien co {coin} coin");
}

void CheckResult()
{
    int soTranWin = 0;
    int soTranLose = 0;
    for (int i = 0; i < 10; i++)
    {
        if (lichSuChoi[i] > 0)
        {
            Console.WriteLine($"Tran thu {i+1}, ban da thang {lichSuChoi[i]} coins");
            soTranWin++;
        }
        else if (lichSuChoi[i] < 0)
        {
            Console.WriteLine($"Tran thu {i+1}, ban da thua mat {Math.Abs(lichSuChoi[i])} coins");
            soTranLose++;
        }
    }
    Console.WriteLine("So tran thang la:"+soTranWin);
    Console.WriteLine("So tran thua la:"+soTranLose);
}
int index = 0;
do
{
    ShowMenu();
    string userInput = Console.ReadLine();
    if (userInput == "1")
    {
        PlayGame(index);
        index++;
        if (coin <= 0)
        {
            Console.WriteLine("Ban da het tien!");
            break;
        }
    }
    else if (userInput == "2")
    {
        break;
    }
    else if (userInput == "3")
    {
        CheckResult();
    }
    else if (userInput == "4")
    {
        ShowPlayerInfo();
    }
    else
    {
        Console.WriteLine("Invalid input");
    }
} while (true);
// =========================================================
// BÀI THỰC HÀNH 2 - GAME BẦU CUA MINI
// --- LUẬT CHƠI ---
// Có 6 linh vật: 1. Bầu, 2. Cua, 3. Tôm, 4. Cá, 5. Nai, 6. Gà
// - Người chơi bắt đầu với 200 xu.
// - Mỗi lượt chọn:
//   1. Con muốn cược (VD: 1. Bầu)
//   2. Tiền cược (VD: 50)
// - Hệ thống lắc 3 viên xúc xắc.
// - Người chơi nhận tiền dựa theo số lần xuất hiện của linh vật:
//   (VD: Cược 50, ra 2 Bầu -> Nhận: 50 x 2 = 100)
// - Nếu linh vật không xuất hiện: Mất tiền cược (VD: Mất 50).
// BAU CUA
// Coins : 350
// 1. Play
// 2. History
// 3. Exit
// Choose:
//
// [Kết quả]
// Rolling...
// Dice 1 : Bầu
// Dice 2 : Cua
// Dice 3 : Bầu
// You win 100 coins.
// Các hàm bắt buộc:
// - ShowMenu()
// - PlayRound()
// - RollDice()
// - CountAnimal()
// - UpdateCoins()
// - ShowHistory()
int coin2 = 200;
int[] lichSuChoi2 = new int[10]; 
void ShowMenu2()
{
    Console.WriteLine("BAU CUA GAME");
    Console.WriteLine("1. Play");
    Console.WriteLine("2. Exit");
    Console.WriteLine("3. History");
    Console.WriteLine("Choose:");
}
int RollDice2()
{
    Random rnd = new Random();
    int roll = rnd.Next(1, 7);
    if (roll == 1) Console.WriteLine("Dice:1. Bau");
    else if  (roll == 2) Console.WriteLine("Dice:2. Cua");
    else if  (roll == 3) Console.WriteLine("Dice:3. Tom");
    else if  (roll == 4) Console.WriteLine("Dice:4. Ca");
    else if  (roll == 5) Console.WriteLine("Dice:5. Nai");
    else if  (roll == 6) Console.WriteLine("Dice:6. Ga");
    return roll;
}

int CountAnimal(int number, int dice1, int dice2, int dice3)
{
    int count = 0;
    if (number == dice1) count++;
    if (number == dice2) count++;
    if (number == dice3) count++;
    return count;
}

void updateCoin(int soConChonDung, int tienCuoc, int index)
{
    if (soConChonDung >= 1)
    {
        coin2 += tienCuoc * soConChonDung;
        Console.WriteLine($"Ban da doan dung nhan duoc {tienCuoc*soConChonDung} !");
        if (index < 10)
        {
            lichSuChoi2[index] = tienCuoc * soConChonDung;
        }
    }
    else
    {
        coin2 -= tienCuoc;
        Console.WriteLine($"Ban da doan sai mat tien cuoc {tienCuoc} !");
        if (index < 10)
        {
            lichSuChoi2[index] = -tienCuoc;
        }
    }
}
void PlayRound(int index)
{
    Console.WriteLine("Chon linh vat muon cuoc: 1. Bau, 2. Cua, 3. Tom, 4. Ca, 5. Nai, 6. Ga:");
    int number =  int.Parse(Console.ReadLine());
    Console.WriteLine("Chon so tien muon cuoc:");
    int tienCuoc =  int.Parse(Console.ReadLine());
    int soConChonDung = 0;
    int rndNumber1 = RollDice2();
    int rndNumber2 = RollDice2();
    int rndNumber3 = RollDice2();
    soConChonDung = CountAnimal(number, rndNumber1,rndNumber2, rndNumber3);
    updateCoin(soConChonDung, tienCuoc, index);
}
void ShowHistory()
{
    int soTranWin = 0;
    int soTranLose = 0;
    for (int i = 0; i < 10; i++)
    {
        if (lichSuChoi2[i] > 0)
        {
            Console.WriteLine($"Tran thu {i+1}, ban da thang {lichSuChoi2[i]} coins");
            soTranWin++;
        }
        else if (lichSuChoi2[i] < 0)
        {
            Console.WriteLine($"Tran thu {i+1}, ban da thua mat {Math.Abs(lichSuChoi2[i])} coins");
            soTranLose++;
        }
    }
    Console.WriteLine("So tran thang la:"+soTranWin);
    Console.WriteLine("So tran thua la:"+soTranLose);
}
int index2 = 0;
do
{
    ShowMenu2();
    string userInput = Console.ReadLine();
    if (userInput == "1")
    {
        PlayRound(index2);
        index2++;
        if (coin2 <= 0)
        {
            Console.WriteLine("Ban da het tien!");
            break;
        }
    }
    else if (userInput == "2")
    {
        break;
    }
    else if (userInput == "3")
    {
        ShowHistory();
    }
    else
    {
        Console.WriteLine("Invalid input");
    }
} while (true);