namespace Prodotti_Abbigliamento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> nomi = new List<string>();
            List<string> categorie = new List<string>();
            List<double> prezzi = new List<double>();
            List<bool> disponibilita = new List<bool>();
            string file = "prodotti_abbigliamento.csv";
            string [] LetturaF=File.ReadAllLines(file);
            for (int i = 0; i < LetturaF.Length; i++) 
            {
                string[] aSplit = LetturaF[i].Split(",");
                Console.WriteLine(aSplit[i]);
                nomi.Add(aSplit[1]);
                categorie.Add(aSplit[2]);
                prezzi.Add(Convert.ToDouble(aSplit[3]));
                disponibilita.Add(disponibilita[4]);
            }
        }
    }
}
