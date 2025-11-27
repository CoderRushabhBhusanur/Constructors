namespace Constructors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Class1 obj;
            obj = new Class1();
            Console.WriteLine(obj.Prop1);
            Console.WriteLine(obj.Prop2);

            Console.WriteLine();

            Class1 obj2 = new Class1(10, 20);
            Console.WriteLine(obj2.Prop1);
            Console.WriteLine(obj2.Prop2);

            //used to remove reference: obj and obj2 is no longer referencing object of Class1
            obj = null;
            obj2 = null;
        }
    }
    public class Class1 
    {
        public Class1(int Prop1  =1, int Prop2 = 2)
        {
            this.Prop1 = Prop1;
            this.Prop2 = Prop2;
            Console.WriteLine("Cons called");
        }
        private int prop1;
        public int Prop1
        {
            set
            {
                if (value <= 100)
                    prop1 = value;
                else
                    Console.WriteLine("Invalid value");
            }
            get
            {
                return prop1;
            }
        }
        public int Prop2 { get; set; }

        //destructor is created here: get deleted automatically
        ~Class1()
        {
            Console.WriteLine("des called");
        }
    }

}
