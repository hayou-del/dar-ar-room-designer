using UnityEngine;

namespace DarAR
{
    internal static class DarCatalog
    {
        internal sealed class Entry
        {
            public readonly string Category, Fr, En, Ar, Note, Shape;
            public readonly Vector3 Size;
            public readonly int Price;
            public bool Wall => Shape == "panel";

            public Entry(string category, string fr, string en, string ar, float width, float height,
                float depth, int price, string note, string shape)
            {
                Category = category; Fr = fr; En = en; Ar = ar;
                Size = new Vector3(width, height, depth);
                Price = price; Note = note; Shape = shape;
            }
        }

        internal static readonly Entry[] Items =
        {
            new("Assises","Sedari","Moroccan sofa","سداري",2,.83f,.76f,3800,"Une banquette basse pour recevoir dans le salon marocain.","sofa"),
            new("Assises","Coussin","Cushion","وسادة",.48f,.19f,.48f,140,"Les tissus du salon associent souvent motifs et bordures.","cushion"),
            new("Assises","Pouf en cuir","Leather pouf","بوف جلدي",.55f,.34f,.55f,440,"Un siège bas qui se déplace facilement dans le salon.","pouf"),
            new("Tables","Table ronde sculptée","Carved round table","طاولة مستديرة",.85f,.48f,.85f,1500,"Une table basse autour de laquelle on se réunit.","table"),
            new("Tables","Table à thé","Tea table","طاولة الشاي",.62f,.44f,.62f,650,"Un support bas pour le plateau à thé.","table"),
            new("Décor","Tapis Beni Ourain","Beni Ourain rug","زربية بني وراين",2.1f,.025f,1.55f,2400,"Le dessin crème et noir reprend le motif en losange.","rug"),
            new("Décor","Tapis rabati","Rabati rug","زربية رباطية",2.2f,.025f,1.6f,2800,"Inspiré des tapis urbains de Rabat.","rug"),
            new("Décor","Panneau de zellige","Zellige panel","لوحة زليج",.9f,.9f,.045f,1150,"Des pièces géométriques composent la mosaïque.","panel"),
            new("Décor","Lanterne","Brass lantern","فانوس نحاسي",.26f,.47f,.26f,380,"Les ouvertures des lanternes décorent aussi la lumière.","lantern"),
            new("Décor","Plâtre sculpté","Carved plaster","جبس منقوش",.8f,.55f,.05f,520,"Le plâtre sculpté orne notamment les murs et les arcs.","panel"),
            new("Décor","Cèdre peint","Painted cedar","خشب أرز مصبوغ",.72f,.54f,.05f,680,"Un motif peint inspiré du décor des boiseries.","panel"),
            new("Décor","Miroir encadré","Framed mirror","مرآة",.58f,.82f,.05f,480,"L’encadrement du miroir reprend les tons du salon.","panel"),
            new("Décor","Poterie","Pottery","فخار",.32f,.42f,.32f,210,"Un volume en terre cuite à exposer dans la pièce.","vase"),
            new("Décor","Rideau","Curtain","ستارة",1.35f,1.8f,.08f,570,"Le tissu habille les ouvertures et filtre la lumière.","panel"),
            new("Service à thé","Théière","Teapot","براد أتاي",.28f,.2f,.17f,260,"La théière accompagne le service du thé à la menthe.","teapot"),
            new("Service à thé","Verres","Tea glasses","كؤوس الشاي",.23f,.11f,.12f,120,"De petits verres décorés pour servir le thé.","glasses"),
            new("Service à thé","Plateau gravé","Engraved tray","صينية منقوشة",.47f,.035f,.47f,340,"Le plateau regroupe la théière et les verres.","tray"),
            new("Architecture","Porte en arc","Arched door","باب مقوس",1.15f,2.2f,.18f,3100,"L’arc encadre le passage et souligne sa hauteur.","arch"),
            new("Architecture","Moucharabieh","Mashrabiya screen","مشربية",1.2f,1.65f,.12f,2200,"L’écran ajouré filtre la vue et la lumière.","screen"),
            new("Architecture","Fontaine","Small fountain","نافورة",.85f,.63f,.85f,1950,"Une petite fontaine évoque l’aménagement du patio.","fountain"),
            new("Architecture","Plante en pot","Potted plant","نبتة في أصيص",.52f,.9f,.52f,320,"Un pot végétal apporte de la fraîcheur au décor.","plant"),
        };
    }
}
