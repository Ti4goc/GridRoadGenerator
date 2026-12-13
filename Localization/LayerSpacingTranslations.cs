using System.Collections.Generic;

namespace GridRoadGenerator.Localization
{
    /// <summary>
    /// Concêntrico / Radial : anneaux réglés par leur espacement. Par langue, dans l'ordre de
    /// <see cref="Keys"/> : interrupteur, curseur, puis leurs deux descriptions.
    /// </summary>
    public static class LayerSpacingTranslations
    {
        public static readonly string[] Keys =
        {
            "GridRoadGenerator.UI.LayersBySpacing",
            "GridRoadGenerator.UI.LayerSpacing",
            "GridRoadGenerator.UI.Tip.LayersBySpacing",
            "GridRoadGenerator.UI.Tip.LayerSpacing",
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
            ["en-US"] = new[] { "Set by distance", "Distance between layers",
                "Sets the rings by the distance between them instead of their number. The number of rings follows from the size of the area.",
                "Distance between two rings. The number of rings that fit is shown next to the name." },
            ["pt-PT"] = new[] { "Definir pela distância", "Distância entre camadas",
                "Define os anéis pela distância entre eles em vez do seu número. O número de anéis resulta do tamanho da área.",
                "Distância entre dois anéis. O número de anéis que cabem aparece ao lado do nome." },
            ["pt-BR"] = new[] { "Definir pela distância", "Distância entre camadas",
                "Define os anéis pela distância entre eles em vez da quantidade. O número de anéis resulta do tamanho da área.",
                "Distância entre dois anéis. O número de anéis que cabem aparece ao lado do nome." },
            ["fr-FR"] = new[] { "Par la distance", "Distance entre les couches",
                "Règle les anneaux par la distance qui les sépare plutôt que par leur nombre. Le nombre d'anneaux découle de la taille de la zone.",
                "Distance entre deux anneaux. Le nombre d'anneaux qui tiennent s'affiche à côté du nom." },
            ["de-DE"] = new[] { "Nach Abstand", "Abstand zwischen Ringen",
                "Legt die Ringe über ihren Abstand statt über ihre Anzahl fest. Die Anzahl ergibt sich aus der Größe des Gebiets.",
                "Abstand zwischen zwei Ringen. Die Anzahl der passenden Ringe steht neben dem Namen." },
            ["es-ES"] = new[] { "Por distancia", "Distancia entre capas",
                "Define los anillos por la distancia entre ellos en lugar de su número. El número de anillos depende del tamaño del área.",
                "Distancia entre dos anillos. El número de anillos que caben aparece junto al nombre." },
            ["it-IT"] = new[] { "Per distanza", "Distanza tra gli strati",
                "Imposta gli anelli in base alla distanza tra loro invece che al loro numero. Il numero di anelli dipende dalla dimensione dell'area.",
                "Distanza tra due anelli. Il numero di anelli che ci stanno appare accanto al nome." },
            ["pl-PL"] = new[] { "Według odległości", "Odległość między warstwami",
                "Ustawia pierścienie według odległości między nimi zamiast ich liczby. Liczba pierścieni wynika z wielkości obszaru.",
                "Odległość między dwoma pierścieniami. Liczba mieszczących się pierścieni jest pokazana obok nazwy." },
            ["ru-RU"] = new[] { "По расстоянию", "Расстояние между слоями",
                "Задаёт кольца расстоянием между ними, а не их числом. Число колец зависит от размера области.",
                "Расстояние между двумя кольцами. Число помещающихся колец показано рядом с названием." },
            ["ja-JP"] = new[] { "距離で設定", "層の間隔",
                "環の数ではなく環同士の間隔で設定します。環の数はエリアの大きさから決まります。",
                "2つの環の間隔です。収まる環の数が名前の横に表示されます。" },
            ["ko-KR"] = new[] { "거리로 설정", "층 간격",
                "고리를 개수 대신 고리 사이의 거리로 설정합니다. 고리 수는 영역 크기에 따라 정해집니다.",
                "두 고리 사이의 거리입니다. 들어가는 고리 수가 이름 옆에 표시됩니다." },
            ["zh-HANS"] = new[] { "按距离设置", "层间距",
                "按环之间的距离而不是数量来设置环。环的数量由区域大小决定。",
                "两个环之间的距离。可容纳的环数显示在名称旁边。" },
            ["zh-HANT"] = new[] { "依距離設定", "層間距",
                "依環之間的距離而不是數量來設定環。環的數量由區域大小決定。",
                "兩個環之間的距離。可容納的環數顯示在名稱旁邊。" },
            ["uk-UA"] = new[] { "За відстанню", "Відстань між шарами",
                "Задає кільця відстанню між ними, а не їхньою кількістю. Кількість кілець залежить від розміру області.",
                "Відстань між двома кільцями. Кількість кілець, що вміщуються, показано поруч із назвою." },
            ["th-TH"] = new[] { "ตั้งตามระยะห่าง", "ระยะห่างระหว่างชั้น",
                "กำหนดวงแหวนตามระยะห่างระหว่างกันแทนจำนวน จำนวนวงแหวนขึ้นอยู่กับขนาดพื้นที่",
                "ระยะห่างระหว่างวงแหวนสองวง จำนวนวงแหวนที่ใส่ได้แสดงอยู่ข้างชื่อ" },
            ["vi-VN"] = new[] { "Theo khoảng cách", "Khoảng cách giữa các lớp",
                "Đặt các vòng theo khoảng cách giữa chúng thay vì số lượng. Số vòng phụ thuộc vào kích thước khu vực.",
                "Khoảng cách giữa hai vòng. Số vòng vừa được hiển thị bên cạnh tên." },
            ["nl-NL"] = new[] { "Op afstand", "Afstand tussen lagen",
                "Stelt de ringen in op hun onderlinge afstand in plaats van hun aantal. Het aantal ringen volgt uit de grootte van het gebied.",
                "Afstand tussen twee ringen. Het aantal ringen dat past staat naast de naam." },
            ["ca-ES"] = new[] { "Per distància", "Distància entre capes",
                "Defineix els anells per la distància entre ells en lloc del seu nombre. El nombre d'anells depèn de la mida de l'àrea.",
                "Distància entre dos anells. El nombre d'anells que hi caben apareix al costat del nom." },
            ["gl-ES"] = new[] { "Pola distancia", "Distancia entre capas",
                "Define os aneis pola distancia entre eles en vez do seu número. O número de aneis depende do tamaño da área.",
                "Distancia entre dous aneis. O número de aneis que caben aparece xunto ao nome." },
            ["eu-ES"] = new[] { "Distantziaren arabera", "Geruzen arteko distantzia",
                "Eraztunak haien arteko distantziaren arabera ezartzen ditu, ez kopuruaren arabera. Eraztun kopurua eremuaren tamainaren araberakoa da.",
                "Bi eraztunen arteko distantzia. Sartzen diren eraztunen kopurua izenaren ondoan agertzen da." },
            ["oc-FR"] = new[] { "Per la distància", "Distància entre las jaças",
                "Règla los anèls per la distància que los separa puslèu que per lor nombre. Lo nombre d'anèls depend de la talha de la zòna.",
                "Distància entre dos anèls. Lo nombre d'anèls que i cabon s'aficha a costat del nom." },
            ["cy-GB"] = new[] { "Yn ôl pellter", "Pellter rhwng haenau",
                "Yn gosod y cylchoedd yn ôl y pellter rhyngddynt yn lle eu nifer. Mae nifer y cylchoedd yn dibynnu ar faint yr ardal.",
                "Pellter rhwng dau gylch. Dangosir nifer y cylchoedd sy'n ffitio wrth ymyl yr enw." },
            ["fy-NL"] = new[] { "Op ôfstân", "Ôfstân tusken lagen",
                "Stelt de ringen yn op harren ûnderlinge ôfstân ynstee fan harren oantal. It oantal ringen folget út de grutte fan it gebiet.",
                "Ôfstân tusken twa ringen. It oantal ringen dat past stiet neist de namme." },
            ["br-FR"] = new[] { "Hervez an hed", "Hed etre ar gwiskadoù",
                "Termeniñ a ra ar c'helc'hioù hervez an hed etrezo e-lec'h o niver. Niver ar c'helc'hioù a zepant eus ment an takad.",
                "Hed etre daou gelc'h. Niver ar c'helc'hioù a c'hall bezañ lakaet a zo diskouezet e-kichen an anv." },
            ["sco-GB"] = new[] { "Set by distance", "Distance atween layers",
                "Sets the rings by the distance atween them insteid o hou mony there are. The nummer o rings follaes fae the size o the area.",
                "Distance atween twa rings. The nummer o rings that fit is shawn neist the name." },
            ["sc-IT"] = new[] { "Pro distàntzia", "Distàntzia intre sos istratos",
                "Ponet sos aneddos segundu sa distàntzia intre issos imbetzes de su nùmeru. Su nùmeru de aneddos dipendet dae sa mannària de s'àrea.",
                "Distàntzia intre duos aneddos. Su nùmeru de aneddos chi bi capint est ammustradu a costadu de su nùmene." },
            ["cs-CZ"] = new[] { "Podle vzdálenosti", "Vzdálenost mezi vrstvami",
                "Nastaví prstence podle vzdálenosti mezi nimi místo jejich počtu. Počet prstenců vyplývá z velikosti oblasti.",
                "Vzdálenost mezi dvěma prstenci. Počet prstenců, které se vejdou, je uveden vedle názvu." },
            ["da-DK"] = new[] { "Efter afstand", "Afstand mellem lag",
                "Angiver ringene efter afstanden mellem dem i stedet for deres antal. Antallet af ringe følger af områdets størrelse.",
                "Afstand mellem to ringe. Antallet af ringe, der kan være der, vises ved siden af navnet." },
            ["nb-NO"] = new[] { "Etter avstand", "Avstand mellom lag",
                "Angir ringene etter avstanden mellom dem i stedet for antallet. Antall ringer følger av områdets størrelse.",
                "Avstand mellom to ringer. Antall ringer som får plass vises ved siden av navnet." },
            ["sv-SE"] = new[] { "Efter avstånd", "Avstånd mellan lager",
                "Anger ringarna efter avståndet mellan dem i stället för antalet. Antalet ringar följer av områdets storlek.",
                "Avstånd mellan två ringar. Antalet ringar som får plats visas bredvid namnet." },
            ["fi-FI"] = new[] { "Etäisyyden mukaan", "Kerrosten väli",
                "Asettaa renkaat niiden välisen etäisyyden mukaan lukumäärän sijaan. Renkaiden määrä riippuu alueen koosta.",
                "Kahden renkaan välinen etäisyys. Mahtuvien renkaiden määrä näkyy nimen vieressä." },
            ["hu-HU"] = new[] { "Távolság szerint", "Rétegek távolsága",
                "A gyűrűket a köztük lévő távolság alapján állítja be a számuk helyett. A gyűrűk száma a terület méretéből adódik.",
                "Két gyűrű közötti távolság. A beférő gyűrűk száma a név mellett látható." },
            ["hr-HR"] = new[] { "Prema udaljenosti", "Udaljenost između slojeva",
                "Postavlja prstenove prema udaljenosti između njih umjesto prema broju. Broj prstenova proizlazi iz veličine područja.",
                "Udaljenost između dva prstena. Broj prstenova koji stanu prikazan je pokraj naziva." },
            ["ro-RO"] = new[] { "După distanță", "Distanța dintre straturi",
                "Stabilește inelele după distanța dintre ele în loc de numărul lor. Numărul de inele rezultă din mărimea zonei.",
                "Distanța dintre două inele. Numărul de inele care încap apare lângă nume." },
            ["el-GR"] = new[] { "Κατά απόσταση", "Απόσταση μεταξύ στρωμάτων",
                "Ορίζει τους δακτυλίους με βάση την απόσταση μεταξύ τους αντί για τον αριθμό τους. Ο αριθμός των δακτυλίων προκύπτει από το μέγεθος της περιοχής.",
                "Απόσταση ανάμεσα σε δύο δακτυλίους. Ο αριθμός των δακτυλίων που χωρούν εμφανίζεται δίπλα στο όνομα." },
            ["tr-TR"] = new[] { "Mesafeye göre", "Katmanlar arası mesafe",
                "Halkaları sayıları yerine aralarındaki mesafeyle ayarlar. Halka sayısı alanın büyüklüğüne göre belirlenir.",
                "İki halka arasındaki mesafe. Sığan halka sayısı adın yanında gösterilir." },
            ["id-ID"] = new[] { "Berdasarkan jarak", "Jarak antarlapisan",
                "Mengatur cincin berdasarkan jarak antarcincin, bukan jumlahnya. Jumlah cincin mengikuti ukuran area.",
                "Jarak antara dua cincin. Jumlah cincin yang muat ditampilkan di samping nama." },
            ["fil-PH"] = new[] { "Ayon sa layo", "Layo sa pagitan ng mga layer",
                "Itinatakda ang mga singsing ayon sa layo sa pagitan nila sa halip na sa bilang. Ang bilang ng singsing ay nakadepende sa laki ng lugar.",
                "Layo sa pagitan ng dalawang singsing. Ang bilang ng singsing na kasya ay nakikita sa tabi ng pangalan." },
            ["hi-IN"] = new[] { "दूरी के अनुसार", "परतों के बीच दूरी",
                "छल्लों को उनकी संख्या के बजाय उनके बीच की दूरी से तय करता है। छल्लों की संख्या क्षेत्र के आकार से तय होती है।",
                "दो छल्लों के बीच की दूरी। जितने छल्ले समाते हैं, उनकी संख्या नाम के पास दिखती है।" },
            ["ar-SA"] = new[] { "حسب المسافة", "المسافة بين الطبقات",
                "يحدد الحلقات بالمسافة بينها بدلاً من عددها. يتحدد عدد الحلقات حسب حجم المنطقة.",
                "المسافة بين حلقتين. يظهر عدد الحلقات التي تتسع بجانب الاسم." },
            ["fa-IR"] = new[] { "بر اساس فاصله", "فاصلهٔ لایه‌ها",
                "حلقه‌ها را به‌جای تعدادشان با فاصلهٔ میان آن‌ها تعیین می‌کند. تعداد حلقه‌ها از اندازهٔ محدوده به دست می‌آید.",
                "فاصلهٔ میان دو حلقه. تعداد حلقه‌هایی که جا می‌شوند کنار نام نشان داده می‌شود." },
            ["ab-GE"] = new[] { "Аиҭабжьара ала", "Аҿыгҳарақәа ирыбжьоу",
                "Акәакәарқәа рхыԥхьаӡара акәымкәа, ирыбжьоу аиҭабжьара ала иқәнаргылоит. Акәакәарқәа рхыԥхьаӡара аҭыԥ ашәагаа иадҳәалоуп.",
                "Акәакәарқәа ҩба ирыбжьоу аиҭабжьара. Иҭало акәакәарқәа рхыԥхьаӡара ахьӡ аҿаԥхьа иубоит." },
        };
    }
}
