---
project: InvoiceToPdf
context_type: greenfield
created: 2026-09-24
updated: 2026-09-30
timeline_budget:
  mvp_weeks: 5
  hard_deadline: null
  after_hours_only: true
checkpoint:
  current_phase: 4
  phases_completed: [1, 2, 3]
  gray_areas_resolved:
    - topic: primary persona
      decision: Software Architect
    - topic: publication purpose
      decision: Educational architecture case study that builds visibility and leads to implementation inquiries
    - topic: credibility evidence
      decision: Reproducible benchmark, working code and infrastructure, trade-off analysis, and anonymized production experience
    - topic: access model
      decision: Public case study without authentication or role separation
    - topic: benchmark API access
      decision: Only the author can invoke the deployed benchmark API in MVP; public code and results do not imply public API access
    - topic: public demonstration
      decision: Public case study with preview PDFs and published benchmark results; no visitor-run live demo in MVP, revisit after interest is demonstrated
    - topic: benchmark objective
      decision: Show fixed-batch completion time and system completion rate normalized by the declared instance count under queued load; set the target after baseline measurement, without claiming a sustained maximum from a short batch
    - topic: scaling comparison
      decision: Compare the time and cost of generating the same series of PDFs with one and three instances; use the measured single-instance rate for capacity estimates and the three-instance result to check scaling assumptions, not to guarantee linear scaling beyond three
    - topic: batch completion
      decision: Size the solution to finish a monthly batch of around 15,000 PDFs within a specified deadline, to be set after baseline measurement; measure batch completion separately from individual rendering time, and treat the historical one-hour result as a reference, not an MVP target
    - topic: failed documents
      decision: Report irrecoverable PDF generation failures as evidence of instability; do not endlessly retry documents that cannot be generated
    - topic: worker failure recovery
      decision: Unfinished tasks wait during service downtime and are retried when processing resumes; downtime does not consume the per-task attempt limit, and tasks that exhaust it or cannot be generated reach a reported failed state; set the limit later
    - topic: task recovery visibility
      decision: Store and expose the number of times each task was resumed so the author can distinguish recovered tasks from those completed without interruption
    - topic: benchmark validity
      decision: Compare typical time and cost only for complete runs on supported inputs without incidents; publish incident runs separately even if recovery delivers all PDFs, and disclose that visual quality is checked only on a sample
    - topic: benchmark repetitions
      decision: Repeat each test configuration several times, retain individual results, and publish the mean; establish a measured baseline before testing example batches such as 10,000 PDFs, without treating that batch size as a success threshold
    - topic: benchmark document profiles
      decision: Include a short single-page invoice and a longer multi-page invoice in the MVP; measure each profile separately with one and three instances
    - topic: public demo boundary
      decision: The author runs benchmarks on an online deployment and publishes the results; a visitor-run demo is explicitly outside the MVP
    - topic: reproducible delivery
      decision: MVP includes a repeatable author-run way to provision the environment and deploy the application end to end; publish setup instructions, but do not require independent third-party deployment; Terraform is a candidate implementation
    - topic: source publication
      decision: Publish the newly developed MVP application code and deployment scripts in a public repository for transparency and inspection, without positioning them as a paid product
    - topic: client material boundary
      decision: Use prior client work only as historical reference; write the public application, invoice templates, and synthetic data anew without copying client materials
    - topic: audience validation
      decision: Share the published case study with an existing network of architects and developers; inquiries about implementing a similar solution are the signal for considering a later public demo
    - topic: author benchmark interface
      decision: In MVP the author starts tests through the API and manually collects results and infrastructure measurements; a browser panel is deferred until after MVP
    - topic: instance count evidence
      decision: Record the declared instance count with each test and calculate average completion rate per instance from total completed PDFs, series duration and instance count; do not collect actual per-instance activity evidence in MVP
    - topic: live test results
      decision: Identify generated and failed invoices from test results and monitor infrastructure manually; live charts and a browser-based invoice list are deferred
    - topic: test cancellation
      decision: Cancelling a running test is outside the API-only MVP
    - topic: batch size
      decision: An external test tool sends any positive number of near-simultaneous API requests; each request generates one PDF, and the MVP sets no fixed batch-size cap
    - topic: generator API contract
      decision: One API request starts one PDF task and promptly confirms acceptance; the PDF is produced later, and the generator does not create a whole batch from a single request
    - topic: result correlation
      decision: Use identifiers to link each accepted request to its eventual PDF or error and to the corresponding test run
    - topic: result lookup
      decision: The author polls the API by task identifier to learn whether PDF generation completed or failed
    - topic: task state persistence
      decision: Use a shared durable task registry so task status can be read across processor instances and survives an instance restart; choose the technology later
    - topic: measurement granularity
      decision: Measure successful batch duration from sending the first API request to the last PDF becoming ready, including API submission; also record individual rendering times and success/failure counts, without measuring per-job queue wait or presenting accepted-to-ready latency as a general performance characteristic
    - topic: generated PDF retention
      decision: Keep generated PDFs available for inspection for one day after the run completes
    - topic: benchmark report retention
      decision: Publish and retain test reports, configuration, and raw measurements as long-term case study evidence after generated PDFs expire
    - topic: MVP timeline
      decision: Five weeks of after-hours work, with the sustained effort explicitly accepted
  frs_drafted: 7
  quality_check_status: pending
---

# Shape Notes

## Vision & Problem Statement

Software Architect potrzebuje praktycznego materiału pokazującego, jak skalować generowanie faktur PDF z użyciem Chromium. Sam opis rozwiązania nie wystarcza do oceny jego jakości. Potrzebne są decyzje architektoniczne, kompromisy, działający kod i infrastruktura oraz powtarzalny benchmark wydajności.

Case study połączy materiał edukacyjny z portfolio technicznym i ofertą współpracy przy wdrożeniu podobnego rozwiązania. Wiarygodność będzie wynikać z odtwarzalnych pomiarów, jawnej analizy decyzji, publicznego repozytorium z nowym kodem i skryptami oraz zanonimizowanych doświadczeń z wcześniejszego wdrożenia produkcyjnego. Publikacja ma być udostępniana dalej, zwiększać widoczność autora i prowadzić zainteresowane osoby do bezpośredniego kontaktu. Decyzja o usłudze wdrożeniowej lub przyszłym produkcie SaaS pozostaje otwarta.

## User & Persona

Główną personą jest Software Architect oceniający sposób rozwiązania problemu skalowalnego generowania PDF. Sięga po case study, gdy szuka wiedzy technicznej, porównuje warianty architektury lub ocenia kompetencje potencjalnego partnera do wdrożenia. Oczekuje mierzalnych wyników, działającego rozwiązania i uzasadnienia kompromisów, nie samych deklaracji.

Autor ma sieć kontaktów wśród architektów i developerów, którym może pokazać opublikowany materiał. Zapytania o wdrożenie podobnego rozwiązania po publikacji będą sygnałem zainteresowania i podstawą do rozważenia publicznego demo; nie zakłada się z góry potwierdzonego popytu.

## Access Control

Case study jest publicznie dostępne bez logowania i bez podziału na role. Tylko autor może wywoływać API wdrożonego online generatora, uruchamiać testy i publikować metodę, konfigurację oraz wyniki dużego benchmarku. Sposób egzekwowania dostępu do API zostanie wybrany później; odwiedzający nie uruchamiają generatora w MVP.

Profile faktur użyte w dużym benchmarku są wybierane przez autora na potrzeby pomiarów. Ewentualne demo dla klienta korzystałoby z gotowych danych syntetycznych bez edycji faktury; wybór jednego lub dwóch wariantów pozostaje otwarty.

Publiczne uruchamianie generatora przez odwiedzających i panel przeglądarkowy nie należą do MVP. Powrót do panelu i małego demo jest możliwy po pierwszej publikacji, jeśli pojawi się zainteresowanie. Kod nowego rozwiązania i skrypty wdrożeniowe są publicznie dostępne do wglądu w repozytorium.

## Success Criteria

### Primary

1. Działa wdrożony online generator syntetycznych faktur PDF, w którym jedno wywołanie API szybko potwierdza przyjęcie zadania wygenerowania jednego PDF-a; autor uruchamia serię żądań przez narzędzie testowe i odbiera wyniki po ich ukończeniu.
2. Autor ręcznie zbiera wyniki usługi i dane infrastruktury, po czym publikuje czas ukończenia serii i średnie tempo ukończeń w przeliczeniu na instancję z powtarzalnych testów, w tym nieudane przebiegi, wraz z konfiguracją, metodą, surowymi pomiarami i analizą kosztu.
3. Publiczne case study odsyła do repozytorium z nowym kodem generatora, skryptami wdrożeniowymi i instrukcją, pokazując sposób dostarczenia działającego rozwiązania.

### Secondary

* Wyniki asynchronicznego procesora są porównane z wariantem synchronicznym, który ogranicza liczbę równoległych generowań i kolejkuje nadmiar żądań wewnątrz usługi.
* Uruchamianie małego demo przez odwiedzających może zostać rozważone po MVP, jeśli case study wzbudzi zainteresowanie.

### Guardrails

* Dla każdej faktury w mierzonej serii musi być dostępny wynikowy PDF albo jawnie zgłoszony błąd; raport podaje liczbę oczekiwanych i uzyskanych plików.
* Potwierdzenie przyjęcia zadania przez API nie jest równoznaczne z poprawnym wygenerowaniem PDF-a; wynik jest ustalany po zakończeniu zadania.
* Każde przyjęte zadanie można powiązać po identyfikatorze z wynikowym PDF-em albo błędem oraz z właściwym przebiegiem testu.
* Autor może po identyfikatorze odpytać API o stan zadania i odróżnić zadanie nadal przetwarzane od zakończonego sukcesem lub błędem.
* Wynik odczytu zadania zawiera liczbę jego wznowień: zero oznacza, że nie było ponownie podejmowane po przerwaniu. Liczba wznowień nie zastępuje limitu prób przetworzenia.
* Stan zadania pozostaje dostępny do odczytu niezależnie od instancji obsługującej zapytanie i po restarcie pojedynczej instancji.
* Zadanie przerwane awarią instancji nie ginie: podczas niedostępności usługi czeka, a po jej powrocie jest ponownie podejmowane, o ile nie wyczerpało zdefiniowanego limitu prób przetworzenia. Sam przestój nie zużywa prób. Po wyczerpaniu limitu lub gdy PDF nie może powstać zadanie kończy się jawnym błędem.
* Udany przebieg serii zawiera dokładnie jeden wynikowy PDF dla każdej faktury; przebieg z choć jednym końcowym błędem pozostaje wynikiem nieudanym, który jest raportowany oddzielnie.
* Wygląd i treść PDF-ów są sprawdzane wybiórczo dla obu wariantów faktury. Raport nie przypisuje tej kontroli wszystkim plikom ani nie deklaruje braku pustych, uszkodzonych lub uciętych PDF-ów w całej serii.
* Autor może zlecić narzędziu testowemu dowolną dodatnią liczbę niemal równoczesnych wywołań API; MVP nie narzuca stałego limitu wielkości serii ani nie umożliwia jej anulowania po uruchomieniu. Autor akceptuje ryzyko kosztu błędnie zleconego testu.
* Wygenerowane PDF-y pozostają dostępne do sprawdzenia przez jeden dzień po zakończeniu testu; później nie wymagają dalszego przechowywania.
* Opublikowany raport z testu, konfiguracja i surowe wyniki pomiarów pozostają dostępne długoterminowo jako dowód w case study również po usunięciu wynikowych PDF-ów.
* Nieudane generowania nie mogą pozostać ukryte: raport wskazuje trwale brakujące dokumenty i błędy jako wynik testu stabilności, odróżniając je od zadań podjętych ponownie po awarii instancji.
* Średnia typowej wydajności obejmuje wyłącznie kompletne przebiegi na obsługiwanych danych bez incydentów. Przebiegi z błędami lub awarią, także te zakończone kompletem PDF-ów po odzyskaniu zadań, są publikowane oddzielnie wraz z surowymi wynikami i przyczyną wyłączenia ze średniej.
* Surowy wynik zawiera czas rozpoczęcia i zakończenia generowania każdego PDF-a, liczbę wznowień każdego zadania, czas rozpoczęcia i zakończenia całej serii oraz liczbę sukcesów i błędów; nie mierzy czasu oczekiwania poszczególnych wiadomości w kolejce.
* Czas od przyjęcia pojedynczego zadania do gotowego PDF-a zależy od wielkości kolejki, dlatego nie jest prezentowany jako ogólna miara wydajności generatora. Porównanie dotyczy czasu renderowania i ukończenia serii o podanej wielkości.
* Konfiguracja, metoda pomiaru i surowe wyniki muszą umożliwiać odtworzenie benchmarku.
* Czas samego renderowania kolejnych PDF-ów w tej samej serii powinien pozostać stabilny; np. dziesiąty PDF nie powinien nagle trwać dwukrotnie dłużej niż pierwszy lub drugi. Oczekiwanie w kolejce nie jest traktowane jako czas renderowania i nie jest osobno mierzone w MVP.
* Dostęp do wdrożonego API generowania ma wyłącznie autor; odwiedzający nie może uruchomić generatora ani dużego benchmarku w MVP. Odtwarzalność opublikowanych wyników nie wymaga publicznego uruchamiania testu.
* Kod, szablony, dokumenty i wyniki mogą wykorzystywać wyłącznie neutralne dane syntetyczne.
* Publiczne repozytorium nie zawiera kodu, szablonów ani innych materiałów skopiowanych z projektu klienta; wcześniejsze wdrożenie służy jedynie jako referencja doświadczenia.

## Benchmark Scope

Narzędzie testowe wysyła niemal jednocześnie osobne żądanie API dla każdego PDF-a; generator nie przyjmuje jednej zbiorczej komendy tworzącej serię. Autor najpierw mierzy bazową wydajność jednej instancji, a następnie porównuje czas i koszt ukończenia tej samej serii ok. 15 tys. PDF-ów przy jednej i trzech instancjach. Każdą konfigurację powtarza kilka razy i publikuje wyniki poszczególnych prób oraz średnią. Pomiary prowadzi osobno dla krótkiej faktury jednostronicowej i dłuższej faktury wielostronicowej z neutralnymi danymi syntetycznymi.

Czas udanego przebiegu zaczyna się przy wysłaniu pierwszego żądania API z narzędzia testowego i kończy, gdy gotowy jest ostatni PDF z serii. Obejmuje zatem również przyjmowanie zadań przez API; przebieg z brakującym PDF-em nie ma czasu do ukończenia kompletu i jest raportowany osobno.

Raport pokazuje czas ukończenia całej serii oraz średnie tempo ukończeń w przeliczeniu na instancję: liczbę ukończonych PDF-ów podzieloną przez czas serii i zadeklarowaną liczbę instancji. To nie jest pomiar pracy każdej instancji z osobna. Liczba instancji ma być dobierana do wymagania ukończenia zamkniętej serii w zadanym czasie, nie do stałego tempa napływu nowych zadań. Wynik jednej instancji służy do wstępnego oszacowania tej liczby; pomiar dla trzech sprawdza prognozę, ale nie gwarantuje liniowego skalowania dla większej liczby.

Przykładowa seria 10 tys. PDF-ów nie jest progiem sukcesu. Wynik na godzinę przeliczony z krótszego przebiegu jest estymacją, nie godzinnym pomiarem; próg docelowy zostanie ustalony po pomiarze bazowym. Historyczne ok. 15-16 tys. faktur na godzinę w wariancie synchronicznym to punkt odniesienia, a nie zakładany wynik nowego rozwiązania. Dane o obciążeniu autor odczytuje ręcznie z infrastruktury po teście.

Nieobsługiwany input jest raportowany jako błąd zadania, nie jako pomiar czasu poprawnego renderowania. Awaria instancji i ewentualna niedostępność regionu są opisywane jako incydenty wpływające na odporność lub dostępność, nie jako typowa wydajność renderowania; case study nie wywodzi z testów jednej instancji ani jednego regionu obietnicy odporności regionalnej.

## Functional Requirements

### Test autora

- FR-001: Autor może wskazać jeden z dwóch gotowych wariantów faktury syntetycznej bez edycji danych. Priority: must-have
- FR-002: Autor może uruchomić narzędzie testowe wysyłające dowolną dodatnią liczbę osobnych żądań API niemal jednocześnie, po jednym PDF-ie na żądanie, i szybko otrzymać potwierdzenie przyjęcia każdego zadania. Priority: must-have
- FR-003: Autor może odpytać API o stan zadania i liczbę jego wznowień po identyfikatorze oraz powiązać wynik i czas generowania faktury z przebiegiem testu, jego czasem trwania i liczbą sukcesów oraz błędów. Priority: must-have
- FR-004: Autor może otrzymać końcowy wynik zadania po wznowieniu pracy usługi mimo wcześniejszej awarii instancji albo jawny błąd po wyczerpaniu limitu prób lub gdy PDF nie może powstać. Priority: must-have
- FR-005: Autor może pobrać wygenerowane PDF-y do sprawdzenia przez jeden dzień po zakończeniu testu. Priority: must-have

### Publikacja wyników

- FR-006: Autor może ręcznie zestawić pomiary, błędy, konfigurację i koszty w raport do publikacji. Priority: must-have
- FR-007: Czytelnik może zapoznać się z publicznym case study, wynikami pomiarów oraz repozytorium z nowym kodem, skryptami i instrukcją. Priority: must-have

## Non-Goals

* Publiczne demo uruchamiane przez odwiedzających nie należy do MVP; decyzja o jego dodaniu może zostać podjęta po zapytaniach o wdrożenie podobnego rozwiązania.
* Weryfikacja, że obca osoba samodzielnie wdroży rozwiązanie z repozytorium, nie należy do MVP; do pierwszej publikacji wystarczy instrukcja i odtwarzalne wdrożenie wykonane przez autora.
* Bezterminowe ponawianie dokumentów, których nie da się wygenerować, nie należy do MVP; takie błędy są jawnie raportowane jako wynik testu stabilności.
* Panel przeglądarkowy i dashboard z wykresami na żywo nie należą do MVP; autor uruchamia testy przez API i ręcznie zestawia wyniki.
* Anulowanie rozpoczętego testu nie należy do MVP; może zostać rozważone po pierwszej wersji.

## Timeline Acknowledgment

Acknowledged on 2026-09-24: five-week MVP requires sustained dedication; user accepted.

## Forward: technical-roadmap

W MVP zadania przerwane awarią instancji pozostają oczekujące, dopóki usługa nie wróci, a następnie są ponownie podejmowane do zdefiniowanego limitu faktycznie rozpoczętych prób przetworzenia. Przestój nie zużywa tego limitu. Po jego wyczerpaniu lub przy niemożliwym do wygenerowania PDF-ie zadanie kończy się raportowanym błędem. Wartość limitu, wybór rozwiązania kolejkowego i sposób odzyskiwania zadań pozostają otwarte.

Stan przyjętych zadań i ich wyniki są przechowywane we wspólnym trwałym rejestrze dostępnym dla instancji procesora. Wybór technologii rejestru pozostaje na później; rejestr służy do odczytu statusu po identyfikatorze, nie oznacza automatycznego ponawiania błędów.

Powiadomienia od instancji przetwarzających zadania mogłyby w przyszłości potwierdzać ich aktywność, ale nie są wymagane w MVP. MVP ma zawierać powtarzalny sposób utworzenia środowiska i wdrożenia aplikacji przez autora od początku do działającej wersji online, aby pokazać możliwość dostarczenia rozwiązania pod klucz. Terraform jest kandydatem do realizacji tej części. Nowy kod i skrypty będą opublikowane w repozytorium wraz z instrukcją; samodzielne wdrożenie przez czytelnika nie jest warunkiem MVP.

Azure Blob Storage jest kandydatem do czasowego przechowywania wynikowych PDF-ów. Koszt wymaga sprawdzenia po poznaniu rozmiaru dokumentów, liczby testów i liczby pobrań.

## Seed Idea

Buduje case study: Generowanie faktur do PDFa.
Chodzi w tym o to aby pokazac wydajnosc rozwiazania w stylu potrafie wygenerowac 16k faktur w godzine lub wiecej.

Budowalem cos takiego w jednym z projektow u klienta gdzie synchronicznie te pdfy byly generowane. Tutaj mozesz zapoznac sie z kodem C:\Projekty\Edenred\Edenred\AIO-Backend\src\AllInOne.Startup.PdfService.

W rozwiazaniu uzyto pupeteer do generowania PDF. Chcielismy to moc skalowac. Jako ze to uzywa chromium do generowania pdf to trzeba bylo moc skalowac zarowno cienka aplikacje i przegladarke. Gdzie ta aplikacja z przegladarka zyla w swoim kontenerze docker. 1 aplikacja miala na wylacznosc swoja instancje przegladarki. Dzieki temu moglisby skalowac w calosc w nieskonczosc. Robilismy to dlatego tak bo samej przegladarki nie moglismy latwo wyskalowac poniewaz pupeteer uzywa websocekt do komunikacji z chromium i potem tego polaczenia nie da sie wykorzystac przez inny proces bo identyfikator polaczenie nie jest znany aby go reuzyc latwo. To chyba typowy problem dla pupeteer. Wiecej mozna przeczytac tutaj https://www.browserless.io/blog/horizontally-scaling-chrome. Nasze rozwiazanie hostowalismy w Azure na App Service planie (Premium P1). Chcielismy na azure function ale idwydiwalne skalowanie chroma bylo problemem. Wiec trzeba bylo znalexc dorazne rozwiazanie skoro ciezko miec 5 roznych klientow aby korzystaly z puli 2-3 przegladarek. To stworzylem cienkiego brokera zwiazanego z konkretna przegladarka i zamknalem calosc w obrazie dockerowym. Wiec jak wlasciwa aplikacja chciala wygenerowac pdf to wysylala sync request do tego cienkiego brokera ktory realizowal generacje pdf na bazie dostraczonego wczesniej htmla. I to na dalo mocny boost ze 16k faktur w godzine na P1 system dal rade to udzwignac a moze iby dal rade wiecej. I cos takiego chcialbym teraz zrobic jako wlasny case study w celu budowania swojej marki osbositej.

Zaczynam z zerem plus referencja do kodu ktory pisalem. Chcialbym zaplanowac sensowny case study. Najpierw chcialbym zainicjalizowac projekt, kontekst, krok po kroku. Prowadz mnei a ja bede wybieral/mowil co robimy.