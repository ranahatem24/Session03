namespace Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Implicit Conversions
            #region Example 01
            //byte Value = 255;
            //short S_Value = Value;//Implicitly
            //long L_Value = S_Value;
            //Console.WriteLine(Value);
            //Console.WriteLine(S_Value);
            //Console.WriteLine(L_Value);
            #endregion
            #region Example 02
            //char Value = 'R';// 2 Byte
            //int X = Value;//4Byte => Char => Int (Get ASCII Value)
            //Console.WriteLine(X);
            #endregion
            #region Example 03
            //long X = 100000000000;
            //float Y = X;
            //Console.WriteLine($"X={X}");
            //Console.WriteLine($"Y= {Y}");
            #endregion
            #endregion
            #region Explicit Conversions 
            #region Example 01
            //double Number = 123.456;
            //int X = (int)Number;
            //Console.WriteLine($"X={X}");

            //int X = 350;
            //byte Y =(byte) X;
            //Console.WriteLine(Y);//94
            //checked
            //{
            //    int X = 350;
            //    byte Y = (byte)X;
            //   unchecked
            //    {
            //        Console.WriteLine(Y);
            //    }
            //}


            #endregion
            #region Example 02
            ////object X = 123;
            //object X = "123";
            //// Console.WriteLine(X.GetType().Name);
            //int Number = (int)X;
            //Console.WriteLine(Number+1);
            #endregion
            #region Example 03
            //float X = 100.99f;
            //int Y = (int)X;//100
            //---------------
            //int X = 66;
            //char Y = (char)X;
            //Console.WriteLine(Y);
            #endregion
            #endregion
            #region Convert Class
            #region Example 01
            // string To Numeric
            //string Number = "123";
            //int X = Convert.ToInt32(Number);
            //double Y = Convert.ToDouble(Number);
            //----------------------
            //Numeric To String
            //int Number = 123;
            //string StrNumber = Convert.ToString(Number);
            //Console.WriteLine(StrNumber);//"123" 
            #endregion
            #region Example 02
            //double X1 = 10.6;
            //double X2 = 10.4;
            //int Y1 = Convert.ToInt32(X1);
            //Console.WriteLine($"Y1={Y1}");//11
            //int Y2 = Convert.ToInt32(X2);
            //Console.WriteLine($"Y2={Y2}");//10

            #endregion
            #region Example 03
            ////Boolean Conversions
            //Console.WriteLine($"Convert.ToInt32(true)= {Convert.ToInt32(true)}");
            //Console.WriteLine($"Convert.ToInt32(false)= {Convert.ToInt32(false)}");
            //Console.WriteLine($"Convert.ToBoolean(0)= {Convert.ToBoolean(0)}");
            //Console.WriteLine($"Convert.ToBoolean(1)= {Convert.ToBoolean(1)}");
            #endregion
            #region Example 04
            ////string Number = default;//null
            //string Number = "Route";
            //int X = Convert.ToInt32(Number);
            //Console.WriteLine(X);
            #endregion
            #endregion
            #region Parse() vs TryParse()
            #region Example 01
            //string Number = "123";
            //int X = int.Parse(Number);
            //Console.WriteLine(X);//123
            //------------------------
            // string Number = "Route";
            //string Number = null;
            ////int X = int.Parse(Number);
            //bool Result = int.TryParse(Number,out int X);
            //Console.WriteLine($"Is Parsed:{Result}");
            //Console.WriteLine(X); 
            #endregion
            #region Example 02
            //User=> Input
            //Input  As string
            //Number => Valid Number 
            //Not Number => Invalid Number
            //Console.WriteLine("Please Enter Your Number:");
            //string UserInput = Console.ReadLine();
            //bool IsParsed = int.TryParse(UserInput, out int Number);
            //if(IsParsed)
            //{
            //    Console.WriteLine($"Valid Number:{Number}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid Number");
            //}
            #endregion
            #endregion
            #region To String()
            #region Example 01
            ////Basic To String()
            //int Value = 10;
            //Console.WriteLine(Value+10);
            //Console.WriteLine(Value.ToString()+10);//"10" => 10 10
            #endregion
            #region Example 02
            //DateTime Date = DateTime.Now;
            //Console.WriteLine(Date.ToString());
            //Console.WriteLine(Date.ToString("d"));//Short Date
            //Console.WriteLine(Date.ToString("D"));//Long Date
            //Console.WriteLine(Date.ToString("t"));//Short Time
            //Console.WriteLine(Date.ToString("T"));// Long Time
            //Console.WriteLine(Date.ToString("dd-MM-yyyy"));
            #endregion
            #region Example 03
            //int Number01 = 123456789;
            ////Console.WriteLine(Number01.ToString("N0"));
            //Console.WriteLine($"{Number01:N0}");
            //Console.WriteLine($"{Number01:C}");
            //Console.WriteLine($"{Number01:X}");
            //int X = 123456;
            //Console.WriteLine($"{X:D5}");
            //int Number01 = 12345;
            //int Number02 = 123;
            //int Number03 = 12;
            //int Number04 = 1;
            //Console.WriteLine($"{Number01:D5}");
            //Console.WriteLine($"{Number02:D5}");
            //Console.WriteLine($"{Number03:D5}");
            //Console.WriteLine($"{Number04:D5}");
            #endregion
            #region Example 04
            //Person P01 = new Person() { Id = 10, Name = "Sara" };
            //Console.WriteLine(P01);
            #endregion
            #endregion
            #region Boxing Vs UnBoxing
            //int Number = 1234;
            //object BoxedValue = Number;//Boxing

            //////int Y =(int) BoxedValue;// UnBoxing
            //long Y = (long)(int)BoxedValue;
            ////Console.WriteLine(Y);

            #endregion
            #region Nullable Value Types
            #region Example 01
            //int Number01 = 10;
            ////Number01 = null;// Invalid
            //int? Number02 = 10;
            //Number02 = null;//Valid
            //Console.WriteLine(Number02.HasValue);
            #endregion
            #region Example 02
            //int? Num = null;
            //if(Num!= null)

            //    Console.WriteLine(Num);
            //else
            //    Console.WriteLine(0);

            //--------------
            //if(Num.HasValue)

            //   Console.WriteLine(Num.Value);
            //else
            //   Console.WriteLine(0);
            //----------------------
            //Console.WriteLine(Num.GetValueOrDefault(100));


            #endregion
            #region Example 03
            //int X = 10;// Allow Only Values
            //int? Y = X;// Allow Values+ Allow Null (Implicitly Cast From Int To int?)

            //int? A = 10;
            //int B = (int)A;



            #endregion
            #endregion
            #region Nullable Reference Types
            #region Example 01
            //            string Name01 = null;
            //            //Console.WriteLine(Name01);
            //#nullable disable
            //            string Name02 = null;
            //            //Console.WriteLine(Name02);
            //#nullable enable
            //            string Name03 = null;
            //            Console.WriteLine(Name01.Length);
            //            Console.WriteLine(Name02.Length);

            #endregion
            #region Example 02
            //string Name01 = null;
            //string? Name02 = Name01;
            ////---------------
            //string? Title01 = null;
            //string Title02 = Title01;
            //Console.WriteLine(Title02);
            #endregion
            #endregion
            #region Null-Conditional (Null-Propagation) Operator
            #region Example 01
            //Person? P01 = null;
            //string? Name;
            ////Name = P01.Name;
            //// if(P01!= null)
            ////{
            ////    Name = P01.Name;
            ////}
            ////else
            ////{
            ////    Name = null;
            ////}
            //Name = P01?.Name;
            //Console.WriteLine(Name==null?"Null":Name);

            #endregion
            #region Example 02
            //string? Text = null;
            //int? Len = Text?.Length;
            // Text?.Length=> Text Is Null => Null
            // Text?.Length=>Text Is Not Null => Length
            //int[]? Numers = null;
            //int FirstElement = Numers[0];
            //Console.WriteLine(FirstElement);
            #endregion
            #endregion
            #region Chaining Null-Conditional Operators
            //Company? Company01 = new Company()
            //{
            //    Department = new Department()
            //    {
            //        Manager = new Person()
            //        {
            //            Id = 10,
            //            Name = "Rana"
            //        }
            //    }
            //};
            //Company? Company01 = null;
            //Console.WriteLine(Company01?.Department?.Manager?.Name);
            #endregion
            #region Null-Coalescing Operators
            //string? Name01 = null;
            //string Name02 = "Rana";
            //string Result01 = Name01 ?? "NoName";
            //Console.WriteLine(Name01);//Null
            //Console.WriteLine(Result01);//No Name
            //string Result02 = Name02 ?? "NoName";
            //Console.WriteLine(Name02);
            //Console.WriteLine(Result02);
            //int? Number = null;
            //int Result = Number ?? 0;
            //Console.WriteLine(Result);
            //---------------------
            //string? First = null;
            //string? Second = null;
            //string Third = "Found";
            //string Result = First ?? Second ?? Third ?? "None";
            //Console.WriteLine(Result);
            //-----------------
            //string? Name01 = null;
            ////Name01 ??= "Hamda";
            ////Console.WriteLine(Name01);
            //string Result = Name01 ?? "Hamda";
            //Console.WriteLine(Name01);//Null
            //Console.WriteLine(Result);//Hamada

            #endregion
            #region Null-Forgiving Operator (!)
            //string UserName = GetName(1)!;
            //Console.WriteLine(UserName.Length);
            #endregion


        }
        public static  string? GetName(int Id)
        {
            if (Id > 1)
                return "Rana";
            else
                return null;
        }

    }
}
