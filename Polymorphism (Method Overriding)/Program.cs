class Program
{
    static void Main()
    {
        Teacher t1 = new NepaliTeacher();
        Teacher t2 = new EnglishTeacher();

        t1.Teaching();
        t1.SalaryInfo();

        t2.Teaching();
        t2.SalaryInfo();
    }
}
