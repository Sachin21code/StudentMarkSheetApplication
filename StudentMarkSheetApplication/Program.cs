namespace StudentMarkSheetApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter your RollNo: ");
            string roll = Console.ReadLine();
            Console.WriteLine("Enter your Class: ");
            string standard = Console.ReadLine();
            Console.WriteLine("Enter Compile Design Marks: ");
            int cd = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Internet of Things Marks: ");
            int iot = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Machine Learning Marks: ");
            int ml = int.Parse(Console.ReadLine());
            Console.WriteLine("Deep Learning: ");
            int dl = int.Parse(Console.ReadLine());
            Console.WriteLine("Communication Skills Marks: ");
            int cs = int.Parse(Console.ReadLine());


            int obt = cd + iot + ml + dl + cs;
            int per = obt * 100 / 500;

            Console.WriteLine("---------------Marksheet---------------");
            Console.WriteLine("Your Name : {0}",name);
            Console.WriteLine("Your RollNo : {0}",roll);
            Console.WriteLine("Your Class : {0}",standard);
            Console.WriteLine("Obtained Marks : {0}",obt);
            Console.WriteLine("Percentage : {0}",per);

            if(per>=91)
            {
                Console.WriteLine("Grade: EX");
            }
            else if(per>=81)
            {
                Console.WriteLine("Grade: AA");
            }
            else if (per >= 71)
            {
                Console.WriteLine("Grade: BB");
            }
            else if (per >= 61)
            {
                Console.WriteLine("Grade: CC");
            }
            else if (per >= 51)
            {
                Console.WriteLine("Grade: DD");
            }
            else if (per >= 40)
            {
                Console.WriteLine("Grade: EE");
            }
            else
            {
                Console.WriteLine("Grade: FF(Fail)");
            }


            if (per >= 91)
            {
                Console.WriteLine("Remarks: Excellent");
            }
            else if (per >= 81)
            {
                Console.WriteLine("Remarks: Very Good");
            }
            else if (per >= 71)
            {
                Console.WriteLine("Remarks: Good");
            }
            else if (per >= 61)
            {
                Console.WriteLine("Remarks: Average");
            }
            else if (per >= 51)
            {
                Console.WriteLine("Remarks: Fair");
            }
            else if (per >= 40)
            {
                Console.WriteLine("Remarks: Poor");
            }
            else
            {
                Console.WriteLine("Remarks: Bring your parents tomorrow.");
            }

            //cd + iot + ml + dl + cs;
            int supply = 0;
            if(cd<40)
            {
                //supply++;
                Console.WriteLine("you have supply in Compile Design Subject.");
            }
            if (iot < 40)
            {
                //supply++;
                Console.WriteLine("you have supply in Internet of Things Subject.");
            }
            if (ml < 40)
            {
                //supply++;
                Console.WriteLine("you have supply in Machine Learning Subject.");
            }
            if (dl < 40)
            {
                //supply++;
                Console.WriteLine("you have supply in Deep Learning Subject.");
            }
            if (cs < 40)
            {
                //supply++;
                Console.WriteLine("you have supply in Communication Skills Subject.");
            }
            //Console.WriteLine("you are failed in {0} subjects",supply);

            Console.ReadLine();
        }
    }
}
