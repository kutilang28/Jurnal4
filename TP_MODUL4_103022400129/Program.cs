using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MODUL4_103022400129
{
    //public class KodePos
    //{
    //    public string getKodePos(string kelurahan)
    //    {
    //        switch (kelurahan)
    //        {
    //            case "Batununggal": return "40266";
    //            case "Kujangsari": return "40287";
    //            case "Mengger": return "40267";
    //            case "Wates": return "40256";
    //            case "Cijaura": return "40287";
    //            case "Jatisari": return "40286";
    //            case "Margasari": return "40286";
    //            case "Sekejati": return "40286";
    //            case "Kebonwaru": return "40272";
    //            case "Maleer": return "40274";
    //            default: return ".";
    //        }
    //    }
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        KodePos objKodePos = new KodePos();

    //        string kel = "Batununggal";
    //        Console.WriteLine($"Kelurahan: {kel}, Kode Pos: {objKodePos.getKodePos(kel)}");

    //        Console.WriteLine($"Kelurahan: Kujangsari, Kode Pos: {objKodePos.getKodePos("Kujangsari")}");
    //    }
    //}

    public class DoorMachine
    {
        public enum State { Terkunci, Terbuka };
        public State currentState;

        public DoorMachine()
        {
            currentState = State.Terkunci;
            Console.WriteLine("Pintu terkunci");
        }

        public void BukaPintu()
        {
            if (currentState == State.Terkunci)
            {
                currentState = State.Terbuka;
                Console.WriteLine("Pintu tidak terkunci");
            }
        }

        public void KunciPintu()
        {
            if (currentState == State.Terbuka)
            {
                currentState = State.Terkunci;
                Console.WriteLine("Pintu terkunci");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====Simulasi Door Machine====");
            DoorMachine pintu = new DoorMachine();

            pintu.BukaPintu();  
            pintu.KunciPintu();
        }
    }
}
