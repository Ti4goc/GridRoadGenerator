using System.Collections.Generic;

namespace GridRoadGenerator.Localization
{
    /// <summary>
    /// Estrutura + enchimento : second motif dans chaque quarteirão. Par langue, dans l'ordre de
    /// <see cref="Keys"/> : nom de la rangée, « aucun », description.
    /// </summary>
    public static class InfillTranslations
    {
        public static readonly string[] Keys =
        {
            "GridRoadGenerator.UI.Infill",
            "GridRoadGenerator.UI.InfillNone",
            "GridRoadGenerator.UI.Tip.Infill",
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
            ["en-US"] = new[] { "Infill", "None", "Fills every block between the main roads of this pattern with a second pattern. The main roads use the Avenue network, the infill the Street network, and the infill streets join the main roads with real junctions." },
            ["pt-PT"] = new[] { "Enchimento", "Nenhum", "Preenche cada quarteirão entre as vias principais deste padrão com um segundo padrão. As vias principais usam a rede Avenida, o enchimento a rede Rua, e as ruas do enchimento ligam-se às vias principais com cruzamentos verdadeiros." },
            ["pt-BR"] = new[] { "Preenchimento", "Nenhum", "Preenche cada quadra entre as vias principais deste padrão com um segundo padrão. As vias principais usam a rede Avenida, o preenchimento a rede Rua, e as ruas do preenchimento se ligam às vias principais com cruzamentos de verdade." },
            ["fr-FR"] = new[] { "Remplissage", "Aucun", "Remplit chaque îlot entre les voies principales de ce motif avec un second motif. Les voies principales utilisent le réseau Avenue, le remplissage le réseau Rue, et ses rues rejoignent les voies principales par de vrais carrefours." },
            ["de-DE"] = new[] { "Füllung", "Keine", "Füllt jeden Block zwischen den Hauptstraßen dieses Musters mit einem zweiten Muster. Die Hauptstraßen nutzen das Netz Allee, die Füllung das Netz Straße, und ihre Straßen münden mit echten Kreuzungen in die Hauptstraßen." },
            ["es-ES"] = new[] { "Relleno", "Ninguno", "Rellena cada manzana entre las vías principales de este patrón con un segundo patrón. Las vías principales usan la red Avenida, el relleno la red Calle, y sus calles se unen a las vías principales con cruces reales." },
            ["it-IT"] = new[] { "Riempimento", "Nessuno", "Riempie ogni isolato tra le vie principali di questo schema con un secondo schema. Le vie principali usano la rete Viale, il riempimento la rete Strada, e le sue strade si collegano alle vie principali con incroci veri." },
            ["pl-PL"] = new[] { "Wypełnienie", "Brak", "Wypełnia każdy kwartał między głównymi drogami tego wzoru drugim wzorem. Główne drogi używają sieci Aleja, wypełnienie sieci Ulica, a jego ulice łączą się z głównymi drogami prawdziwymi skrzyżowaniami." },
            ["ru-RU"] = new[] { "Заполнение", "Нет", "Заполняет каждый квартал между главными дорогами этого шаблона вторым шаблоном. Главные дороги используют сеть «Проспект», заполнение — сеть «Улица», а его улицы примыкают к главным дорогам настоящими перекрёстками." },
            ["ja-JP"] = new[] { "埋め込み", "なし", "このパターンの幹線道路の間にある各街区を、2つ目のパターンで埋めます。幹線道路は大通りのネットワーク、埋め込みは通りのネットワークを使い、その道路は本当の交差点で幹線道路につながります。" },
            ["ko-KR"] = new[] { "채우기", "없음", "이 패턴의 주요 도로 사이 각 블록을 두 번째 패턴으로 채웁니다. 주요 도로는 대로 네트워크를, 채우기는 거리 네트워크를 쓰며, 그 도로는 실제 교차로로 주요 도로에 연결됩니다." },
            ["zh-HANS"] = new[] { "填充", "无", "用第二种模式填充此模式主干道之间的每个街区。主干道使用大道路网，填充使用街道路网，其道路以真正的路口连接主干道。" },
            ["zh-HANT"] = new[] { "填充", "無", "用第二種模式填充此模式主幹道之間的每個街區。主幹道使用大道路網，填充使用街道路網，其道路以真正的路口連接主幹道。" },
            ["uk-UA"] = new[] { "Заповнення", "Немає", "Заповнює кожен квартал між головними дорогами цього шаблону другим шаблоном. Головні дороги використовують мережу «Проспект», заповнення — мережу «Вулиця», а його вулиці приєднуються до головних доріг справжніми перехрестями." },
            ["th-TH"] = new[] { "การเติม", "ไม่มี", "เติมแต่ละบล็อกระหว่างถนนสายหลักของรูปแบบนี้ด้วยรูปแบบที่สอง ถนนสายหลักใช้เครือข่ายถนนใหญ่ การเติมใช้เครือข่ายถนน และถนนของการเติมเชื่อมกับถนนสายหลักด้วยทางแยกจริง" },
            ["vi-VN"] = new[] { "Lấp đầy", "Không", "Lấp đầy mỗi khối giữa các trục chính của mẫu này bằng một mẫu thứ hai. Trục chính dùng mạng Đại lộ, phần lấp đầy dùng mạng Đường phố, và các con đường của nó nối vào trục chính bằng giao lộ thật." },
            ["nl-NL"] = new[] { "Opvulling", "Geen", "Vult elk blok tussen de hoofdwegen van dit patroon met een tweede patroon. De hoofdwegen gebruiken het netwerk Laan, de opvulling het netwerk Straat, en de straten ervan sluiten met echte kruispunten aan op de hoofdwegen." },
            ["ca-ES"] = new[] { "Farciment", "Cap", "Omple cada illa entre les vies principals d'aquest patró amb un segon patró. Les vies principals fan servir la xarxa Avinguda, el farciment la xarxa Carrer, i els seus carrers s'uneixen a les vies principals amb cruïlles reals." },
            ["gl-ES"] = new[] { "Recheo", "Ningún", "Enche cada mazá entre as vías principais deste patrón cun segundo patrón. As vías principais usan a rede Avenida, o recheo a rede Rúa, e as súas rúas únense ás vías principais con cruzamentos reais." },
            ["eu-ES"] = new[] { "Betegarria", "Bat ere ez", "Eredu honen bide nagusien arteko etxadi bakoitza bigarren eredu batekin betetzen du. Bide nagusiek Etorbide sarea erabiltzen dute, betegarriak Kale sarea, eta haren kaleak benetako bidegurutzeekin lotzen dira bide nagusietara." },
            ["oc-FR"] = new[] { "Emplenatge", "Cap", "Emplena cada isclat entre las vias principalas d'aqueste motiu amb un segond motiu. Las vias principalas utilizan la ret Avenguda, l'emplenatge la ret Carrièra, e sas carrièras rejonhon las vias principalas per de verais crosaments." },
            ["cy-GB"] = new[] { "Llenwad", "Dim", "Yn llenwi pob bloc rhwng prif ffyrdd y patrwm hwn â phatrwm arall. Mae'r prif ffyrdd yn defnyddio'r rhwydwaith Rhodfa, y llenwad y rhwydwaith Stryd, ac mae ei strydoedd yn ymuno â'r prif ffyrdd â chyffyrdd go iawn." },
            ["fy-NL"] = new[] { "Opfolling", "Gjin", "Follet elk blok tusken de haadwegen fan dit patroan mei in twadde patroan. De haadwegen brûke it netwurk Leane, de opfolling it netwurk Strjitte, en de strjitten dêrfan slute mei echte krusings oan op de haadwegen." },
            ["br-FR"] = new[] { "Leunadur", "Hini ebet", "Leuniañ a ra pep bloc etre hentoù-meur ar patrom-mañ gant un eil patrom. An hentoù-meur a implij ar rouedad Bali, al leunadur ar rouedad Straed, hag e straedoù a stag ouzh an hentoù-meur gant kroazhentoù gwir." },
            ["sco-GB"] = new[] { "Infill", "Nane", "Fills ilka block atween the main roads o this pattren wi a seicont pattren. The main roads uise the Avenue netwark, the infill the Street netwark, an its streets jyne the main roads wi real junctions." },
            ["sc-IT"] = new[] { "Prenimentu", "Perunu", "Prenet donnia isula intre is caminos printzipales de custu modellu cun unu segundu modellu. Is caminos printzipales impreant sa retza Viale, su prenimentu sa retza Caminu, e is caminos suos si collegant cun is printzipales cun cruxis beras." },
            ["cs-CZ"] = new[] { "Výplň", "Žádná", "Vyplní každý blok mezi hlavními silnicemi tohoto vzoru druhým vzorem. Hlavní silnice používají síť Třída, výplň síť Ulice a její ulice se k hlavním silnicím připojují skutečnými křižovatkami." },
            ["da-DK"] = new[] { "Udfyldning", "Ingen", "Udfylder hver karré mellem dette mønsters hovedveje med et andet mønster. Hovedvejene bruger netværket Boulevard, udfyldningen netværket Gade, og dens gader møder hovedvejene i rigtige kryds." },
            ["nb-NO"] = new[] { "Utfylling", "Ingen", "Fyller hvert kvartal mellom dette mønsterets hovedveier med et annet mønster. Hovedveiene bruker nettverket Aveny, utfyllingen nettverket Gate, og gatene møter hovedveiene i ekte kryss." },
            ["sv-SE"] = new[] { "Utfyllnad", "Ingen", "Fyller varje kvarter mellan mönstrets huvudvägar med ett andra mönster. Huvudvägarna använder nätverket Aveny, utfyllnaden nätverket Gata, och dess gator ansluter till huvudvägarna med riktiga korsningar." },
            ["fi-FI"] = new[] { "Täyttö", "Ei mitään", "Täyttää jokaisen korttelin tämän kuvion pääteiden välissä toisella kuviolla. Päätiet käyttävät Bulevardi-verkkoa, täyttö Katu-verkkoa, ja sen kadut liittyvät pääteihin oikeilla risteyksillä." },
            ["hu-HU"] = new[] { "Kitöltés", "Nincs", "A minta főútjai közötti minden tömböt egy második mintával tölt ki. A főutak a Sugárút hálózatot, a kitöltés az Utca hálózatot használja, és utcái valódi kereszteződésekkel csatlakoznak a főutakhoz." },
            ["hr-HR"] = new[] { "Ispuna", "Ništa", "Ispunjava svaki blok između glavnih cesta ovog uzorka drugim uzorkom. Glavne ceste koriste mrežu Avenija, ispuna mrežu Ulica, a njezine se ulice spajaju s glavnim cestama pravim raskrižjima." },
            ["ro-RO"] = new[] { "Umplere", "Niciunul", "Umple fiecare cvartal dintre drumurile principale ale acestui model cu un al doilea model. Drumurile principale folosesc rețeaua Bulevard, umplerea rețeaua Stradă, iar străzile ei se leagă de drumurile principale prin intersecții reale." },
            ["el-GR"] = new[] { "Πλήρωση", "Κανένα", "Γεμίζει κάθε οικοδομικό τετράγωνο ανάμεσα στους κύριους δρόμους αυτού του μοτίβου με ένα δεύτερο μοτίβο. Οι κύριοι δρόμοι χρησιμοποιούν το δίκτυο Λεωφόρος, η πλήρωση το δίκτυο Οδός, και οι δρόμοι της ενώνονται με τους κύριους με πραγματικούς κόμβους." },
            ["tr-TR"] = new[] { "Dolgu", "Yok", "Bu desenin ana yolları arasındaki her bloğu ikinci bir desenle doldurur. Ana yollar Bulvar ağını, dolgu Cadde ağını kullanır ve dolgunun yolları ana yollara gerçek kavşaklarla bağlanır." },
            ["id-ID"] = new[] { "Isian", "Tidak ada", "Mengisi setiap blok di antara jalan utama pola ini dengan pola kedua. Jalan utama memakai jaringan Avenue, isian memakai jaringan Jalan, dan jalan-jalannya tersambung ke jalan utama dengan persimpangan sungguhan." },
            ["fil-PH"] = new[] { "Laman", "Wala", "Pinupuno ang bawat bloke sa pagitan ng mga pangunahing daan ng pattern na ito ng ikalawang pattern. Ginagamit ng mga pangunahing daan ang network na Avenue, ng laman ang network na Kalye, at kumokonekta ang mga kalye nito sa pangunahing daan sa tunay na mga interseksyon." },
            ["hi-IN"] = new[] { "भराव", "कोई नहीं", "इस पैटर्न की मुख्य सड़कों के बीच हर ब्लॉक को दूसरे पैटर्न से भरता है। मुख्य सड़कें एवेन्यू नेटवर्क, भराव स्ट्रीट नेटवर्क इस्तेमाल करता है, और उसकी सड़कें असली चौराहों से मुख्य सड़कों से जुड़ती हैं।" },
            ["ar-SA"] = new[] { "التعبئة", "لا شيء", "يملأ كل مربع بين الطرق الرئيسية لهذا النمط بنمط ثانٍ. تستخدم الطرق الرئيسية شبكة الجادة، والتعبئة شبكة الشارع، وتتصل شوارعها بالطرق الرئيسية بتقاطعات حقيقية." },
            ["fa-IR"] = new[] { "پرکردن", "هیچ", "هر بلوک میان راه‌های اصلی این الگو را با الگوی دوم پر می‌کند. راه‌های اصلی از شبکهٔ بلوار و پرکردن از شبکهٔ خیابان استفاده می‌کند و خیابان‌هایش با تقاطع‌های واقعی به راه‌های اصلی می‌پیوندند." },
            ["ab-GE"] = new[] { "Аҭәара", "Акгьы", "Ари ашаблон ихадоу амҩақәа рыбжьара аквартал зегь ҩбатәи ашаблон ала иҭнанаҵоит. Ихадоу амҩақәа Апроспект аҳәаа рхы иадырхәоит, аҭәара — Амҩа аҳәаа." },
        };
    }
}
