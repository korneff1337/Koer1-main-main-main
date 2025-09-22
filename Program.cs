using System.Reflection.Metadata

namespace Ivan1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*   
               int käimasolevAasta = 2025;
               int olenNiiVana = 560;
               int tehteTulemus = käimasolevAasta + olenNiiVana;

              //float pikkus = 2.5f;

               string sõnum = "Teie vanus on: ";

              //bool miskion = false;

              //Console.WriteLine(sõnum+tehteTulemus);
            */

            //int liidetav1 = 0;
            //int liidetav2 = 0;
            //Console.WriteLine("Tere, palun sisesta esimene liidetav");
            //liidetav1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Tere, palun sisesta teine liidetav: ");
            //liidetav2 = int.Parse(Console.ReadLine());
            //int liitmine = liidetav1 + liidetav2;
            //Console.WriteLine($"Tehte tulemus: {liitmine}");
            ////Сonsole.WriteLine("Tehte tulemus: "+liitmine);

            //int lahutatav3 = 0;
            //int lahutatav4 = 0;
            //Console.WriteLine("Tere, palun sisesta esimene liidetav");
            //lahutatav3 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Tere, palun sisesta teine liidetav: ");
            //lahutatav4 = int.Parse(Console.ReadLine());
            //int lahutamine = lahutatav3 - lahutatav4;
            //Console.WriteLine($"Tehte tulemus: {lahutamine}");
            //Console.WriteLine("Tehte tulemus: " + lahutamine);


            //int arv1 = 0;
            //int arv2 = 0;
            //Console.WriteLine("Tere, palun sisesta esimene arv: ");
            //arv1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Tere, palun sisesta teine arv: ");
            //arv2 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Missugust tehet soovid teha? Kirjuta kas: + - / * ^");
            //string tehtetüüp = Console.ReadLine();
            //int tehe = 0;

            //if (tehtetüüp == "+"  /*tingimus siia*/)
            //{
            //    tehe = arv1 + arv2;
            //}

            //Console.WriteLine($"{tehtetüüp} Tehte tulemus: {tehe}");


            //if (tehtetüüp == "-" /*tingimus siia*/)
            //{
            //    tehe = arv1 - arv2;
            //}

            //Console.WriteLine($"{tehtetüüp} Tehte tulemus: {tehe}");


            //if (tehtetüüp == "*" /*tingimus siia*/)
            //{
            //    tehe = arv1 * arv2;
            //}

            //Console.WriteLine($"{tehtetüüp} Tehte tulemus: {tehe}");


            //if (tehtetüüp == "/"  /*tingimus siia*/)
            //{
            //    tehe = arv1 / arv2;
            //}

            //else if (tehtetüüp == "^" /* tingimus siia */)
            //{
            //    tehe == Math.Pow(arv1, arv2);
            //{

            //Console.WriteLine($"{tehtetüüp} Tehte tulemus: {tehe}");

            string lemmikpuuvili = "";
            string valik = "";
            bool lemmikjuurvili;
            Console.WriteLine("Kas sulle meeldivad puuviljad või juurviljad, puuviljad kui puuvili, juurviljad kui juurvili");
            valik = Console.ReadLine().ToString();


            if (valik == "puuviljad")
            {
                Console.WriteLine("Milline puuvili on sinu lemmik?");
                lemmikpuuvili = Console.ReadLine();

                if (lemmikpuuvili == "hapukapsa")
                {
                    Console.WriteLine("Hapukapsas on C-vitamiinirikas");
                }
                else if (lemmikpuuvili == "pirn")
                {
                    Console.WriteLine("Pirn ei ole juurvili");
                }
                else if (lemmikpuuvili == "kartul")
                {
                    Console.WriteLine("See ei kasva isegi mitte puu otsas");
                }
                else
                {
                    Console.WriteLine("Ei tunne seda puuvilja");

                    int a_kulg = 0;
                    int b_kulg = 0;
                    int c_kulg = 0;
                    int läbimõõt = 0;
                    string valik = "";
                    Console.WriteLine("Tere Kas teie tuba on kolmnurga, ristküliku või ringi kujuline?");
                    valik = Console.ReadLine().ToString();

                    if (valik == "kolmnurk")
                    {
                        Console.WriteLine("Palun sisesta oma toa esimene külg");
                        a_kulg = int.Parse(Console.ReadLine());

                        Console.WriteLine("Sisesta oma toa teine külg");
                        b_kulg = int.Parse(Console.ReadLine());

                        Console.WriteLine("Sisesta oma toa kolmas külg");
                        c_kulg = int.Parse(Console.ReadLine());

                        int kujund = (a_kulg + b_kulg + c_kulg) / 2;
                        Console.WriteLine($"Toa pindala on: {kujund}");
                    }



                    else if (valik == "ristkülik")
                    {
                        Console.WriteLine("Palun sisesta toa esimene külg");
                        a_kulg = int.Parse(Console.ReadLine());

                        Console.WriteLine("Sisesta oma toa teine külg");
                        b_kulg = int.Parse(Console.ReadLine());

                        int kujund2 = a_kulg * b_kulg;
                        Console.WriteLine($"Toa pindala on: {kujund2}");
                    }

                    else if (valik == "ring")
                    {
                        Console.WriteLine("Palun sisesta oma toa läbimõõt");
                        läbimõõt = int.Parse(Console.ReadLine());

                        int kujund3 = Math.PI * Math.Pow(läbimõõt / 2);
                        Console.WriteLine($"Toa pindala on: {kujund3}");
                    }
                    else
                    {
                        Console.WriteLine("Ei tunne seda kujundit");
                    }


                }
            }

        }


    }
}
