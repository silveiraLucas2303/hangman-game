Console.CursorVisible = false;

Random random = new Random();
int randomNumber = random.Next(0, 499);

string[] wordsToChoice =
{
    "abacate", "caderno", "elefante", "girassol", "janela", "martelo", "nuvem", "oceano", "ponte", "queijo",
    "relampago", "sorriso", "tartaruga", "universo", "violao", "xadrez", "zebra", "bussola", "castelo", "diamante",
    "espelho", "foguete", "geleia", "horizonte", "ilha", "jacare", "lanterna", "montanha", "navio", "orquestra",
    "piramide", "quadro", "rio", "sombra", "telefone", "urso", "vento", "xarope", "zoologico", "amizade",
    "borboleta", "cachoeira", "deserto", "estrela", "floresta", "guitarra", "harmonia", "igreja", "jardim", "labirinto",
    "misterio", "neblina", "oasis", "planeta", "quimica", "relogio", "selva", "tempestade", "urna", "viagem",
    "xilogravura", "zangao", "alegria", "brisa", "caverna", "dragao", "eclipse", "fonte", "gaviao", "hipopotamo",
    "ima", "javali", "lagoa", "memoria", "ninho", "onda", "palacio", "quebra", "raio", "semente",
    "tesouro", "vale", "xaxim", "zircao", "ancora", "balao", "ciclo", "duna", "enigma", "farol",
    "geleira", "harpa", "inverno", "jipe", "leopardo", "moeda", "neve", "outono", "passaro", "quintal",
    "rocha", "sol", "trilha", "xale", "zumbido", "abismo", "bateria", "colina", "delfim", "esfera",
    "faisca", "gelo", "hotel", "iris", "joia", "lua", "mapa", "norte", "ouro", "pena",
    "rosa", "sino", "terra", "uva", "vela", "zero", "arco", "bambu", "coroa", "dado",
    "eco", "folha", "gato", "hora", "jogo", "lobo", "muro", "noite", "ovo", "pato",
    "quase", "rua", "sapo", "teto", "vida", "zelo", "acaso", "barco", "canto", "dedo",
    "elmo", "fada", "gema", "heroi", "item", "jato", "lupa", "mesa", "nota", "osso",
    "piao", "rede", "seda", "taco", "uso", "vaca", "xote", "zona", "afeto", "bloco",
    "cabo", "dica", "eixo", "foco", "gol", "isca", "juba", "lama", "mao", "nado",
    "oca", "peao", "rico", "saco", "tela", "urubu", "vao", "xilofone", "zumbi", "agil",
    "bravo", "calmo", "doce", "eterno", "fiel", "grave", "habil", "imenso", "jovem", "livre",
    "manso", "nobre", "otimo", "puro", "quieto", "rapido", "sabio", "tenue", "util", "vago",
    "ziguezague", "altura", "borda", "centro", "divisa", "entrada", "faixa", "grade", "haste", "inicio",
    "junta", "limite", "margem", "nucleo", "orla", "ponta", "raiz", "superficie", "topo", "umbral",
    "vertice", "zenite", "andar", "brincar", "correr", "dancar", "escrever", "flutuar", "girar", "hesitar",
    "imaginar", "jogar", "ler", "mover", "nadar", "ouvir", "pensar", "questionar", "rir", "saltar",
    "tocar", "unir", "voar", "xeretar", "zelar", "acender", "buscar", "criar", "descobrir", "escolher",
    "formar", "guardar", "habitar", "iniciar", "juntar", "lembrar", "marcar", "notar", "observar", "proteger",
    "querer", "reunir", "seguir", "trocar", "usar", "visitar", "xerocar", "abrigo", "bosque", "campo",
    "delta", "encosta", "fiorde", "golfo", "interior", "litoral", "mata", "nascente", "planicie", "quebrada",
    "riacho", "serra", "tundra", "alvorada", "bruma", "crepusculo", "dia", "estio", "frio", "geada",
    "granizo", "julho", "lustro", "madrugada", "primavera", "quaresma", "recesso", "solsticio", "tarde", "ultimo",
    "verao", "zonal", "amigo", "bebe", "cidadao", "duque", "esposa", "filho", "gemeo", "herdeiro",
    "irmao", "juiz", "lorde", "mae", "neto", "orfao", "primo", "rei", "socio", "tio",
    "utente", "vizinho", "xara", "zelador", "abobora", "ameixa", "banana", "caqui", "damasco", "figo",
    "goiaba", "imbu", "jaca", "limao", "manga", "nectarina", "pera", "quiabo", "roma", "seriguela",
    "tangerina", "umbu", "alface", "brocolis", "cebola", "ervilha", "fava", "gengibre", "hortela", "inhame",
    "jilo", "couve", "lentilha", "mandioca", "nabo", "oregano", "pepino", "rabanete", "salsa", "tomate",
    "urtiga", "vagem", "xuxu", "arroz", "bolacha", "cafe", "empada", "farinha", "gordura", "gelatina",
    "hamburguer", "iogurte", "leite", "manteiga", "nata", "oleo", "pao", "requeijao", "sopa", "torrada",
    "vinagre", "aguia", "beijaflor", "coruja", "ema", "faisao", "garca", "ibis", "jacana", "loro",
    "marreco", "nandu", "papagaio", "rolinha", "sabia", "tucano", "xexeu", "atum", "bagre", "carpa",
    "dourado", "enguia", "frade", "garoupa", "jundia", "linguado", "merluza", "namorado", "orca", "pargo",
    "quatro", "robalo", "salmao", "traira", "viola", "anel", "bolsa", "cinto", "diadema", "escova",
    "faca", "garfo", "agulha", "botao", "chave", "dado", "estojo", "fita", "gaveta", "helice",
    "isqueiro", "jarra", "lampada", "mala", "navalha", "oculos", "panela", "quadro", "regua", "tesoura",
    "unha", "vaso", "xicara", "zíper", "alicate", "balde", "colher", "dreno", "espelho", "funil",
    "grampo", "haltere", "imã", "jarrao", "lixa", "moeda", "nylon", "parafuso", "queijeira", "ralo",
    "serra", "tampa", "urinol", "vassoura", "xale", "zoometro", "abajur", "banco", "cadeira", "diva",
    "estante", "fogao", "guarda", "hidrante", "interruptor", "jardineira", "lousa", "mesa", "nicho", "organizador",
    "puf", "quiosque", "rede", "sofa", "tapete", "urso", "varal", "xaxim", "zelo", "abertura"
};
Console.Clear();

string selectedWord = (wordsToChoice[randomNumber]);

string letras = "";

char letra = ' ';

int chanches = 8;

int controle = 2;

string? readValue = "";

char[] priorLine = new char[selectedWord.Length];

for (int i = 0; i < selectedWord.Length; i++)
{
    priorLine[i] = '_';
}

while (chanches > 1)
{
    string linha = WordLine(readValue);

    if (controle == 0)
    {
        chanches--;
        Console.SetCursorPosition(0, 3);
        Console.Write($"\r" + new String(' ', 36));
        Console.Write($"\rLetra errada! - Você tem {chanches} tentativas");
        Thread.Sleep(1200);
    }
    else if (controle == 1)
    {
        Console.SetCursorPosition(0, 3);
        Console.Write($"\r" + new String(' ', 36));
        Console.Write("\rLetra correta!");
        Thread.Sleep(1000);
    }
    controle = 0;


    if (!priorLine.Contains('_')) break;

    if (letras.Length != 0)
    {
        Console.SetCursorPosition(0, 5);
        Console.WriteLine($"Tentativas:");

        for (int a = 0; a < letras.Length; a++)
        {
            Console.Write($"{letras[a]} - ");
        }
    }

    Console.SetCursorPosition(0, 0);

    Console.WriteLine($"Jogo da forca!");

    Console.WriteLine(linha);

    //Thread.Sleep(500);

    Console.WriteLine();

    do
    {
        Console.CursorVisible = true;
        Console.SetCursorPosition(0, 3);
        Console.Write($"\r" + new String(' ', 36));
        Console.Write("\rDigite a letra: ");
        readValue = Console.ReadLine() ?? "";
        Console.CursorVisible = false;

        if (readValue != "")
        {
            readValue = readValue.ToLower();

            if (letras.Contains(readValue))
            {
                Console.SetCursorPosition(0, 3);
                Console.Write($"\r" + new String(' ', 36));
                Console.Write("\rEssa letra já foi! ");
                Thread.Sleep(1000);
            }
            else if (readValue.Length > 1)
            {
                Console.SetCursorPosition(0, 3);
                Console.Write($"\r" + new String(' ', 100));
                Console.Write("\rDigite apenas uma letra! ");
                Thread.Sleep(1000);
            }
            else
            {
                letras += readValue;
                letra = Convert.ToChar(readValue);
                break;
            }
        }
        else
        {
            Console.SetCursorPosition(0, 3);
            Console.Write($"\r" + new String(' ', 40));
            Console.Write("\rDigite uma letra! ");
            Thread.Sleep(1000);
        }

    } while (true);

}

Console.Clear();

if (!priorLine.Contains('_'))
{
    Console.WriteLine($"Você acertou!");
    Console.WriteLine($"A palavra era {selectedWord}! - Digite enter para sair");
}
else
{
    Console.WriteLine($"Você perdeu.");
    Console.WriteLine($"A palavra era {selectedWord}! - Digite enter para sair");
}
Console.ReadLine();


string WordLine(string abacate = "")
{
    for (int i = 0; i < selectedWord.Length; i++)
    {
        if (letra == selectedWord[i])
        {
            priorLine[i] = letra;
            //rigthLetter = true;
            controle = 1;
            //break;
        }
        else
        {
            priorLine[i] = priorLine[i];
        }
    }
    return new string(priorLine);
}
