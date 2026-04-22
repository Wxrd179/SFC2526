namespace OOPReeks1Oef1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Procedure variabelen
            List<Auto> autoLijst = new List<Auto>();    //Lijst van autos
            Auto[] autoMatrix  = new Auto[5];

            Random rnd = new Random(); //is ook een objectvariabelen

            for (int i = 1; i < 5; i++)
            {
                // 1 auto gemaakt
                Auto mijnAuto = new Auto();
                Console.WriteLine("Geef het type van auto (BMW, Audi)");
                mijnAuto.Type = Console.ReadLine();
                mijnAuto.Topsnelheid = rnd.Next(150, 250);

                //auto toevoegen aan Lijst
                autoLijst.Add(mijnAuto);

                // auto toevoegen aan de array
                autoMatrix[i-1] = mijnAuto;
            }

            //lijst of array uitschrijven
            Console.WriteLine("De auto's van de array:");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"auto {i+1}: {autoMatrix[i].Type} => {autoMatrix[i].Topsnelheid}");
            }

            //Lijst van list uitschrijven
            Console.WriteLine("De auto's van de lijst: ");
            foreach (Auto auto in autoLijst)
            {
                Console.WriteLine($"type {auto.Type} => {auto.Topsnelheid}");
            }
        }
    }
}
