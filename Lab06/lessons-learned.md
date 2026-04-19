# Lessons Learned — Lab 06

## De ce folosim Repository Pattern?

Repository Pattern ne ajuta sa separam logica de acces la date de restul aplicatiei.
In loc sa scriem query-uri EF Core direct in controller sau in service, le punem
intr-un singur loc — repository-ul. Daca in viitor schimbam baza de date sau ORM-ul,
modificam doar repository-ul, nu toata aplicatia.

## Ce s-ar intampla daca apelam _context direct din controller?

Controllerul ar deveni foarte greu de inteles si de intretinut. Acelasi query cu
Include(a => a.Category).Include(a => a.User) ar trebui scris in Index, Details,
Edit si Delete — cod duplicat in mai multe locuri. In plus, nu am putea testa
controllerul fara o baza de date reala, pentru ca ar fi cuplat direct la EF Core.

## De ce avem un Service Layer separat?

Service Layer contine logica de business — reguli care nu tin nici de HTTP
(controller) si nici de baza de date (repository). De exemplu, in ArticleService
setam article.PublishedAt = DateTime.Now la fiecare articol nou creat. Aceasta
regula nu are ce cauta in controller si nici in repository.

## Ce logica ar ajunge in controller fara el?

Fara Service Layer, in controller ar ajunge:
- Setarea datei de publicare (PublishedAt = DateTime.Now)
- Apelurile directe catre repository cu Include, OrderBy, Skip, Take
- Coordonarea SaveChangesAsync dupa fiecare operatie
- Orice validare sau regula de business adaugata in viitor

Controllerul ar deveni foarte mare si greu de intretinut.

## De ce folosim interfete (IArticleRepository, IArticleService)?

Interfetele ne permit sa schimbam implementarea fara sa modificam codul care o
foloseste. De exemplu, ArticlesController nu stie nimic despre ArticleService —
stie doar ca exista IArticleService cu metodele GetAllAsync, AddAsync etc.
Daca maine inlocuim ArticleService cu o alta implementare, controllerul nu se
schimba deloc.

## Exemplu concret din cod

In Program.cs inregistram:
    builder.Services.AddScoped<IArticleService, ArticleService>();

In ArticlesController injectam interfata, nu implementarea:
    private readonly IArticleService _articleService;

    public ArticlesController(IArticleService articleService, ...)
    {
        _articleService = articleService;
    }

Controllerul apeleaza doar _articleService.GetAllAsync() — nu stie ca in spate
exista ArticleRepository, AppDbContext sau SQL Server.

## Cum ajuta aceasta structura la adaugarea unui API REST sau aplicatie mobila?

Daca adaugam un API REST in Lab 07, cream un ArticlesApiController care injecteaza
acelasi IArticleService. Nu rescriem nicio logica de business si niciun query —
totul exista deja in ArticleService si ArticleRepository.

La fel pentru o aplicatie mobila — aceasta ar consuma API-ul REST, care la randul
lui foloseste acelasi Service Layer. Structura pe trei niveluri
(Controller → Service → Repository) face posibila reutilizarea completa a logicii
de business indiferent de cum este accesata aplicatia.