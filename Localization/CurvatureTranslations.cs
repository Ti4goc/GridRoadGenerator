using System.Collections.Generic;

namespace GridRoadGenerator.Localization
{
    /// <summary>
    /// Grelha : courbure des rues (retour de la première version, « grelha em S »). Par langue, dans
    /// l'ordre de <see cref="Keys"/> : curseur, liste de forme, ses deux valeurs, puis les descriptions.
    /// </summary>
    public static class CurvatureTranslations
    {
        public static readonly string[] Keys =
        {
            "GridRoadGenerator.UI.GridCurvature",
            "GridRoadGenerator.UI.CurveStyle",
            "GridRoadGenerator.UI.CurveStyleArc",
            "GridRoadGenerator.UI.CurveStyleS",
            "GridRoadGenerator.UI.Tip.GridCurvature",
            "GridRoadGenerator.UI.Tip.CurveStyle",
        };

        private static Dictionary<string, string[]> s_All;

        public static Dictionary<string, string[]> All => s_All ?? (s_All = Build());

        public static void AddTo(Dictionary<string, string> entries, string locale)
        {
            if (!All.TryGetValue(locale, out string[] texts) || texts.Length != Keys.Length)
            {
                return;
            }
            for (int i = 0; i < Keys.Length; i++)
            {
                entries[Keys[i]] = texts[i];
            }
        }

        private static Dictionary<string, string[]> Build() => new Dictionary<string, string[]>
        {
            ["en-US"] = new[] { "Curvature", "Curve shape", "Arc", "S-curve",
                "Bends the streets of the grid between their junctions. 0 % keeps them straight.",
                "Arc: each street bows to one side. S-curve: each street bends one way then the other, and the streets flow into each other as smooth waves." },
            ["pt-PT"] = new[] { "Curvatura", "Forma da curva", "Arco", "Curva em S",
                "Curva as ruas da grelha entre os cruzamentos. A 0 % ficam retas.",
                "Arco: cada rua curva para um lado. Curva em S: cada rua curva para um lado e depois para o outro, e as ruas seguem umas às outras em ondas suaves." },
            ["pt-BR"] = new[] { "Curvatura", "Forma da curva", "Arco", "Curva em S",
                "Curva as ruas da grade entre os cruzamentos. Em 0 % ficam retas.",
                "Arco: cada rua curva para um lado. Curva em S: cada rua curva para um lado e depois para o outro, e as ruas seguem umas às outras em ondas suaves." },
            ["fr-FR"] = new[] { "Courbure", "Forme de la courbe", "Arc", "Courbe en S",
                "Courbe les rues de la grille entre leurs carrefours. À 0 % elles restent droites.",
                "Arc : chaque rue s'incurve d'un côté. Courbe en S : chaque rue s'incurve d'un côté puis de l'autre, et les rues s'enchaînent en vagues régulières." },
            ["de-DE"] = new[] { "Krümmung", "Kurvenform", "Bogen", "S-Kurve",
                "Krümmt die Straßen des Rasters zwischen den Kreuzungen. Bei 0 % bleiben sie gerade.",
                "Bogen: jede Straße wölbt sich zu einer Seite. S-Kurve: jede Straße biegt erst zur einen, dann zur anderen Seite, und die Straßen gehen in sanften Wellen ineinander über." },
            ["es-ES"] = new[] { "Curvatura", "Forma de la curva", "Arco", "Curva en S",
                "Curva las calles de la cuadrícula entre los cruces. Al 0 % quedan rectas.",
                "Arco: cada calle se curva hacia un lado. Curva en S: cada calle se curva hacia un lado y luego hacia el otro, y las calles se encadenan en ondas suaves." },
            ["it-IT"] = new[] { "Curvatura", "Forma della curva", "Arco", "Curva a S",
                "Curva le strade della griglia tra gli incroci. Allo 0 % restano dritte.",
                "Arco: ogni strada si incurva da un lato. Curva a S: ogni strada si incurva da un lato e poi dall'altro, e le strade si susseguono in onde morbide." },
            ["pl-PL"] = new[] { "Krzywizna", "Kształt łuku", "Łuk", "Krzywa S",
                "Wygina ulice siatki między skrzyżowaniami. Przy 0 % pozostają proste.",
                "Łuk: każda ulica wygina się w jedną stronę. Krzywa S: każda ulica wygina się w jedną, potem w drugą stronę, a ulice przechodzą w siebie łagodnymi falami." },
            ["ru-RU"] = new[] { "Кривизна", "Форма изгиба", "Дуга", "S-образная",
                "Изгибает улицы сетки между перекрёстками. При 0 % они остаются прямыми.",
                "Дуга: каждая улица изгибается в одну сторону. S-образная: каждая улица изгибается сначала в одну, потом в другую сторону, и улицы плавно переходят друг в друга волнами." },
            ["ja-JP"] = new[] { "カーブ", "カーブの形", "弧", "S字",
                "交差点の間でグリッドの道路を曲げます。0 % ではまっすぐです。",
                "弧：各道路が片側にふくらみます。S字：各道路が一方に曲がってから反対側に曲がり、道路がなめらかな波のようにつながります。" },
            ["ko-KR"] = new[] { "곡률", "곡선 모양", "호", "S자",
                "교차로 사이의 격자 도로를 휘게 합니다. 0 %에서는 직선입니다.",
                "호: 각 도로가 한쪽으로 휩니다. S자: 각 도로가 한쪽으로 휜 뒤 반대쪽으로 휘어, 도로들이 부드러운 물결처럼 이어집니다." },
            ["zh-HANS"] = new[] { "弯曲度", "曲线形状", "弧形", "S 形",
                "让网格道路在路口之间弯曲。0 % 时保持笔直。",
                "弧形：每条道路向一侧弯曲。S 形：每条道路先向一侧再向另一侧弯曲，道路之间以平滑的波浪相连。" },
            ["zh-HANT"] = new[] { "彎曲度", "曲線形狀", "弧形", "S 形",
                "讓網格道路在路口之間彎曲。0 % 時保持筆直。",
                "弧形：每條道路向一側彎曲。S 形：每條道路先向一側再向另一側彎曲，道路之間以平滑的波浪相連。" },
            ["uk-UA"] = new[] { "Кривина", "Форма вигину", "Дуга", "S-подібна",
                "Вигинає вулиці сітки між перехрестями. При 0 % вони залишаються прямими.",
                "Дуга: кожна вулиця вигинається в один бік. S-подібна: кожна вулиця вигинається спочатку в один, потім в інший бік, і вулиці плавно переходять одна в одну хвилями." },
            ["th-TH"] = new[] { "ความโค้ง", "รูปทรงโค้ง", "ส่วนโค้ง", "โค้งรูปตัว S",
                "ทำให้ถนนในตารางโค้งระหว่างทางแยก ที่ 0 % ถนนจะตรง",
                "ส่วนโค้ง: ถนนแต่ละเส้นโค้งไปด้านเดียว โค้งรูปตัว S: ถนนแต่ละเส้นโค้งไปด้านหนึ่งแล้วไปอีกด้าน และถนนต่อกันเป็นคลื่นนุ่มนวล" },
            ["vi-VN"] = new[] { "Độ cong", "Dạng đường cong", "Vòng cung", "Hình chữ S",
                "Uốn cong các con đường của lưới giữa các giao lộ. Ở 0 % chúng giữ thẳng.",
                "Vòng cung: mỗi con đường cong về một phía. Hình chữ S: mỗi con đường cong về một phía rồi phía kia, và các con đường nối nhau thành những làn sóng mềm mại." },
            ["nl-NL"] = new[] { "Kromming", "Vorm van de bocht", "Boog", "S-bocht",
                "Buigt de straten van het raster tussen de kruispunten. Bij 0 % blijven ze recht.",
                "Boog: elke straat buigt naar één kant. S-bocht: elke straat buigt eerst naar de ene, dan naar de andere kant, en de straten lopen in zachte golven in elkaar over." },
            ["ca-ES"] = new[] { "Curvatura", "Forma de la corba", "Arc", "Corba en S",
                "Corba els carrers de la quadrícula entre les cruïlles. Al 0 % queden rectes.",
                "Arc: cada carrer es corba cap a un costat. Corba en S: cada carrer es corba cap a un costat i després cap a l'altre, i els carrers s'encadenen en ones suaus." },
            ["gl-ES"] = new[] { "Curvatura", "Forma da curva", "Arco", "Curva en S",
                "Curva as rúas da grade entre os cruzamentos. Ao 0 % quedan rectas.",
                "Arco: cada rúa cúrvase cara a un lado. Curva en S: cada rúa cúrvase cara a un lado e despois cara ao outro, e as rúas encadéanse en ondas suaves." },
            ["eu-ES"] = new[] { "Kurbadura", "Kurbaren forma", "Arkua", "S kurba",
                "Saretako kaleak okertzen ditu bidegurutzeen artean. % 0an zuzen geratzen dira.",
                "Arkua: kale bakoitza alde batera okertzen da. S kurba: kale bakoitza alde batera eta gero bestera okertzen da, eta kaleak olatu leunetan lotzen dira." },
            ["oc-FR"] = new[] { "Corbadura", "Forma de la corba", "Arc", "Corba en S",
                "Corba las carrièras de la grasilha entre los crosaments. A 0 % demòran drechas.",
                "Arc: cada carrièra se corba d'un costat. Corba en S: cada carrièra se corba d'un costat puèi de l'autre, e las carrièras s'encadenan en ondas doças." },
            ["cy-GB"] = new[] { "Crymedd", "Siâp y gromlin", "Bwa", "Cromlin S",
                "Yn plygu strydoedd y grid rhwng y cyffyrdd. Ar 0 % maen nhw'n aros yn syth.",
                "Bwa: mae pob stryd yn crymu i un ochr. Cromlin S: mae pob stryd yn crymu i un ochr ac yna i'r llall, ac mae'r strydoedd yn llifo i'w gilydd mewn tonnau llyfn." },
            ["fy-NL"] = new[] { "Kromming", "Foarm fan de bocht", "Bôge", "S-bocht",
                "Bûcht de strjitten fan it raster tusken de krusings. By 0 % bliuwe se rjocht.",
                "Bôge: elke strjitte bûcht nei ien kant. S-bocht: elke strjitte bûcht earst nei de iene, dan nei de oare kant, en de strjitten rinne yn sêfte weagen yn elkoar oer." },
            ["br-FR"] = new[] { "Krommded", "Stumm ar grommenn", "Gwareg", "Krommenn S",
                "Krommañ a ra straedoù ar gael etre ar c'hroazhentoù. Da 0 % e chomont eeun.",
                "Gwareg: pep straed a gromm war un tu. Krommenn S: pep straed a gromm war un tu ha goude war an tu all, hag ar straedoù a ya an eil en egile e gwagennoù kuñv." },
            ["sco-GB"] = new[] { "Curvatur", "Shape o the curve", "Bow", "S-curve",
                "Bends the streets o the grid atween their junctions. At 0 % they bide straucht.",
                "Bow: ilka street bows tae ae side. S-curve: ilka street bends ae wey then the ither, an the streets rin intae each ither in saft waves." },
            ["sc-IT"] = new[] { "Curvadura", "Forma de sa curva", "Arcu", "Curva a S",
                "Curvat is caminos de sa griglia intre is cruxis. A su 0 % abarrant derectos.",
                "Arcu: donnia caminu si curvat a una parte. Curva a S: donnia caminu si curvat a una parte e posca a s'àtera, e is caminos sighint in undas lèbias." },
            ["cs-CZ"] = new[] { "Zakřivení", "Tvar oblouku", "Oblouk", "Křivka S",
                "Zakřiví ulice mřížky mezi křižovatkami. Při 0 % zůstanou rovné.",
                "Oblouk: každá ulice se prohne na jednu stranu. Křivka S: každá ulice se prohne nejprve na jednu, pak na druhou stranu a ulice na sebe navazují v plynulých vlnách." },
            ["da-DK"] = new[] { "Krumning", "Kurvens form", "Bue", "S-kurve",
                "Bøjer gitterets gader mellem krydsene. Ved 0 % forbliver de lige.",
                "Bue: hver gade bøjer til én side. S-kurve: hver gade bøjer først til den ene, så til den anden side, og gaderne glider over i hinanden i bløde bølger." },
            ["nb-NO"] = new[] { "Krumning", "Kurvens form", "Bue", "S-kurve",
                "Bøyer gatene i rutenettet mellom kryssene. Ved 0 % forblir de rette.",
                "Bue: hver gate bøyer til én side. S-kurve: hver gate bøyer først til den ene, så til den andre siden, og gatene går over i hverandre i myke bølger." },
            ["sv-SE"] = new[] { "Krökning", "Kurvans form", "Båge", "S-kurva",
                "Böjer rutnätets gator mellan korsningarna. Vid 0 % förblir de raka.",
                "Båge: varje gata böjer åt ett håll. S-kurva: varje gata böjer först åt ena, sedan åt andra hållet, och gatorna går över i varandra i mjuka vågor." },
            ["fi-FI"] = new[] { "Kaarevuus", "Kaaren muoto", "Kaari", "S-mutka",
                "Kaartaa ruudukon katuja risteysten välillä. 0 %:ssa ne pysyvät suorina.",
                "Kaari: jokainen katu kaartuu yhdelle puolelle. S-mutka: jokainen katu kaartuu ensin yhdelle, sitten toiselle puolelle, ja kadut jatkuvat toisiinsa pehmeinä aaltoina." },
            ["hu-HU"] = new[] { "Görbület", "Ív alakja", "Ív", "S-kanyar",
                "Meghajlítja a rács utcáit a kereszteződések között. 0 %-nál egyenesek maradnak.",
                "Ív: minden utca egy irányba hajlik. S-kanyar: minden utca előbb egyik, majd másik irányba hajlik, és az utcák lágy hullámokban folytatódnak egymásban." },
            ["hr-HR"] = new[] { "Zakrivljenost", "Oblik krivulje", "Luk", "S-krivulja",
                "Savija ulice mreže između raskrižja. Na 0 % ostaju ravne.",
                "Luk: svaka ulica savija se na jednu stranu. S-krivulja: svaka ulica savija se najprije na jednu, zatim na drugu stranu, a ulice se nastavljaju jedna na drugu u blagim valovima." },
            ["ro-RO"] = new[] { "Curbură", "Forma curbei", "Arc", "Curbă în S",
                "Curbează străzile grilei între intersecții. La 0 % rămân drepte.",
                "Arc: fiecare stradă se curbează într-o parte. Curbă în S: fiecare stradă se curbează într-o parte, apoi în cealaltă, iar străzile se continuă în valuri line." },
            ["el-GR"] = new[] { "Καμπυλότητα", "Σχήμα καμπύλης", "Τόξο", "Καμπύλη S",
                "Καμπυλώνει τους δρόμους του πλέγματος ανάμεσα στους κόμβους. Στο 0 % μένουν ευθείς.",
                "Τόξο: κάθε δρόμος καμπυλώνει προς μία πλευρά. Καμπύλη S: κάθε δρόμος καμπυλώνει πρώτα προς μία και μετά προς την άλλη πλευρά, και οι δρόμοι συνεχίζονται σε ομαλά κύματα." },
            ["tr-TR"] = new[] { "Eğrilik", "Eğri biçimi", "Yay", "S eğrisi",
                "Izgaradaki yolları kavşaklar arasında büker. %0'da düz kalırlar.",
                "Yay: her yol bir yana kavis yapar. S eğrisi: her yol önce bir yana sonra öbür yana kıvrılır ve yollar yumuşak dalgalar halinde birbirine bağlanır." },
            ["id-ID"] = new[] { "Kelengkungan", "Bentuk lengkung", "Busur", "Lengkung S",
                "Melengkungkan jalan-jalan grid di antara persimpangan. Pada 0 % jalan tetap lurus.",
                "Busur: setiap jalan melengkung ke satu sisi. Lengkung S: setiap jalan melengkung ke satu sisi lalu ke sisi lain, dan jalan-jalan menyambung seperti gelombang halus." },
            ["fil-PH"] = new[] { "Kurbada", "Hugis ng kurba", "Arko", "Kurbang S",
                "Binabaluktot ang mga kalye ng grid sa pagitan ng mga interseksyon. Sa 0 % nananatili silang tuwid.",
                "Arko: bawat kalye ay kumukurba sa isang panig. Kurbang S: bawat kalye ay kumukurba sa isang panig at pagkatapos sa kabila, at nagdudugtong ang mga kalye na parang malalambot na alon." },
            ["hi-IN"] = new[] { "वक्रता", "वक्र का आकार", "चाप", "S-वक्र",
                "चौराहों के बीच ग्रिड की सड़कों को मोड़ता है। 0 % पर वे सीधी रहती हैं।",
                "चाप: हर सड़क एक ओर मुड़ती है। S-वक्र: हर सड़क पहले एक ओर फिर दूसरी ओर मुड़ती है, और सड़कें कोमल लहरों की तरह एक-दूसरे से जुड़ती हैं।" },
            ["ar-SA"] = new[] { "الانحناء", "شكل المنحنى", "قوس", "منحنى S",
                "يحني شوارع الشبكة بين التقاطعات. عند 0 % تبقى مستقيمة.",
                "قوس: ينحني كل شارع إلى جهة واحدة. منحنى S: ينحني كل شارع إلى جهة ثم إلى الأخرى، وتتصل الشوارع ببعضها في موجات ناعمة." },
            ["fa-IR"] = new[] { "انحنا", "شکل منحنی", "کمان", "منحنی S",
                "خیابان‌های شبکه را میان تقاطع‌ها خم می‌کند. در ٪۰ مستقیم می‌مانند.",
                "کمان: هر خیابان به یک سو خم می‌شود. منحنی S: هر خیابان ابتدا به یک سو و سپس به سوی دیگر خم می‌شود و خیابان‌ها با موج‌های نرم به هم می‌پیوندند." },
            ["ab-GE"] = new[] { "Аҵәыуара", "Аҵәыуара аформа", "Ахәҭа", "S-аформа",
                "Ацәаҳәақәа рыбжьара амҩақәа рҵәыуара. 0 % аан ишәҟьоуп.",
                "Ахәҭа: амҩа зегь акы ахь иҵәыуоит. S-аформа: амҩа зегь актәи ахь, нас егьи ахь иҵәыуоит, амҩақәагьы ахы-ахы иҿыцны ицоит." },
        };
    }
}
