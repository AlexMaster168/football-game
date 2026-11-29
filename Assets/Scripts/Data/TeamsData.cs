using System.Collections.Generic;

namespace FD
{
    /// <summary>
    /// Дополнительные сборные (вне ЧМ-2026), клубы и тренеры. Сезон 2025/26, рейтинги оценочные.
    /// </summary>
    public static class TeamsData
    {
        // ---------------------------------------------------------------- сборные вне ЧМ
        // название, код, конфедерация, рейтинг (пересчитывается по составу), пул имён, форма, запасная форма
        public static readonly string[,] ExtraNations =
        {
            { "Польша", "POL", "УЕФА", "77", "slavic", "#F2F2F2", "#DC143C" },
            { "Швеция", "SWE", "УЕФА", "79", "nordic", "#FECC02", "#006AA7" },
            { "Сербия", "SRB", "УЕФА", "78", "slavic", "#C6363C", "#FFFFFF" },
            { "Нигерия", "NGA", "КАФ", "78", "african", "#008751", "#FFFFFF" },
            { "Камерун", "CMR", "КАФ", "75", "african", "#007A5E", "#CE1126" },
            { "Грузия", "GEO", "УЕФА", "75", "slavic", "#F2F2F2", "#E8112D" },
            { "Венгрия", "HUN", "УЕФА", "75", "slavic", "#CE2939", "#FFFFFF" },
            { "Уэльс", "WAL", "УЕФА", "74", "english", "#C8102E", "#00B140" },
            { "Чехия", "CZE", "УЕФА", "75", "slavic", "#D7141A", "#FFFFFF" },
            { "Греция", "GRE", "УЕФА", "75", "latin", "#0D5EAF", "#FFFFFF" },
            { "Ирландия", "IRL", "УЕФА", "73", "english", "#169B62", "#FFFFFF" },
            { "Словакия", "SVK", "УЕФА", "75", "slavic", "#0B4EA2", "#FFFFFF" },
            { "Румыния", "ROU", "УЕФА", "74", "latin", "#FCD116", "#002B7F" },
            { "Словения", "SVN", "УЕФА", "74", "slavic", "#F2F2F2", "#005DA4" },
            { "Мали", "MLI", "КАФ", "73", "african", "#FCD116", "#14B53A" },
            { "Чили", "CHI", "КОНМЕБОЛ", "73", "latin", "#D52B1E", "#FFFFFF" },
        };

        public static readonly Dictionary<string, string[]> ExtraSquads = new Dictionary<string, string[]>
        {
            { "POL", new[] {
                "Łukasz Skorupski|GK|78||Bologna", "Marcin Bułka|GK|78||Neom", "Kamil Grabara|GK|77||Wolfsburg",
                "Jan Bednarek|DEF|75|62 40 60 55 76|Porto", "Jakub Kiwior|DEF|77|70 45 68 64 77|Porto", "Przemysław Wiśniewski|DEF|72|64 38 58 52 73|Spezia",
                "Matty Cash|DEF|78|80 60 72 74 75|Aston Villa", "Nicola Zalewski|DEF|76|80 64 72 78 66|Atalanta", "Paweł Dawidowicz|DEF|72|60 40 60 52 73|Verona",
                "Piotr Zieliński|MID|81|68 76 84 82 64|Inter", "Sebastian Szymański|MID|78|72 74 80 80 52|Rennes", "Jakub Moder|MID|73|64 64 72 70 68|Feyenoord",
                "Bartosz Slisz|MID|72|66 58 70 68 72|Atlanta United", "Jakub Kamiński|MID|74|80 70 70 76 50|Köln", "Kacper Urbański|MID|72|72 64 72 76 48|Bologna",
                "Robert Lewandowski|FWD|86|72 89 78 82 40|Barcelona", "Krzysztof Piątek|FWD|74|70 77 58 66 36|Al-Duhail", "Karol Świderski|FWD|73|72 74 62 70 38|Panathinaikos",
                "Adam Buksa|FWD|71|66 73 56 62 40|Udinese" } },
            { "SWE", new[] {
                "Viktor Johansson|GK|75||Stoke City", "Robin Olsen|GK|73||Malmö",
                "Victor Lindelöf|DEF|77|64 45 72 64 78|Aston Villa", "Isak Hien|DEF|79|76 40 64 60 80|Atalanta", "Gabriel Gudmundsson|DEF|76|80 55 70 72 73|Leeds United",
                "Emil Holm|DEF|75|80 55 68 68 72|Juventus", "Carl Starfelt|DEF|73|64 40 60 55 74|Celta Vigo",
                "Lucas Bergvall|MID|77|74 66 76 80 64|Tottenham Hotspur", "Yasin Ayari|MID|75|72 66 74 76 66|Brighton", "Mattias Svanberg|MID|75|68 70 76 74 64|Wolfsburg",
                "Jesper Karlström|MID|72|60 58 72 66 72|Udinese", "Hugo Larsson|MID|77|72 68 76 76 70|Eintracht Frankfurt", "Dejan Kulusevski|MID|82|74 78 82 84 52|Tottenham Hotspur",
                "Alexander Isak|FWD|87|86 88 74 86 38|Liverpool", "Viktor Gyökeres|FWD|86|84 88 68 80 42|Arsenal", "Anthony Elanga|FWD|79|92 74 72 80 40|Newcastle United",
                "Roony Bardghji|FWD|74|80 70 70 80 32|Barcelona" } },
            { "SRB", new[] {
                "Predrag Rajković|GK|76||Al-Ittihad", "Đorđe Petrović|GK|76||Bournemouth",
                "Strahinja Pavlović|DEF|79|66 50 66 58 81|Milan", "Nikola Milenković|DEF|80|62 50 62 56 82|Nottingham Forest", "Miloš Veljković|DEF|73|62 40 62 55 74|Red Star",
                "Kosta Nedeljković|DEF|72|80 50 64 68 68|RB Leipzig", "Strahinja Eraković|DEF|72|66 40 60 55 73|Zenit",
                "Sergej Milinković-Savić|MID|81|64 78 80 76 72|Al-Hilal", "Saša Lukić|MID|76|64 64 74 70 74|Fulham", "Ivan Ilić|MID|75|66 66 76 74 64|Torino",
                "Lazar Samardžić|MID|77|70 74 80 80 48|Atalanta", "Andrija Živković|MID|74|76 70 76 76 50|PAOK", "Nemanja Gudelj|MID|73|60 64 72 64 72|Sevilla",
                "Dušan Vlahović|FWD|82|76 85 66 76 38|Juventus", "Aleksandar Mitrović|FWD|79|62 84 64 68 42|Al-Rayyan", "Luka Jović|FWD|73|68 76 62 70 34|AEK Athens",
                "Dušan Tadić|FWD|76|62 74 82 78 40|Al-Wahda" } },
            { "NGA", new[] {
                "Stanley Nwabali|GK|72||Chippa United", "Maduka Okoye|GK|73||Udinese",
                "William Troost-Ekong|DEF|75|64 45 62 55 76|Al-Kholood", "Calvin Bassey|DEF|77|76 45 64 64 77|Fulham", "Ola Aina|DEF|78|82 55 70 72 75|Nottingham Forest",
                "Semi Ajayi|DEF|73|64 50 60 55 74|Hull City", "Bright Osayi-Samuel|DEF|74|84 55 66 72 70|Fenerbahçe",
                "Wilfred Ndidi|MID|78|68 62 72 70 79|Beşiktaş", "Alex Iwobi|MID|78|76 72 78 80 60|Fulham", "Frank Onyeka|MID|74|72 62 70 70 72|Augsburg",
                "Raphael Onyedika|MID|76|68 64 74 72 76|Club Brugge",
                "Victor Osimhen|FWD|86|86 87 66 80 40|Galatasaray", "Ademola Lookman|FWD|84|86 82 76 86 38|Atalanta", "Samuel Chukwueze|FWD|77|88 74 72 82 34|Fulham",
                "Victor Boniface|FWD|79|78 80 66 76 40|Werder Bremen", "Moses Simon|FWD|76|86 70 74 80 38|Paris FC" } },
            { "CMR", new[] {
                "André Onana|GK|80||Trabzonspor", "Devis Epassy|GK|70||Abha",
                "Christopher Wooh|DEF|73|74 40 60 58 74|Spartak Moscow", "Nouhou Tolo|DEF|72|80 45 60 64 72|Seattle Sounders", "Jean-Charles Castelletto|DEF|73|64 45 60 55 74|Nantes",
                "Harold Moukoudi|DEF|72|66 40 58 52 73|AEK Athens", "Enzo Ebosse|DEF|72|72 45 62 60 71|Udinese",
                "André-Frank Zambo Anguissa|MID|81|74 66 76 78 80|Napoli", "Carlos Baleba|MID|79|76 62 74 76 77|Brighton", "Martin Hongla|MID|72|66 58 70 66 72|Granada",
                "Olivier Kemen|MID|70|72 60 68 70 64|Kayserispor",
                "Bryan Mbeumo|FWD|83|84 82 78 84 44|Manchester United", "Vincent Aboubakar|FWD|74|68 78 62 68 36|Neftçi", "Karl Toko Ekambi|FWD|72|78 72 62 72 34|Al-Ettifaq",
                "Frank Magri|FWD|72|74 74 56 66 36|Toulouse", "Christian Bassogog|FWD|70|84 64 62 72 32|Shanghai Shenhua" } },
            { "GEO", new[] {
                "Giorgi Mamardashvili|GK|82||Liverpool", "Luka Gugeshashvili|GK|70||Qarabağ",
                "Guram Kashia|DEF|72|58 45 62 55 74|Slovan Bratislava", "Luka Lochoshvili|DEF|73|66 40 58 55 74|Cremonese", "Otar Kakabadze|DEF|73|76 55 66 66 71|Cracovia",
                "Lasha Dvali|DEF|70|58 40 55 50 72|APOEL", "Giorgi Gocholeishvili|DEF|71|80 50 62 66 68|Hamburger SV",
                "Giorgi Chakvetadze|MID|74|72 70 74 80 45|Watford", "Otar Kiteishvili|MID|75|66 70 78 76 56|Sturm Graz", "Anzor Mekvabishvili|MID|72|64 58 70 66 72|Universitatea Craiova",
                "Giorgi Kochorashvili|MID|73|66 64 72 70 70|Sporting CP",
                "Khvicha Kvaratskhelia|FWD|87|88 82 82 90 40|Paris Saint-Germain", "Georges Mikautadze|FWD|80|80 82 70 80 36|Villarreal", "Zuriko Davitashvili|FWD|75|82 72 70 80 36|Saint-Étienne",
                "Budu Zivzivadze|FWD|71|72 74 56 64 36|Heidenheim" } },
            { "HUN", new[] {
                "Péter Gulácsi|GK|79||RB Leipzig", "Dénes Dibusz|GK|73||Ferencváros",
                "Willi Orbán|DEF|79|60 55 66 58 81|RB Leipzig", "Attila Szalai|DEF|75|66 45 64 58 76|Hoffenheim", "Milos Kerkez|DEF|80|86 60 74 76 76|Liverpool",
                "Loïc Négo|DEF|72|80 55 64 66 68|Le Havre", "Bendegúz Bolla|DEF|72|80 55 64 68 68|Rapid Wien",
                "Dominik Szoboszlai|MID|85|80 82 84 82 66|Liverpool", "András Schäfer|MID|74|70 66 72 72 70|Union Berlin", "Ádám Nagy|MID|71|60 58 70 64 70|Spezia",
                "Callum Styles|MID|72|72 62 70 70 66|Millwall",
                "Roland Sallai|FWD|77|82 74 72 78 50|Galatasaray", "Barnabás Varga|FWD|74|70 76 56 64 40|Ferencváros", "Dániel Gazdag|FWD|72|70 72 72 74 40|Columbus Crew" } },
            { "WAL", new[] {
                "Karl Darlow|GK|72||Leeds United", "Danny Ward|GK|70||Leicester City",
                "Ben Davies|DEF|74|66 50 68 62 75|Tottenham Hotspur", "Joe Rodon|DEF|76|66 40 62 55 77|Leeds United", "Chris Mepham|DEF|72|64 40 58 55 73|Sunderland",
                "Neco Williams|DEF|76|80 55 70 72 73|Nottingham Forest", "Connor Roberts|DEF|72|72 55 66 64 70|Burnley",
                "Ethan Ampadu|MID|76|66 55 70 66 77|Leeds United", "Harry Wilson|MID|78|74 78 78 80 45|Fulham", "Jordan James|MID|73|72 66 70 72 66|Leicester City",
                "Brennan Johnson|FWD|79|88 76 70 78 42|Tottenham Hotspur", "Daniel James|FWD|75|92 68 68 76 38|Leeds United", "Kieffer Moore|FWD|71|58 74 58 60 50|Wrexham",
                "Mark Harris|FWD|69|72 70 56 64 36|Oxford United" } },
            { "CZE", new[] {
                "Matěj Kovář|GK|76||PSV", "Jindřich Staněk|GK|74||Slavia Prague",
                "Vladimír Coufal|DEF|75|72 50 68 64 74|Hoffenheim", "Ladislav Krejčí|DEF|77|68 60 68 62 77|Wolverhampton", "Robin Hranáč|DEF|74|66 40 58 55 75|Hoffenheim",
                "David Jurásek|DEF|72|78 55 64 66 68|Slavia Prague", "Tomáš Holeš|DEF|72|64 50 60 58 73|Slavia Prague",
                "Tomáš Souček|MID|78|62 74 70 66 76|West Ham United", "Lukáš Provod|MID|75|74 70 74 76 58|Slavia Prague", "Pavel Šulc|MID|76|74 74 72 78 50|Lyon",
                "Michal Sadílek|MID|73|74 62 70 70 70|Slavia Prague",
                "Patrik Schick|FWD|82|68 85 66 76 36|Bayer Leverkusen", "Adam Hložek|FWD|76|78 74 68 76 40|Hoffenheim", "Mojmír Chytil|FWD|72|72 73 58 66 38|Slavia Prague",
                "Tomáš Chorý|FWD|73|62 75 58 62 45|Slavia Prague" } },
            { "GRE", new[] {
                "Odysseas Vlachodimos|GK|75||Sevilla", "Konstantinos Tzolakis|GK|75||Olympiacos",
                "Konstantinos Mavropanos|DEF|76|66 45 60 55 77|West Ham United", "Panagiotis Retsos|DEF|74|66 45 64 58 75|Olympiacos", "Konstantinos Tsimikas|DEF|76|80 55 76 72 72|Roma",
                "Konstantinos Koulierakis|DEF|75|68 40 62 58 75|Wolfsburg", "Giorgos Vagiannidis|DEF|72|80 50 64 66 69|Sporting CP",
                "Manolis Siopis|MID|72|62 55 68 64 73|Cardiff City", "Petros Mantalos|MID|72|62 68 76 74 50|AEK Athens", "Christos Mouzakitis|MID|72|72 60 72 74 60|Olympiacos",
                "Dimitris Kourbelis|MID|71|62 55 68 62 72|Panathinaikos",
                "Christos Tzolis|FWD|80|86 78 74 84 36|Club Brugge", "Vangelis Pavlidis|FWD|80|74 82 70 74 40|Benfica", "Fotis Ioannidis|FWD|75|70 77 62 70 40|Sporting CP",
                "Anastasios Bakasetas|FWD|73|62 72 76 74 50|Panathinaikos", "Giorgos Masouras|FWD|72|80 70 66 74 40|Olympiacos" } },
            { "IRL", new[] {
                "Caoimhín Kelleher|GK|80||Brentford", "Gavin Bazunu|GK|72||Standard Liège",
                "Nathan Collins|DEF|77|72 45 64 58 78|Brentford", "Dara O'Shea|DEF|74|66 45 62 58 75|Ipswich Town", "Jake O'Brien|DEF|74|72 45 58 55 75|Everton",
                "Matt Doherty|DEF|72|72 60 70 66 70|Wolverhampton", "Séamus Coleman|DEF|69|62 50 64 60 70|Everton",
                "Josh Cullen|MID|72|62 55 72 66 72|Burnley", "Jayson Molumby|MID|71|68 58 68 66 70|West Bromwich Albion", "Jason Knight|MID|72|72 62 70 70 66|Bristol City",
                "Finn Azaz|MID|73|70 70 74 76 52|Southampton",
                "Evan Ferguson|FWD|76|70 78 64 70 40|Roma", "Troy Parrott|FWD|76|74 78 62 72 38|AZ Alkmaar", "Chiedozie Ogbene|FWD|72|90 66 60 72 40|Ipswich Town",
                "Adam Idah|FWD|73|72 74 58 66 40|Celtic" } },
            { "SVK", new[] {
                "Martin Dúbravka|GK|76||Burnley", "Henrich Ravas|GK|70||New England Revolution",
                "Milan Škriniar|DEF|81|68 45 66 60 83|Fenerbahçe", "Dávid Hancko|DEF|81|74 55 72 66 81|Atlético Madrid", "Denis Vavro|DEF|74|62 40 58 52 75|Wolfsburg",
                "Ľubomír Šatka|DEF|71|60 40 58 52 72|Samsunspor", "Peter Pekarík|DEF|68|62 45 62 58 68|Hertha BSC",
                "Stanislav Lobotka|MID|83|66 62 86 84 76|Napoli", "Ondrej Duda|MID|75|66 72 76 74 60|Verona", "Juraj Kucka|MID|71|60 66 66 62 70|Slovan Bratislava",
                "Leo Sauer|MID|70|82 64 64 74 36|NAC Breda",
                "Lukáš Haraslín|FWD|75|80 74 70 78 36|Sparta Prague", "David Strelec|FWD|73|72 74 58 66 38|Middlesbrough", "Ivan Schranz|FWD|72|78 72 62 70 36|Slavia Prague",
                "Róbert Boženík|FWD|71|66 72 56 62 40|Boavista" } },
            { "ROU", new[] {
                "Horațiu Moldovan|GK|74||Sassuolo", "Florin Niță|GK|72||Gaziantep",
                "Radu Drăgușin|DEF|78|72 40 60 55 79|Tottenham Hotspur", "Andrei Burcă|DEF|73|60 45 60 52 74|Baniyas", "Andrei Rațiu|DEF|76|80 60 70 72 72|Rayo Vallecano",
                "Nicușor Bancu|DEF|72|70 55 68 64 70|Universitatea Craiova", "Vasile Mogoș|DEF|69|70 45 60 58 68|CFR Cluj",
                "Răzvan Marin|MID|75|62 72 76 70 62|AEK Athens", "Nicolae Stanciu|MID|75|60 74 78 76 50|Genoa", "Marius Marin|MID|72|62 55 68 62 72|Pisa",
                "Darius Olaru|MID|72|70 66 70 72 60|FCSB",
                "Dennis Man|FWD|75|78 74 72 78 38|PSV", "Valentin Mihăilă|FWD|73|84 68 66 76 36|Çaykur Rizespor", "Ianis Hagi|FWD|73|68 70 76 78 40|Alanyaspor",
                "Denis Drăguș|FWD|71|72 72 58 64 40|Gaziantep" } },
            { "SVN", new[] {
                "Jan Oblak|GK|86||Atlético Madrid", "Vid Belec|GK|70||APOEL",
                "Jaka Bijol|DEF|78|64 45 64 55 79|Leeds United", "Vanja Drkušić|DEF|73|66 40 58 55 74|Zenit", "Žan Karničnik|DEF|72|76 50 64 64 70|Celje",
                "Erik Janža|DEF|70|72 55 66 64 68|Górnik Zabrze", "Petar Stojanović|DEF|72|76 50 66 66 70|Sampdoria",
                "Timi Max Elšnik|MID|73|66 64 72 70 70|Red Star", "Adam Gnezda Čerin|MID|73|66 62 72 70 72|Panathinaikos", "Jon Gorenc Stanković|MID|72|60 60 70 64 73|Sturm Graz",
                "Jasmin Kurtić|MID|68|58 62 68 64 66|Südtirol",
                "Benjamin Šeško|FWD|81|82 82 64 74 40|Manchester United", "Andraž Šporar|FWD|72|72 73 62 68 36|Alanyaspor", "Žan Vipotnik|FWD|71|72 72 56 64 38|Swansea City",
                "Jan Mlakar|FWD|69|70 70 62 68 38|Pisa" } },
            { "MLI", new[] {
                "Djigui Diarra|GK|72||Young Africans", "Mamadou Samassa|GK|70||Sivasspor",
                "Hamari Traoré|DEF|73|74 55 68 64 71|Paris FC", "Boubakar Kouyaté|DEF|71|62 45 58 52 72|Montpellier", "Falaye Sacko|DEF|70|74 45 62 60 69|Montpellier",
                "Sikou Niakaté|DEF|73|68 40 60 55 74|Braga",
                "Yves Bissouma|MID|78|72 64 74 76 78|Tottenham Hotspur", "Amadou Haidara|MID|76|72 64 74 74 72|RB Leipzig", "Lassana Coulibaly|MID|74|72 62 70 70 72|Lecce",
                "Mohamed Camara|MID|74|70 58 70 68 74|Al-Sadd", "Kamory Doumbia|MID|72|72 66 70 74 50|Brest",
                "El Bilal Touré|FWD|74|80 75 60 70 36|Beşiktaş", "Lassine Sinayoko|FWD|73|80 72 64 72 40|Auxerre", "Dorgeles Nene|FWD|73|84 70 66 76 36|Fenerbahçe" } },
            { "CHI", new[] {
                "Gabriel Arias|GK|72||Racing Club", "Brayan Cortés|GK|71||Peñarol",
                "Guillermo Maripán|DEF|74|62 45 60 55 75|Torino", "Gabriel Suazo|DEF|73|76 50 68 66 70|Sevilla", "Paulo Díaz|DEF|73|68 45 60 55 74|River Plate",
                "Benjamín Kuscevic|DEF|70|62 40 56 52 71|Fortaleza", "Mauricio Isla|DEF|67|66 50 64 62 65|Colo-Colo",
                "Erick Pulgar|MID|74|58 66 74 66 72|Flamengo", "Rodrigo Echeverría|MID|71|66 58 70 66 70|León", "Darío Osorio|MID|74|82 70 68 78 42|Midtjylland",
                "Charles Aránguiz|MID|70|56 64 72 68 66|Universidad de Chile",
                "Alexis Sánchez|FWD|75|62 76 76 78 40|Sevilla", "Ben Brereton Díaz|FWD|72|78 72 58 66 42|Derby County", "Lucas Cepeda|FWD|72|82 68 66 76 34|Colo-Colo",
                "Eduardo Vargas|FWD|68|66 70 62 66 36|Nacional" } },
        };

        // ---------------------------------------------------------------- клубы
        // название, имя клуба в данных игроков, код, страна, форма, запасная форма, пул имён для запасных
        public static readonly string[,] Clubs =
        {
            { "Реал Мадрид", "Real Madrid", "RMA", "Испания", "#F5F5F5", "#1C2C5B", "latin" },
            { "Барселона", "Barcelona", "BAR", "Испания", "#A50044", "#EDBB00", "latin" },
            { "Атлетико Мадрид", "Atlético Madrid", "ATM", "Испания", "#CB3524", "#1C2C5B", "latin" },
            { "Манчестер Сити", "Manchester City", "MCI", "Англия", "#6CABDD", "#1C2C5B", "english" },
            { "Ливерпуль", "Liverpool", "LIV", "Англия", "#C8102E", "#F6EB61", "english" },
            { "Арсенал", "Arsenal", "ARS", "Англия", "#EF0107", "#F5F5F5", "english" },
            { "Челси", "Chelsea", "CHE", "Англия", "#034694", "#F5F5F5", "english" },
            { "Манчестер Юнайтед", "Manchester United", "MUN", "Англия", "#DA291C", "#F5F5F5", "english" },
            { "Тоттенхэм", "Tottenham Hotspur", "TOT", "Англия", "#F5F5F5", "#132257", "english" },
            { "Ньюкасл", "Newcastle United", "NEW", "Англия", "#241F20", "#F5F5F5", "english" },
            { "Астон Вилла", "Aston Villa", "AVL", "Англия", "#670E36", "#95BFE5", "english" },
            { "Бавария", "Bayern Munich", "BAY", "Германия", "#DC052D", "#F5F5F5", "nordic" },
            { "Боруссия Дортмунд", "Borussia Dortmund", "BVB", "Германия", "#FDE100", "#111111", "nordic" },
            { "Байер Леверкузен", "Bayer Leverkusen", "B04", "Германия", "#E32221", "#111111", "nordic" },
            { "ПСЖ", "Paris Saint-Germain", "PSG", "Франция", "#004170", "#DA291C", "french" },
            { "Марсель", "Marseille", "OLM", "Франция", "#F5F5F5", "#2FAEE0", "french" },
            { "Интер", "Inter", "INT", "Италия", "#0068A8", "#111111", "italian" },
            { "Милан", "Milan", "ACM", "Италия", "#FB090B", "#111111", "italian" },
            { "Ювентус", "Juventus", "JUV", "Италия", "#111111", "#F5F5F5", "italian" },
            { "Наполи", "Napoli", "NAP", "Италия", "#12A0D7", "#F5F5F5", "italian" },
            { "Бенфика", "Benfica", "SLB", "Португалия", "#E83030", "#F5F5F5", "latin" },
            { "Спортинг", "Sporting CP", "SCP", "Португалия", "#008057", "#F5F5F5", "latin" },
            { "Галатасарай", "Galatasaray", "GAL", "Турция", "#A90432", "#FDB912", "turkish" },
            { "Фенербахче", "Fenerbahçe", "FEN", "Турция", "#FFED00", "#163962", "turkish" },
            { "Аль-Хиляль", "Al-Hilal", "HIL", "Саудовская Аравия", "#0057B8", "#F5F5F5", "arabic" },
            { "Аль-Наср", "Al-Nassr", "NSR", "Саудовская Аравия", "#FCD116", "#1F3A93", "arabic" },
            { "Интер Майами", "Inter Miami", "MIA", "США", "#F7B5CD", "#231F20", "latin" },
            { "Шахтёр", "Shakhtar Donetsk", "SHA", "Украина", "#F26522", "#111111", "slavic" },
            { "Динамо Киев", "Dynamo Kyiv", "DYN", "Украина", "#F5F5F5", "#0057B8", "slavic" },
            { "Полесье", "Polissya Zhytomyr", "PLS", "Украина", "#2E7D32", "#F5F5F5", "slavic" },
            { "Кривбасс", "Kryvbas", "KRY", "Украина", "#E30613", "#F5F5F5", "slavic" },
        };

        /// <summary>
        /// Игроки клубов, которых нет в составах сборных. Формат: "Имя|ПОЗ|ОВР|СКО УДР ПАС ДРБ ЗАЩ|КОД_СТРАНЫ".
        /// Если игрок с таким именем уже есть в базе — строка пропускается.
        /// </summary>
        public static readonly Dictionary<string, string[]> ClubExtra = new Dictionary<string, string[]>
        {
            { "Al-Nassr", new[] {
                "Iñigo Martínez|DEF|80|60 55 72 60 81|ESP", "Marcelo Brozović|MID|80|62 70 82 76 74|CRO", "Kingsley Coman|FWD|81|90 74 74 84 36|FRA",
                "Mohamed Simakan|DEF|79|80 50 66 66 79|FRA", "Wesley|FWD|74|86 70 64 78 34|BRA" } },
            { "Inter Miami", new[] {
                "Luis Suárez|FWD|78|58 82 76 74 40|URU", "Sergio Busquets|MID|76|40 55 82 72 70|ESP", "Jordi Alba|DEF|76|72 62 80 76 66|ESP",
                "Tadeo Allende|FWD|74|84 72 64 76 34|ARG", "Maximiliano Falcón|DEF|71|66 40 56 52 72|URU" } },
            { "Bayer Leverkusen", new[] {
                "Mark Flekken|GK|79||NED", "Edmond Tapsoba|DEF|80|76 45 66 60 81|BFA", "Alejandro Grimaldo|DEF|83|80 74 84 82 72|ESP",
                "Jarell Quansah|DEF|77|70 40 62 58 78|ENG", "Exequiel Palacios|MID|81|68 70 82 80 72|ARG", "Aleix García|MID|79|60 66 82 74 70|ESP",
                "Ernest Poku|FWD|74|86 70 66 78 34|NED" } },
            { "Newcastle United", new[] {
                "Nick Pope|GK|82||ENG", "Kieran Trippier|DEF|78|66 66 82 72 74|ENG", "Dan Burn|DEF|78|56 50 66 55 80|ENG", "Sven Botman|DEF|80|64 40 66 58 82|NED",
                "Fabian Schär|DEF|79|58 60 76 64 79|SUI", "Malick Thiaw|DEF|79|74 40 62 58 80|GER", "Joelinton|MID|80|74 72 72 76 78|BRA",
                "Anthony Gordon|FWD|82|90 76 74 84 50|ENG", "Nick Woltemade|FWD|80|66 80 74 78 45|GER", "Harvey Barnes|FWD|78|84 78 70 78 40|ENG",
                "Jacob Murphy|FWD|77|82 74 74 76 50|ENG" } },
            { "Benfica", new[] {
                "Nicolás Otamendi|DEF|78|50 55 66 58 80|ARG", "António Silva|DEF|79|72 45 66 60 80|POR", "Samuel Dahl|DEF|74|78 55 68 68 70|SWE",
                "Fredrik Aursnes|MID|78|72 64 76 74 74|NOR", "Enzo Barrenechea|MID|76|60 58 74 68 74|ARG", "Richard Ríos|MID|78|76 70 74 76 74|COL",
                "Leandro Barreiro|MID|75|74 66 70 70 70|LUX" } },
            { "Marseille", new[] {
                "Gerónimo Rulli|GK|80||ARG", "Leonardo Balerdi|DEF|79|70 45 66 60 80|ARG", "Geoffrey Kondogbia|MID|76|66 60 72 70 76|CAF",
                "Mason Greenwood|FWD|82|80 85 76 82 36|ENG", "Pierre-Emerick Aubameyang|FWD|78|82 80 66 74 34|GAB", "Igor Paixão|FWD|77|86 74 70 80 36|BRA" } },
            { "Barcelona", new[] {
                "Marc-André ter Stegen|GK|85||GER", "Wojciech Szczęsny|GK|80||POL" } },
            { "Shakhtar Donetsk", new[] {
                "Dmytro Riznyk|GK|73||UKR", "Kiril Fesyun|GK|68||UKR",
                "Valeriy Bondar|DEF|74|72 40 62 58 75|UKR", "Vinícius Tobias|DEF|72|80 50 64 70 68|BRA", "Irakli Azarovi|DEF|71|74 50 64 64 69|GEO",
                "Pedro Henrique|DEF|70|72 50 62 62 69|BRA", "Marlon Santos|DEF|71|66 40 60 55 72|BRA",
                "Artem Bondarenko|MID|74|70 72 74 74 62|UKR", "Oleh Ocheretko|MID|71|68 60 70 70 66|UKR", "Marlon Gomes|MID|74|72 68 76 76 62|BRA",
                "Pedrinho|MID|75|80 72 74 82 40|BRA", "Dmytro Kryskiv|MID|70|68 66 70 70 58|UKR",
                "Kevin|FWD|76|90 72 70 82 36|BRA", "Eguinaldo|FWD|74|86 72 64 78 34|BRA", "Alisson Santana|FWD|73|84 70 66 78 34|BRA",
                "Lucas Ferreira|FWD|72|84 70 66 76 34|BRA", "Luca Meirelles|FWD|71|78 72 60 70 34|BRA" } },
            { "Dynamo Kyiv", new[] {
                "Ruslan Neshcheret|GK|72||UKR", "Valentyn Morhun|GK|66||UKR",
                "Denys Popov|DEF|72|68 45 60 55 73|UKR", "Taras Mykhavko|DEF|72|72 40 60 58 72|UKR", "Kostiantyn Vivcharenko|DEF|70|76 50 64 64 68|UKR",
                "Vladyslav Dubinchak|DEF|69|76 50 64 64 67|UKR", "Oleksandr Karavaev|DEF|69|72 55 66 64 67|UKR",
                "Mykola Mykhaylenko|MID|70|64 62 72 68 64|UKR", "Vitaliy Buyalskyi|MID|72|60 72 76 74 54|UKR", "Oleksandr Pikhalyonok|MID|72|70 70 74 74 56|UKR",
                "Valentyn Rubchynskyi|MID|71|72 66 70 74 52|UKR",
                "Nazar Voloshyn|FWD|72|80 70 68 76 40|UKR", "Vladyslav Kabaev|FWD|71|78 70 66 74 38|UKR", "Matviy Ponomarenko|FWD|71|74 73 58 66 36|UKR",
                "Eduardo Guerrero|FWD|70|74 72 56 64 36|PAN", "Shola Ogundana|FWD|69|86 66 60 72 30|NGA" } },
            { "Polissya Zhytomyr", new[] {
                "Yevhen Volynets|GK|70||UKR",
                "Eduard Sarapiy|DEF|70|66 40 58 54 71|UKR", "Serhiy Chobotenko|DEF|69|64 40 58 52 70|UKR",
                "Ruslan Babenko|MID|70|62 62 72 68 66|UKR", "Bohdan Lyednyev|MID|71|66 70 74 74 48|UKR", "Oleksandr Nazarenko|MID|71|70 68 70 72 58|UKR",
                "Oleksiy Hutsulyak|FWD|72|84 70 66 76 38|UKR" } },
        };

        // ---------------------------------------------------------------- тренеры
        // код команды -> "Имя|звёзды 1..5|стиль" (стиль: press / possession / counter / defense)
        public static readonly Dictionary<string, string> Coaches = new Dictionary<string, string>
        {
            // сборные ЧМ
            { "MEX", "Javier Aguirre|3|defense" }, { "USA", "Mauricio Pochettino|4|press" }, { "CAN", "Jesse Marsch|3|press" },
            { "PAN", "Thomas Christiansen|3|counter" }, { "HAI", "Sébastien Migné|2|counter" }, { "CUW", "Dick Advocaat|4|defense" },
            { "JPN", "Hajime Moriyasu|4|press" }, { "IRN", "Amir Ghalenoei|3|defense" }, { "UZB", "Fabio Cannavaro|3|defense" },
            { "KOR", "Hong Myung-bo|3|counter" }, { "JOR", "Jamal Sellami|3|counter" }, { "AUS", "Tony Popovic|3|defense" },
            { "QAT", "Julen Lopetegui|4|possession" }, { "KSA", "Hervé Renard|4|press" }, { "IRQ", "Graham Arnold|3|defense" },
            { "MAR", "Walid Regragui|4|defense" }, { "TUN", "Sami Trabelsi|2|defense" }, { "EGY", "Hossam Hassan|3|counter" },
            { "ALG", "Vladimir Petković|3|possession" }, { "GHA", "Otto Addo|2|counter" }, { "CPV", "Bubista|2|counter" },
            { "RSA", "Hugo Broos|3|defense" }, { "SEN", "Pape Thiaw|3|press" }, { "CIV", "Emerse Faé|3|counter" },
            { "COD", "Sébastien Desabre|3|defense" }, { "ARG", "Lionel Scaloni|5|possession" }, { "BRA", "Carlo Ancelotti|5|counter" },
            { "ECU", "Sebastián Beccacece|3|press" }, { "URU", "Marcelo Bielsa|4|press" }, { "COL", "Néstor Lorenzo|3|possession" },
            { "PAR", "Gustavo Alfaro|3|defense" }, { "NZL", "Darren Bazeley|2|defense" }, { "ENG", "Thomas Tuchel|5|press" },
            { "FRA", "Didier Deschamps|5|defense" }, { "CRO", "Zlatko Dalić|4|possession" }, { "POR", "Roberto Martínez|4|possession" },
            { "NOR", "Ståle Solbakken|3|counter" }, { "GER", "Julian Nagelsmann|4|press" }, { "NED", "Ronald Koeman|4|possession" },
            { "ESP", "Luis de la Fuente|5|possession" }, { "BEL", "Rudi Garcia|3|counter" }, { "AUT", "Ralf Rangnick|4|press" },
            { "SUI", "Murat Yakin|3|defense" }, { "SCO", "Steve Clarke|3|defense" }, { "ITA", "Gennaro Gattuso|3|press" },
            { "TUR", "Vincenzo Montella|4|possession" }, { "UKR", "Serhiy Rebrov|3|counter" }, { "DEN", "Brian Riemer|3|press" },
            // сборные вне ЧМ
            { "POL", "Jan Urban|3|counter" }, { "SWE", "Graham Potter|4|possession" }, { "SRB", "Veljko Paunović|3|press" },
            { "NGA", "Éric Chelle|3|counter" }, { "CMR", "David Pagou|2|counter" }, { "GEO", "Willy Sagnol|3|defense" },
            { "HUN", "Marco Rossi|3|defense" }, { "WAL", "Craig Bellamy|3|press" }, { "CZE", "Miroslav Koubek|2|defense" },
            { "GRE", "Ivan Jovanović|3|defense" }, { "IRL", "Heimir Hallgrímsson|3|defense" }, { "SVK", "Francesco Calzona|3|possession" },
            { "ROU", "Mircea Lucescu|4|possession" }, { "SVN", "Matjaž Kek|3|defense" }, { "MLI", "Tom Saintfiet|2|counter" },
            { "CHI", "Nicolás Córdova|2|possession" },
            // клубы
            { "RMA", "Xabi Alonso|4|possession" }, { "BAR", "Hansi Flick|5|press" }, { "ATM", "Diego Simeone|5|defense" },
            { "MCI", "Pep Guardiola|5|possession" }, { "LIV", "Arne Slot|5|press" }, { "ARS", "Mikel Arteta|5|press" },
            { "CHE", "Enzo Maresca|4|possession" }, { "MUN", "Rúben Amorim|3|counter" }, { "TOT", "Thomas Frank|4|press" },
            { "NEW", "Eddie Howe|4|press" }, { "AVL", "Unai Emery|4|counter" }, { "BAY", "Vincent Kompany|4|press" },
            { "BVB", "Niko Kovač|3|counter" }, { "B04", "Kasper Hjulmand|3|possession" }, { "PSG", "Luis Enrique|5|press" },
            { "OLM", "Roberto De Zerbi|4|possession" }, { "INT", "Cristian Chivu|3|counter" }, { "ACM", "Massimiliano Allegri|4|defense" },
            { "JUV", "Luciano Spalletti|4|possession" }, { "NAP", "Antonio Conte|5|defense" }, { "SLB", "José Mourinho|5|defense" },
            { "SCP", "Rui Borges|3|counter" }, { "GAL", "Okan Buruk|3|press" }, { "FEN", "Domenico Tedesco|3|counter" },
            { "HIL", "Simone Inzaghi|5|counter" }, { "NSR", "Jorge Jesus|4|press" }, { "MIA", "Javier Mascherano|2|possession" },
            { "SHA", "Arda Turan|3|possession" }, { "DYN", "Oleksandr Shovkovskyi|2|counter" }, { "PLS", "Ruslan Rotan|3|press" },
            { "KRY", "Patrick van Leeuwen|2|counter" },
        };
    }
}
