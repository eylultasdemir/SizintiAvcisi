using SizintiAvcisi.Core.Dedektorler;
using SizintiAvcisi.Core.Modeller;
using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Tarama
{
    public class DosyaTarayici
    {
        private readonly List<Dedektor> dedektorler;

        private readonly string[] atlanacakKlasorler =
            { "bin", "obj", ".git", ".vs", "node_modules" };

        private readonly string[] taranacakUzantilar =
            { ".cs", ".py", ".js", ".json", ".txt", ".config", ".xml", ".yml", ".yaml", ".env", ".ini" };

        public DosyaTarayici(List<Dedektor> dedektorler)
        {
            this.dedektorler = dedektorler;
        }

        public List<Bulgu> Tara(string klasor)
        {
            List<Bulgu> bulgular = new List<Bulgu>();

            foreach (string dosya in Directory.EnumerateFiles(klasor, "*", SearchOption.AllDirectories))
            {
                if (AtlanmaliMi(dosya))
                    continue;

                string[] satirlar;
                try
                {
                    satirlar = File.ReadAllLines(dosya);
                }
                catch
                {
                    continue;
                }

                for (int i = 0; i < satirlar.Length; i++)
                {
                    foreach (Dedektor d in dedektorler)
                    {
                        Bulgu? bulgu = d.Incele(dosya, i + 1, satirlar[i]);
                        if (bulgu != null)
                            bulgular.Add(bulgu);
                    }
                }
            }

            return bulgular;
        }

        private bool AtlanmaliMi(string dosya)
        {
            string uzanti = Path.GetExtension(dosya).ToLower();
            if (!taranacakUzantilar.Contains(uzanti))
                return true;

            string[] parcalar = dosya.Split(Path.DirectorySeparatorChar);
            foreach (string klasor in atlanacakKlasorler)
            {
                if (parcalar.Contains(klasor))
                    return true;
            }
            return false;
        }
    }
}
