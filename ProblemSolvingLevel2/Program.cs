//See https://aka.ms/new-console-template for more information
#region General Methods
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

void WelcomeApp(string welcomeapp)
{
    Console.Clear();
    Console.WriteLine("*******************************");
    Console.WriteLine(welcomeapp);
    Console.WriteLine("*******************************");
}

void PrintMessage(string message)
{
    Console.WriteLine("-------------------------------");
    Console.WriteLine(message);
    Console.WriteLine("-------------------------------");
}

bool ReadDoubleNumber(string fieldname, out double number)
{
    PrintMessage($"Please enter {fieldname}");
    if (!double.TryParse(Console.ReadLine(), out number))
    {
        PrintMessage("Please enter a valid number");
        return false;
    }
    return true;
}

bool ReadIntegarNumber(string fieldname, out int number)
{
    PrintMessage($"please enter {fieldname}");
    if (!int.TryParse(Console.ReadLine(), out number))
    {
        PrintMessage("Please enter a valid number");
        return false;
    }
    return true;
}

bool ReadDecimalNumber(string fieldname, out decimal number)
{
    PrintMessage($"please enter {fieldname}");
    if (!decimal.TryParse(Console.ReadLine(), out number))
    {
        PrintMessage("Please enter a valid number");
        return false;
    }
    return true;
}

string ReadString(string fieldname)
{
    PrintMessage($"Please enter {fieldname}");
    return Console.ReadLine();
}

bool ReadChar(string fieldname, out char c)
{
    PrintMessage($"Please enter {fieldname}");
    if (char.TryParse(Console.ReadLine(), out c))
        return true;
    return false;
}

bool ReadQuestion(string fieldname, out string charachter)
{
    PrintMessage($"Please enter {fieldname} y=yes n=no");
    charachter = Console.ReadLine();
    if (charachter.Length > 1)
    {
        PrintMessage("Please enter a valid charachter");
        return false;
    }
    if (charachter != "y" && charachter != "n")
    {
        PrintMessage("Please enter a valid charachter");
        return false;
    }
    return true;
}

#endregion

#region App Methods 

#region Different Methods
void StoreSellProduct()
{
    WelcomeApp("Welcome to the store sell product app");
    double dBookCost = 24.99;
    double dElectronicCost = 149.95;
    double dClothesCost = 39.50;
    int nBooks = 0;
    if (!ReadIntegarNumber("Books Quntity", out nBooks))
        return;
    int nElectronics = 0;
    if (!ReadIntegarNumber("Electronics Quntity", out nElectronics))
        return;
    int nClothes = 0;
    if (!ReadIntegarNumber("Clothes Quntity", out nClothes))
        return;
    PrintMessage($"""
                 the total cost in each category is :
                 Books = {(double)dBookCost * nBooks}
                 Electronics = {(double)dElectronicCost * nElectronics}
                 Clothes = {(double)dClothesCost * nClothes}
                 the total cost = {((double)dBookCost * nBooks + (double)dElectronicCost * nElectronics + (double)dClothesCost * nClothes).ToString("0.00")}
                 """);
}

void CustomerWeekend()
{
    WelcomeApp("Welcome to Customer weekend app");
    int nMoreCustomers = 0;
    if (!ReadIntegarNumber("number of customers", out nMoreCustomers))
        return;
    PrintMessage($"the total weekend Customers = {(double)(nMoreCustomers * 0.1) + nMoreCustomers}");
}

void BuyOneGetHalf()
{
    WelcomeApp("Welcome to Buy one get half app");
    double dShirtPrice = 0;
    if (!ReadDoubleNumber("shirt price", out dShirtPrice))
        return;
    int nNumberOfShirts = 0;
    if (!ReadIntegarNumber("Number of shirts you want to buy", out nNumberOfShirts))
        return;
    double dBandlePrice = dShirtPrice + (dShirtPrice * 0.5);
    int nNumberOfBandles = nNumberOfShirts / 2;
    double dTotalPrice = 0;
    if (nNumberOfShirts % 2 == 0)
        dTotalPrice = dBandlePrice * nNumberOfBandles;
    else
        dTotalPrice = (dBandlePrice * nNumberOfBandles) + dShirtPrice;
    PrintMessage($"The total price is : {dTotalPrice.ToString("c")}");

}

bool IsPrime(int number)
{
    if (number <= 1)
    {
        PrintMessage("Please enter a valid number");
        return false;
    }
    for (int i = 2; i * i <= number; i++)
    {
        if (number % i == 0)
            return false;
    }
    return true;
}

void PrimeNumber()
{
    WelcomeApp("Welcome to Prime number app");
    int number = 0;
    if (!ReadIntegarNumber("the Number which you desired", out number))
        return;
    bool IsChecked = IsPrime(number);
    if (IsChecked)
        PrintMessage("This number is prime");
    else
        PrintMessage("This number is not prime");
}

void ConvertBinnaryToDecima()
{
    WelcomeApp("Welcome in Convert Binnary To Decima app");
    string sUserWord = ReadString("Binary number");
    int nBaseBinary = 0;
    double dDecimalNumber = 0;
    for (int i = sUserWord.Length - 1; i >= 0; i--)
    {
        if (sUserWord[i] == '1')
            dDecimalNumber += Math.Pow(2, nBaseBinary);
        nBaseBinary++;
    }
    PrintMessage($"the converted number from {sUserWord} = {dDecimalNumber}");
}

void FibonciSeries()
{
    WelcomeApp("Welcome to fabonci series app");
    int nMaxNumber = 0;
    if (!ReadIntegarNumber("the Max number which you wanted", out nMaxNumber))
        return;
    PrintMessage("Fabonici Series");
    int nFirstNumber = 0;
    int nSecondNumber = 1;
    Console.WriteLine($"{nFirstNumber} ");
    Console.WriteLine($"{nSecondNumber} ");
    int nNextNumber;
    for (int i = 2; i < nMaxNumber; i++)
    {
        nNextNumber = nFirstNumber + nSecondNumber;
        Console.WriteLine($"{nNextNumber} ");
        nFirstNumber = nSecondNumber;
        nSecondNumber = nNextNumber;
    }
}
#endregion

#region Arrays
int[] ReadArray(int lenght)
{
    int[] array = new int[lenght];
    PrintMessage("My Array  : ");
    for (int i = 0; i < array.Length; i++)
    {
        Console.WriteLine($"Please enter number {i + 1}:");
        array[i] = int.Parse(Console.ReadLine());
    }
    return array;
}

int[,] Read2DArray(int raws, int columns)
{
    int[,] array = new int[raws, columns];
    for (int i = 0; i < raws; i++)
    {
        PrintMessage($"row number {i + 1}");
        for (int j = 0; j < columns; j++)
        {
            Console.WriteLine($"Please enter number {j + 1}:");
            array[i, j] = int.Parse(Console.ReadLine());
        }
    }
    return array;
}

void CopyArray()
{
    WelcomeApp("Welcome to copy array app");
    int[] nums = new int[5];
    for (int i = 0; i < nums.Length; i++)
    {
        Console.WriteLine($"Please enter number {i + 1}:");
        nums[i] = int.Parse(Console.ReadLine());
    }
    int[] newNums = new int[5];
    for (int i = 0; i < newNums.Length; i++)
    {
        newNums[i] = nums[i];
        Console.WriteLine($"Copied value : {newNums[i]}");
    }
}

void CopyHalfOfArray()
{
    WelcomeApp("Welcome to copy half of array app");
    int[] nums = new int[8];
    for (int i = 0; i < nums.Length; i++)
    {
        Console.WriteLine($"Please enter number {i + 1}:");
        nums[i] = int.Parse(Console.ReadLine());
    }
    int newNumsLegnth = nums.Length / 2;
    int[] newNums = new int[newNumsLegnth];
    int nCount = 0;
    for (int i = nums.Length - 1; i >= nums.Length - newNumsLegnth; i--)
    {
        newNums[nCount] = nums[i];
        Console.WriteLine($"Copied value : {newNums[nCount]}");
        nCount++;
    }
}

void CopyHalfArrayFromMid()
{
    WelcomeApp("Welcome to copy half of array app");
    int[] nums = new int[8];
    for (int i = 0; i < nums.Length; i++)
    {
        Console.WriteLine($"Please enter number {i + 1}:");
        nums[i] = int.Parse(Console.ReadLine());
    }
    int newNumsLegnth = nums.Length / 2;
    int[] newNums = new int[newNumsLegnth];
    int nCount = 0;
    for (int i = nums.Length - newNumsLegnth; i <= nums.Length; i++)
    {
        newNums[nCount] = nums[i];
        Console.WriteLine($"Copied value : {newNums[nCount]}");
        nCount++;
    }
}

void CopyArrayFromStartAndEnd()
{
    WelcomeApp("Welcome to Copy array from start to end app");
    int[] nums = new int[8];
    for (int i = 0; i < nums.Length; i++)
    {
        Console.WriteLine($"Please enter number {i + 1}:");
        nums[i] = int.Parse(Console.ReadLine());
    }
    int nElement = 0;
    if (!ReadIntegarNumber("Elements number", out nElement))
        return;
    int[] newNums = new int[nElement + nElement];
    for (int i = 0; i < nElement; i++)
    {
        newNums[i] = nums[i];
        Console.WriteLine($"Copied value : {newNums[i]}");
    }
    int nCount = nElement;
    for (int i = nums.Length - nElement; i < nums.Length; i++)
    {
        newNums[nCount] = nums[i];
        Console.WriteLine($"Copied value : {newNums[nCount]}");
        nCount++;
    }
}

void Merge2Arrays()
{
    WelcomeApp("Welcome to Merge two arrays app");
    int nArrayOneLength = 0;
    if (!ReadIntegarNumber("Array 1 length ", out nArrayOneLength))
        return;
    int[] array1 = new int[nArrayOneLength];
    PrintMessage("My Array 1 : ");
    for (int i = 0; i < array1.Length; i++)
    {
        Console.WriteLine($"Please enter number {i + 1}:");
        array1[i] = int.Parse(Console.ReadLine());
    }
    //------------------------------------------------------
    int nArrayTwoLength = 0;
    if (!ReadIntegarNumber("Array 2 length ", out nArrayTwoLength))
        return;
    int[] array2 = new int[nArrayTwoLength];
    PrintMessage("My Array 2 : ");
    for (int i = 0; i < array2.Length; i++)
    {
        Console.WriteLine($"Please enter number {i + 1}:");
        array2[i] = int.Parse(Console.ReadLine());
    }
    Console.WriteLine("-------------------------------------------");
    //------------------------------------------------------
    PrintMessage("Merged Array : ");
    int[] result = new int[nArrayOneLength + nArrayTwoLength];
    for (int i = 0; i < array1.Length; i++)
    {
        result[i] = array1[i];
    }
    int nCount = nArrayOneLength;
    for (int i = 0; i < array2.Length; i++)
    {
        result[nCount] = array2[i];
        nCount++;
    }
    //------------------------------------------------------
    for (int i = 0; i < result.Length; i++)
    {
        Console.WriteLine(result[i]);
    }
}

void Merge2ArraysFromStartToEnd()
{
    //--------------------Read array 1------------------------ -
    WelcomeApp("Welcome to Merge two arrays from start to end app");
    int nArrayOneLength = 0;
    if (!ReadIntegarNumber("Array 1 length ", out nArrayOneLength))
        return;
    int[] array1 = ReadArray(nArrayOneLength);
    //--------------------Read array 2------------------------ -
    int nArrayTwoLength = 0;
    if (!ReadIntegarNumber("Array 2 length ", out nArrayTwoLength))
        return;
    int[] array2 = ReadArray(nArrayTwoLength);
    Console.WriteLine("-------------------------------------------");
    //--------------------Merged 2 arrays if user accepted------------------------ -
    int[] result = new int[nArrayOneLength + nArrayTwoLength];
    bool bIsChecked = true;
    string sCharachter = "";
    if (!ReadQuestion("if you want to begain array 1 from start and array 2 from end ", out sCharachter))
        return;
    Console.WriteLine("--------------------------");
    bIsChecked = (sCharachter == "y");
    if (bIsChecked)
    {

        for (int i = 0; i < array1.Length; i++)
        {
            result[i] = array1[i];
        }
        int nCount = nArrayOneLength;
        for (int i = array2.Length - 1; i >= 0; i--)
        {
            result[nCount] = array2[i];
            nCount++;
        }
    }
    //--------------------Merge 2 arrays if user refused----------------------------------
    else
    {
        for (int i = 0; i < array1.Length; i++)
        {
            result[i] = array1[i];
        }
        int nCount = nArrayOneLength;
        for (int i = 0; i < array2.Length; i++)
        {
            result[nCount] = array2[i];
            nCount++;
        }
    }
    //--------------------Print final Array----------------------------------
    PrintMessage("Merged Array : ");
    for (int i = 0; i < result.Length; i++)
    {
        Console.WriteLine(result[i]);
    }
}

bool IsFound(int item, int[] items)
{
    foreach (int item2 in items)
    {
        if (item2 == item) return true;
    }
    return false;
}

void FindDifference()
{
    WelcomeApp("Welcome to Find difference app");
    int nArrayOneLength = 0;
    if (!ReadIntegarNumber("Array 1 length ", out nArrayOneLength))
        return;
    int[] array1 = ReadArray(nArrayOneLength);
    //--------------------Read array 2-------------------------
    int nArrayTwoLength = 0;
    if (!ReadIntegarNumber("Array 2 length ", out nArrayTwoLength))
        return;
    int[] array2 = ReadArray(nArrayTwoLength);
    //--------------------------------------------------------------
    int[] result = new int[nArrayOneLength];
    for (int i = 0; i < nArrayOneLength; i++)
    {
        if (!IsFound(array1[i], array2))
            result[i] = array1[i];
    }
    //-----------------------------------------------
    foreach (int i in result)
    {
        Console.WriteLine(i);
    }
}

void UnionArray()
{
    WelcomeApp("Welcome to Union array app");
    int nArrayOneLength = 0;
    if (!ReadIntegarNumber("Array 1 length ", out nArrayOneLength))
        return;
    int[] array1 = ReadArray(nArrayOneLength);
    //--------------------Read array 2-------------------------
    int nArrayTwoLength = 0;
    if (!ReadIntegarNumber("Array 2 length ", out nArrayTwoLength))
        return;
    int[] array2 = ReadArray(nArrayTwoLength);
    //---------------------------------------------------------
    int[] result = new int[nArrayOneLength + nArrayTwoLength];
    for (int i = 0; i < nArrayOneLength; i++)
    {
        result[i] = array1[i];
    }
    int nCount = nArrayOneLength;
    foreach (int i in array2)
    {
        if (IsFound(i, result))
            continue;
        else
        {
            result[nCount] = i;
            nCount++;
        }
    }
    //-----------------------------------------------
    foreach (int i in result)
    {
        Console.WriteLine(i);
    }
}

void IntersectionArray()
{
    WelcomeApp("Welcome to Intersection array app");
    int nArrayOneLength = 0;
    if (!ReadIntegarNumber("Array 1 length ", out nArrayOneLength))
        return;
    int[] array1 = ReadArray(nArrayOneLength);
    //--------------------Read array 2-------------------------
    int nArrayTwoLength = 0;
    if (!ReadIntegarNumber("Array 2 length ", out nArrayTwoLength))
        return;
    int[] array2 = ReadArray(nArrayTwoLength);
    //---------------------------------------------------------
    int[] result = new int[nArrayOneLength];
    int nCount = 0;
    foreach (int i in array1)
    {
        if (!IsFound(i, array2))
            continue;
        result[nCount] = i;
        nCount++;
    }
    Console.WriteLine("----------------------------------------------");
    foreach (int i in result)
        Console.WriteLine(i);
}

bool IsAscendingOrder(int[] arr)
{
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i - 1] > arr[i])
            return false;
    }
    return true;
}

void AscendingArray()
{
    WelcomeApp("Welcome to Ascending array app");
    int nArrayOneLength = 0;
    if (!ReadIntegarNumber("Array length ", out nArrayOneLength))
        return;
    int[] array = ReadArray(nArrayOneLength);
    //------------------------------------------------------
    Console.WriteLine(IsAscendingOrder(array));
}

int[] ActualRemoveByIndex(int[] array, int index)
{
    for (int i = index; i < array.Length - 1; i++)
    {
        array[i] = array[i + 1];
    }
    array[array.Length - 1] = 0;
    return array;
}

int[] ActualRemoveByNumber(int[] array, int number)
{
    int[] result = new int[array.Length];
    int nCount = 0;
    foreach (int i in array)
    {
        if (i != number)
        {
            result[nCount] = i;
            nCount++;
        }
        else
            continue;
    }
    return result;
}

void RemoveElement()
{
    WelcomeApp("Welcome to remove element app");
    int nArrayOneLength = 0;
    if (!ReadIntegarNumber("Array length ", out nArrayOneLength))
        return;
    int[] array = ReadArray(nArrayOneLength);
    //------------------------------------------------------
    PrintMessage("your array before remove the element");
    foreach (int i in array)
        Console.WriteLine(i);
    //------------------------------------------------------
    int[] result = new int[nArrayOneLength];
    string sCharchter = "";
    if (!ReadQuestion("to remove by index \"y\" and to remove by number \"n\"", out sCharchter))
        return;
    if (sCharchter == "y")
    {
        int index = 0;
        if (!ReadIntegarNumber("the index of number which you wanted to remove", out index))
            return;
        result = ActualRemoveByIndex(array, index);
    }
    //------------------------------------------------------
    else
    {
        int number = 0;
        if (!ReadIntegarNumber("the number which you wanted to remove", out number))
            return;
        result = ActualRemoveByNumber(array, number);
    }
    PrintMessage("your array after remove the element");
    foreach (int i in result)
        Console.WriteLine(i);
}

int[] ActualAdd(int[] array, int index, int number)
{
    int[] result = new int[array.Length + 1];
    //{10 , 20 , 40} --> {10 , 20 , 30 , 40}
    for (int i = 0; i < array.Length; i++)
    {
        result[i] = array[i];
    }
    for (int i = result.Length - 1; i > index; i--)
    {
        result[i] = result[i - 1];
    }
    result[index] = number;
    return result;
}

void InsertToArray()
{
    WelcomeApp("Welcome to remove element app");
    int nArrayOneLength = 0;
    if (!ReadIntegarNumber("Array length ", out nArrayOneLength))
        return;
    int[] array = ReadArray(nArrayOneLength);
    //------------------------------------------------------
    PrintMessage("your array before addtion the element");
    foreach (int i in array)
        Console.WriteLine(i);
    //------------------------------------------------------
    int index = 0;
    if (!ReadIntegarNumber("the index of number which you wanted to add", out index))
        return;
    int number = 0;
    if (!ReadIntegarNumber("the number which you wanted to add", out number))
        return;
    int[] result = ActualAdd(array, index, number);
    foreach (int i in result)
        Console.WriteLine(i);

}

int[] ActualRotate(int[] array, int index)
{
    int[] result = new int[array.Length];
    int nCount = 0;
    for (int i = index; i < array.Length; i++)
    {
        result[nCount] = array[i];
        nCount++;
    }
    for (int i = 0; i < index; i++)
    {
        result[nCount] = array[i];
        nCount++;
    }
    return result;
}

void RotateArray()
{
    WelcomeApp("Welcome to rotate array app");
    int nArrayOneLength = 0;
    if (!ReadIntegarNumber("Array length ", out nArrayOneLength))
        return;
    int[] array = ReadArray(nArrayOneLength);
    //------------------------------------------------------
    PrintMessage("your array before rotation the elements");
    foreach (int i in array)
        Console.WriteLine(i);
    //------------------------------------------------------
    int index = 0;
    if (!ReadIntegarNumber("the index of start rotaion", out index))
        return;
    int[] result = ActualRotate(array, index);
    //------------------------------------------------------
    PrintMessage("your array after rotation the elements");
    foreach (int i in result)
        Console.WriteLine(i);
}

void Print2DArray()
{
    WelcomeApp("Welcome to print 2D array app");
    int nArrayRaws = 0;
    if (!ReadIntegarNumber("raws of array", out nArrayRaws))
        return;
    int nArrayColumns = 0;
    if (!ReadIntegarNumber("columns of array", out nArrayColumns))
        return;
    //-------------------------------------------------------------------------
    int[,] array = Read2DArray(nArrayRaws, nArrayColumns);
    //-------------------------------------------------------------------------
    PrintMessage("your array : ");
    for (int i = 0; i < nArrayRaws; i++)
    {
        for (int j = 0; j < nArrayColumns; j++)
        {
            Console.WriteLine(array[i, j]);
        }
    }
}

bool ActualSearchIn2DArray(int[,] array, int number)
{
    for (int i = 0; i < array.GetLength(0); i++)
    {
        for (int j = 0; j < array.GetLength(1); j++)
        {
            if (array[i, j] == number)
                return true;
        }
    }
    return false;
}

void SearchIn2DArray()
{
    WelcomeApp("Welcome to Search in 2D array app");
    int nArrayRaws = 0;
    if (!ReadIntegarNumber("raws of array", out nArrayRaws))
        return;
    int nArrayColumns = 0;
    if (!ReadIntegarNumber("columns of array", out nArrayColumns))
        return;
    //---------------------------------------------------------------------
    int[,] array = Read2DArray(nArrayRaws, nArrayColumns);
    //---------------------------------------------------------------------
    int number = 0;
    if (!ReadIntegarNumber("the number which you wanted to search", out number))
        return;
    bool bIsFound = ActualSearchIn2DArray(array, number);
    if (!bIsFound)
        PrintMessage("the number dose not exist");
    else
        PrintMessage("the number exist");

}

void ConvertTo1DArray()
{
    WelcomeApp("Welcome to Convert to 1D array app");
    int nArrayRaws = 0;
    if (!ReadIntegarNumber("raws of array", out nArrayRaws))
        return;
    int nArrayColumns = 0;
    if (!ReadIntegarNumber("columns of array", out nArrayColumns))
        return;
    //---------------------------------------------------------------------
    int[,] array = Read2DArray(nArrayRaws, nArrayColumns);
    //---------------------------------------------------------------------
    int[] result = new int[nArrayRaws * nArrayColumns];
    int nCount = 0;
    for (int i = 0; i < nArrayRaws; i++)
    {
        for (int j = 0; j < nArrayColumns; j++)
        {
            result[nCount] = array[i, j];
            nCount++;
        }
    }
    //---------------------------------------------------------------------
    PrintMessage("your array after conversion");
    foreach (int i in result)
        Console.WriteLine(i);
}


#endregion

#region String 
void ReverseString()
{
    WelcomeApp("Welcome to reverse string app");
    string sUserInput = ReadString("your word which you wanted to reverse");
    StringBuilder result = new StringBuilder();
    for (int i = sUserInput.Length - 1; i >= 0; i--)
    {
        result.Append(sUserInput[i]);
    }
    PrintMessage($"Reversed string is : {result.ToString()}");
}

bool IsVoiwel(char c)
{
    string sVoiwels = "aeiouAEIOU";
    foreach (char c2 in sVoiwels)
    {
        if (c2 == c)
            return true;
    }
    return false;
}

void CountVoiwelCharachters()
{
    WelcomeApp("Welcome to count voiwel chars app");
    string sUserInput = ReadString("your word which you wanted to reverse");
    int nCount = 0;
    for (int i = 0; i < sUserInput.Length; i++)
    {
        if (IsVoiwel(sUserInput[i]))
            nCount++;
    }
    PrintMessage($"the number of voiwel charachters = {nCount}");
}

string ActualReplace(string str, char replace, char wanted)
{
    StringBuilder result = new StringBuilder();
    foreach (char c in str)
    {
        if (c == replace)
            result.Append(wanted);
        else
            result.Append(c);
    }
    return result.ToString();
}

void ReplacChar()
{
    WelcomeApp("Welcome to Replace char app");
    string sUserInput = ReadString("your word which you wanted");
    char sReplaceChar;
    if (!ReadChar("your replace char", out sReplaceChar))
        return;
    char sWantedChar;
    if (!ReadChar("your wanted char", out sWantedChar))
        return;
    PrintMessage($"the word after replacement is : {ActualReplace(sUserInput, sReplaceChar, sWantedChar)}");
}

void ConcatonateTwoStrings()
{
    WelcomeApp("Welcome to Concatonate 2 strings app");
    string sUserInput1 = ReadString("the first word which you wanted");
    string sUserInput2 = ReadString("the second word which you wanted");
    StringBuilder sb = new StringBuilder();
    foreach (char c in sUserInput1)
    {
        sb.Append(c);
    }
    sb.Append(' ');
    foreach (char c in sUserInput2)
    {
        sb.Append(c);
    }
    PrintMessage($"your word after concatonation is : {sb.ToString()}");
}

void RemoveSpaces()
{
    WelcomeApp("Welcome to Remove spaces app");
    string sUserInput = ReadString("your word which you wanted");
    StringBuilder sb = new StringBuilder();
    for (int i = 0; i < sUserInput.Length; i++)
    {
        if (sUserInput[i] == ' ')
            continue;
        else
            sb.Append(sUserInput[i]);
    }
    PrintMessage($"your word after remove spaces is : {sb.ToString()}");
}

string ActualTrim(string str)
{
    StringBuilder sb = new StringBuilder();
    int nStartIndex = 0;
    int nEndIndex = 0;
    for (int i = 0; i < str.Length; i++)
    {
        if (str[i] >= 'a' && str[i] <= 'z')
        {
            nStartIndex = i;
            break;
        }
    }
    for (int i = str.Length - 1; i >= 0; i--)
    {
        if (str[i] >= 'a' && str[i] <= 'z')
        {
            nEndIndex = i;
            break;
        }
    }
    for (int i = nStartIndex; i <= nEndIndex; i++)
    {
        sb.Append(str[i]);
    }
    return sb.ToString();
}

void StringTrim()
{
    WelcomeApp("Welcome to string trim app");
    string sUserInput = ReadString("your word which you wanted").ToLower();
    int nStartIndex = 0;
    int nEndIndex = 0;
    string sOutput = ActualTrim(sUserInput);
    PrintMessage($"your word after trim is : {sOutput}");
}

string[] ActualConvert(string str)
{
    string sNewUserInput = ActualTrim(str);
    int nArrayLength = sNewUserInput.Length / 2;
    string[] words = new string[nArrayLength];
    StringBuilder sb = new StringBuilder();
    int nCount = 0;
    for (int i = 0; i < sNewUserInput.Length; i++)
    {
        if (sNewUserInput[i] == ' ')
        {
            words[nCount] = sb.ToString();
            nCount++;
            sb.Clear();
            continue;
        }
        sb.Append(sNewUserInput[i]);
    }
    words[nCount] = sb.ToString();
    sb.Clear();
    string[] newWords = new string[nCount + 1];
    for (int i = 0; i <= nCount; i++)
    {
        newWords[i] = words[i];
    }
    return newWords;
}

void ConvertStringToWords()
{
    WelcomeApp("Welcome to convert to words app");
    string sUserInput = ReadString("your word which you wanted").ToLower();
    string[] words = ActualConvert(sUserInput);
    PrintMessage("string after conversion is : ");
    foreach (string word in words)
    {
        Console.WriteLine(word);
    }
}

string ActualGetLongestWord(string str)
{
    string[] words = ActualConvert(str);
    int nMaxLength = 0;
    int nMaxIndex = 0;
    for (int i = 0; i < words.Length; i++)
    {
        if (words[i].Length > nMaxLength)
        {
            nMaxLength = words[i].Length;
            nMaxIndex = i;
        }
    }
    return words[nMaxIndex];
}

void GetTheLongestWord()
{
    // kerollous fathy fawzy
    WelcomeApp("Welcome to get the longest word app");
    string sUserInput = ReadString("your word which you wanted");
    string sOutput = ActualGetLongestWord(sUserInput);
    PrintMessage($"the longest word is : {sOutput}");
}

string ActualEncode(string str)
{
    StringBuilder sb = new StringBuilder();
    for (int i = 0; i < str.Length; i++)
    {
        if ((str[i] >= 'a' && str[i] < 'z') || (str[i] >= 'A' && str[i] < 'Z'))
        {
            sb.Append((char)(str[i] + 1));
        }
        else if (str[i] == 'z' || str[i] == 'Z')
        {
            sb.Append((char)(str[i] - 25));
        }
        else
            sb.Append(str[i]);
    }
    return sb.ToString();
}

void EncryptsStringUsingCaesarCipher()
{
    WelcomeApp("Welcome to encode string app");
    string sUserInput = ReadString("your word which you wanted");
    string sOutPut = ActualEncode(sUserInput);
    PrintMessage($"the Encrypted word is : {sOutPut}");
}

void DecodesStringEncodedWithACaesarCipher()
{
    WelcomeApp("Welcome to encode string app");
    string sUserInput = ReadString("your word which you wanted to encode");
    string sEncoded = ActualEncode(sUserInput);
    StringBuilder sb = new StringBuilder();
    PrintMessage($"the word before decode is : {sEncoded}");
    for (int i = 0; i < sEncoded.Length; i++)
    {
        if ((sEncoded[i] > 'a' && sEncoded[i] <= 'z') || (sEncoded[i] > 'A' && sEncoded[i] <= 'Z'))
        {
            sb.Append((char)(sEncoded[i] - 1));
        }
        else if (sEncoded[i] == 'a' || sEncoded[i] == 'A')
        {
            sb.Append((char)(sEncoded[i] + 25));
        }
        else
            sb.Append(sEncoded[i]);
    }
    PrintMessage($"the Decoded word is : {sb.ToString()}");
}
#endregion

#endregion

void MainProgram()
{
    bool bIsChecked = true;
    string sCharachter = "";
    while (bIsChecked)
    {
        WelcomeApp("Welcome in problem solving level 2");
        PrintMessage("Please enter your programe");
        PrintMessage($"""
        1 - Store Sell Product
        2 - Weekend Customers
        3 - Buy one get half
        4 - Prime Number
        5 - Convert Bainary to Decimal
        6 - Fabonci Series
        7 - Copy Array
        8 - Copy half of array
        9 - Copy half array from mid
        10 - Copy array from start to end
        11 - Merge 2 Arrays
        12 - Merge 2 Arrays From Start to End
        13 - Find a difference between 2 arrays
        14 - Union Array
        15 - Intersection Array
        16 - Ascending array
        17 - remove element
        18 - Add to Array
        19 - Rotate Array
        20 - Print 2D array
        21 - Search abiut number in 2d array
        22 - Convert to 1D array
        23 - Reverse string
        24 - Number of voiwel chars
        25 - replace char app
        26 - Concatonate 2 strings
        27 - Remove spaces from word
        28 - String trim
        29 - Convert string to words
        30 - Get the longest word
        31 - Encrypte the word
        32 - Decoded the word
        """);
        int nUserChoice = 0;
        if (!ReadIntegarNumber("your choice", out nUserChoice))
            return;
        SelectPrograme(nUserChoice);
        if (!ReadQuestion("to Continue", out sCharachter))
            return;
        bIsChecked = (sCharachter == "y");
    }
}
void SelectPrograme(int nUserChoice)
{
    switch (nUserChoice)
    {
        case 1:
            {
                StoreSellProduct();
                break;
            }
        case 2:
            {
                CustomerWeekend();
                break;
            }
        case 3:
            {
                BuyOneGetHalf();
                break;
            }
        case 4:
            {
                PrimeNumber();
                break;
            }
        case 5:
            {
                ConvertBinnaryToDecima();
                break;
            }
        case 6:
            {
                FibonciSeries();
                break;
            }
        case 7:
            {
                CopyArray();
                break;
            }
        case 8:
            {
                CopyHalfOfArray();
                break;
            }
        case 9:
            {
                CopyHalfArrayFromMid();
                break;
            }
        case 10:
            {
                CopyArrayFromStartAndEnd();
                break;
            }
        case 11:
            {
                Merge2Arrays();
                break;
            }
        case 12:
            {
                Merge2ArraysFromStartToEnd();
                break;
            }
        case 13:
            {
                FindDifference();
                break;
            }
        case 14:
            {
                UnionArray();
                break;
            }
        case 15:
            {
                IntersectionArray();
                break;
            }
        case 16:
            {
                AscendingArray();
                break;
            }
        case 17:
            {
                RemoveElement();
                break;
            }
        case 18:
            {
                InsertToArray();
                break;
            }
        case 19:
            {
                RotateArray();
                break;
            }
        case 20:
            {
                Print2DArray();
                break;
            }
        case 21:
            {
                SearchIn2DArray();
                break;
            }
        case 22:
            {
                ConvertTo1DArray();
                break;
            }
        case 23:
            {
                ReverseString();
                break;
            }
        case 24:
            {
                CountVoiwelCharachters();
                break;
            }
        case 25:
            {
                ReplacChar();
                break;
            }
        case 26:
            {
                ConcatonateTwoStrings();
                break;
            }
        case 27:
            {
                RemoveSpaces();
                break;
            }
        case 28:
            {
                StringTrim();
                break;
            }
        case 29:
            {
                ConvertStringToWords();
                break;
            }
        case 30:
            {
                GetTheLongestWord();
                break;
            }
        case 31:
            {
                EncryptsStringUsingCaesarCipher();
                break;
            }
        case 32:
            {
                DecodesStringEncodedWithACaesarCipher();
                break;
            }
        default:
            {
                PrintMessage("Please enter number between those numbers ");
                break;
            }
    }
}

MainProgram();


