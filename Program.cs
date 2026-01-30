namespace WantABevvyWinform
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();


            BevData.CoffeeBev.Add(new Coffee()
            {
                
                Name = "Aloha Blend",
                WeightInOZ = 12,
                Amount = 189,
                Brand = "Kona Coffee",
                BeanType = BeanType.Arabica,
                Price = 9.99,
                Roasttype = Roasttype.Medium,
            });



            BevData.CoffeeBev.Add(new Coffee()
            {
                Name = "Kona Moon",
                WeightInOZ = 16,
                Amount = 34,
                Brand = " Big Island Coffee Roasters",
                BeanType = BeanType.Arabica,
                Price = 5.99,
                Roasttype = Roasttype.Medium,
            });

            Application.Run(new BevView());



        }
    }
}