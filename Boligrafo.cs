namespace Bolígrafo
{
    internal class Boligrafo
    {
        //atributos
        int CapacidadDeTintaMaxima;
        string GrosorDePunta;
        string Color;
        int CantidadDetinta;

        //constructor
        public Boligrafo(string color, string grosor)
        {
            CapacidadDeTintaMaxima = 100;
            CantidadDetinta = 80;
            this.Color = color;
            GrosorDePunta = grosor;

        }
        public string Escribir(string texto)
        {
            int cantidadCaracteres = texto.Length;
            int tintaGastada;

            if (GrosorDePunta == "Fino")
            {
                tintaGastada = cantidadCaracteres;
            }
            else
            {
                tintaGastada = cantidadCaracteres * 2;
            }

            if (CantidadDetinta >= tintaGastada)
            {
                CantidadDetinta = CantidadDetinta - tintaGastada;
                return texto;
            }
            else
            {
                return "No alcanza la tinta";
            }
        }
        public string Recargar(int cantidad)
        {
            int tintaTotal = CantidadDetinta + cantidad;

            if (tintaTotal <= CapacidadDeTintaMaxima)
            {
                CantidadDetinta = tintaTotal;
                return "Lapicera recargada";
            }
            else
            {
                int sobrante = tintaTotal - CapacidadDeTintaMaxima;
                CantidadDetinta = CapacidadDeTintaMaxima;
                return "Se recargó la lapicera y sobró " + sobrante + " cantidad de tinta.";
            }
        }
    }
}
