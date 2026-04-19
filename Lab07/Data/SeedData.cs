using Lab07.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Lab07.Data;

public static class SeedData
{
    public static async Task InitializeAsync(
        AppDbContext context,
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        await context.Database.MigrateAsync();

        // Seed roles
        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));

        // Seed admin user
        const string adminEmail = "admin@lab07.ro";
        const string adminPassword = "Admin123!";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new IdentityUser
            {
                UserName = "admin",
                Email = adminEmail,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, adminPassword);
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Seed a regular user
        const string userEmail = "user@lab07.ro";
        var regularUser = await userManager.FindByEmailAsync(userEmail);
        if (regularUser == null)
        {
            regularUser = new IdentityUser
            {
                UserName = "utilizator",
                Email = userEmail,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(regularUser, "User123!");
        }

        if (context.Categories.Any() || context.Articles.Any())
            return;

        var technology = new Category { Name = "Tehnologie" };
        var sport = new Category { Name = "Sport" };
        var culture = new Category { Name = "Cultură" };
        var actualitate = new Category { Name = "Actualitate" };

        context.Categories.AddRange(technology, sport, culture, actualitate);
        await context.SaveChangesAsync();

        context.Articles.AddRange(
            new Article
            {
                Title = "Universitățile testează platforme AI pentru predare și evaluare",
                Content = "Mai multe universități europene analizează modul în care instrumentele bazate pe inteligență artificială pot sprijini activitatea didactică. Printre scenariile discutate se numără generarea de exerciții, feedback automat pentru teme și asistență în organizarea materialelor de curs. Cadrele didactice atrag însă atenția că astfel de soluții trebuie folosite cu prudență, mai ales în evaluare.",
                PublishedAt = new DateTime(2026, 3, 10),
                CategoryId = technology.Id,
                AuthorId = admin.Id
            },
            new Article
            {
                Title = "Noi generații de procesoare promit eficiență energetică mai bună",
                Content = "Producătorii de hardware au prezentat în ultimele luni noi arhitecturi de procesoare orientate atât spre performanță, cât și spre reducerea consumului de energie. Accentul este pus pe laptopuri mai silențioase, autonomie extinsă și sarcini asistate de unități dedicate pentru AI. Analiștii spun că direcția pieței este clară: mai multă performanță, cu accent pe costuri energetice mai mici.",
                PublishedAt = new DateTime(2026, 3, 12),
                CategoryId = technology.Id,
                AuthorId = admin.Id
            },
            new Article
            {
                Title = "Companiile investesc în centre de date optimizate pentru sarcini AI",
                Content = "Interesul crescut pentru modele de inteligență artificială a determinat companiile să își regândească infrastructura. Tot mai multe investiții sunt direcționate către centre de date optimizate pentru acceleratoare hardware și procesare paralelă. Specialiștii subliniază că provocările nu țin doar de putere de calcul, ci și de răcire, consum energetic și costul operațional pe termen lung.",
                PublishedAt = new DateTime(2026, 3, 16),
                CategoryId = technology.Id,
                AuthorId = admin.Id
            },
            new Article
            {
                Title = "Start de sezon în Formula 1, cu accent pe noile pachete tehnice",
                Content = "Echipele au prezentat noile monoposturi și au oferit primele indicii despre direcția tehnică a sezonului. Atenția este concentrată pe eficiența aerodinamică, fiabilitate și adaptarea la circuitele din primele curse. Piloții au declarat că diferențele dintre echipe par mai mici decât în sezoanele trecute, ceea ce ar putea duce la un campionat mai echilibrat.",
                PublishedAt = new DateTime(2026, 3, 15),
                CategoryId = sport.Id,
                AuthorId = regularUser.Id
            },
            new Article
            {
                Title = "Turneu internațional de tenis aduce la start jucători din topul mondial",
                Content = "Competiția reunește sportivi cu experiență, dar și jucători aflați în plină ascensiune. Organizatorii se așteaptă la meciuri echilibrate și la un interes crescut din partea publicului, mai ales după rezultatele surprinzătoare din ultimele turnee. Antrenorii spun că programul încărcat al sezonului va influența ritmul de joc și strategia participanților.",
                PublishedAt = new DateTime(2026, 3, 11),
                CategoryId = sport.Id,
                AuthorId = regularUser.Id
            },
            new Article
            {
                Title = "Expoziție de artă contemporană reunește artiști din zece țări",
                Content = "Evenimentul aduce în același spațiu lucrări cu tematici diverse: de la instalații interactive la pictură tradițională reinterpretată. Curatorii au ales să organizeze expozițiile tematic, nu geografic, pentru a evidenția dialogul dintre culturi. Vizitatorii sunt invitați să interacționeze cu unele dintre lucrări, schimbând modul clasic de receptare a artei.",
                PublishedAt = new DateTime(2026, 3, 8),
                CategoryId = culture.Id,
                AuthorId = admin.Id
            },
            new Article
            {
                Title = "Modificări în regulamentul privind construcțiile în zone protejate",
                Content = "Autoritățile au publicat un nou set de norme care reglementează intervențiile arhitecturale în zone cu statut de protecție patrimonială. Documentul clarifică tipurile de materiale permise, înălțimile maxime admise și procedurile de avizare. Specialiștii din domeniu au opinii împărțite: unii consideră că normele sunt mai clare decât cele anterioare, alții semnalează lacune în privința clădirilor deja existente.",
                PublishedAt = new DateTime(2026, 3, 14),
                CategoryId = actualitate.Id,
                AuthorId = admin.Id
            }
        );

        await context.SaveChangesAsync();
    }
}
