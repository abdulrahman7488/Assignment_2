

//#region Q1
//double d = 9.99;
//int x = (int)d;
//Console.WriteLine(x);
//#endregion

//#region Q2
//int n = 5;
//double d2 = n / 2.0;
//Console.WriteLine(d2);
//#endregion


//#region Q3
//int age = int.Parse(Console.ReadLine());
//#endregion


//#region Q4
//string s = "12a";
//int x = int.Parse(s);
//Console.WriteLine(x);
//#endregion


//#region Q5
//string s = "12a";

//if (int.TryParse(s, out int x))
//    Console.WriteLine(x);
//else
//    Console.WriteLine("Invalid");
//#endregion


//#region Q6
//object o = 10;
//int a = (int)o;
//Console.WriteLine(a + 1);
//#endregion


//#region Q7
//object o = 10;
//long x = Convert.ToInt64(o);
//Console.WriteLine(x);
//#endregion


//#region Q8
//object o = 10;

//if (o is long x)
//    Console.WriteLine(x);
//else
//    Console.WriteLine(-1);
//#endregion


//#region Q9
//string? name = null;
//Console.WriteLine(name?.Length);
//#endregion


//#region Q10
//string? name2 = null;
//int length = name2?.Length ?? 0;
//Console.WriteLine(length);
//#endregion


//#region Q11
//string? s = null;
//int x = int.TryParse(s, out int r) ? r : 0;
//Console.WriteLine(x);
//#endregion


//#region Q12
//string? s = null;

//if (s != null)
//    Console.WriteLine(s.Length);
//else
//    Console.WriteLine("Null value");
//#endregion


//#region Q13
//string? s = null;
//int x = Convert.ToInt32(s);
//Console.WriteLine(x);
//#endregion


//#region Q14
//string? s = null;

//// A
//// int a = int.Parse(s); ❌ Exception

//// B
//int b = Convert.ToInt32(s);
//Console.WriteLine(b);
//#endregion


#region Q15
string? user = null;
Console.WriteLine(user?.ToUpper() ?? "Guest");
#endregion
