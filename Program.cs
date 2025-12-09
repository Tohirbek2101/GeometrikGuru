double natija=0,tanlov=0;
do
{
    Console.WriteLine("Assalomu alaykum ushbu dastur bir nechta geometrik shakllarning yuzalarini hisoblashga yordam beradi");
    Console.WriteLine("1. Aylana yuzini hisoblash");
    Console.WriteLine("2. To'g'ri to'rtburchak yuzini hisoblash");
    Console.WriteLine("3. Kvadrat yuzini hisoblash");
    Console.WriteLine("4. Uchburchak yuzini hisoblash");
    Console.Write("Yuzi hisoblanadigan shakl raqamini kiriting: ");
    int n=Convert.ToInt32(Console.ReadLine());
    if(n==1)
    {
        Console.Write("Aylana radiusini kiriting: ");
        double radius=Convert.ToDouble(Console.ReadLine());
        natija=Math.PI*radius*radius;
    }
    else
    {
        if(n==2)
        {
            Console.Write("To'g'ri to'rtburchak uzunligini kiriting: ");
            double weight=Convert.ToDouble(Console.ReadLine());
            Console.Write("To'g'ri to'rtburchak balandligini kiriting: ");
            double height=Convert.ToDouble(Console.ReadLine());
            natija=weight*height;
        }
        else
        {
            if(n==3)
            {
                Console.Write("Kvadrat tomonining uzunligini kiriting: ");
                double kvtomon=Convert.ToDouble(Console.ReadLine());
                natija=kvtomon*kvtomon;
            }
            else
            {
                if(n==4)
                {
                    Console.Write("Uchburchakning birinchi tomonini uzunligini kiriting: ");
                    double a=Convert.ToDouble(Console.ReadLine());
                    Console.Write("Uchburchakning ikkinchi tomonini uzunligini kiriting: ");
                    double b=Convert.ToDouble(Console.ReadLine());
                    Console.Write("Uchburchakning uchinchi tomonini uzunligini kiriting: ");
                    double c=Convert.ToDouble(Console.ReadLine());
                    if(a+b>c && a+c>b && b+c>a)
                    {
                        double p=(a+b+c)/2;
                        natija=Math.Sqrt(p*(p-a)*(p-b)*(p-c));
                    }
                    else
                    {
                        Console.WriteLine("Siz mumkin bo'lmagan raqamlarni kiritdingiz!");
                        Console.WriteLine("Eslatma! UChburchak tengsizligiga ko'ra istalgan ikkita tomon yig'indisi uchinchi tomondan katta bo'lishi shart");

                    }
                }
                else
                {
                    Console.WriteLine("Mavjud bo'lmagan raqamni kiritdingiz!");
                }
            }
        }
    }
    Console.WriteLine("Natija: {0}",natija);
    Console.Write("Dasturni qaytada ishga tushurish uchun 1 raqamini kiriting.");
    tanlov=Convert.ToInt32(Console.ReadLine());
} while(tanlov==1);