---
project: InvoiceToPdf
context_type: greenfield
created: 2026-09-24
updated: 2026-10-02
checkpoint:
  current_phase: 8
  phases_completed: [1, 2, 3, 4, 5, 6, 7]
  gray_areas_resolved:
    - topic: Wznowienie discovery
      decision: Uzupełnienie braków od etapu 4 bez powtarzania wcześniejszych uzgodnień.
    - topic: Reguła działania
      decision: Jedno zadanie kończy się PDF-em albo jawnym błędem; maksymalnie trzy rozpoczęte próby, sam przestój nie zużywa prób.
    - topic: Progi benchmarku
      decision: Termin ukończenia około 15 tys. PDF-ów i liczbowy próg stabilności renderowania zostaną ustalone po baseline, przed oceną finalnych benchmarków.
    - topic: Główny scenariusz
      decision: Autor wybiera wariant faktury i dodatnią liczbę w narzędziu testowym, które wysyła osobne żądanie na każdy PDF.
    - topic: Czas przyjęcia zadania
      decision: Próg liczbowy zostanie ustalony po baseline, przed finalnymi benchmarkami.
    - topic: Obciążenie
      decision: Zamknięta seria około 15 tys. żądań; brak stałego celu QPS, tempo wysyłania raportowane dla każdego testu.
    - topic: Kontrola wizualna
      decision: Próbka ustalana i podawana dla każdego przebiegu, z kontrolą obu profili, bez stałego minimum.
    - topic: Przegląd istniejących FR
      decision: Autor wybrał domknięcie braków bez ponownej rundy kontrargumentów dla 11 istniejących FR; nie zapisano fikcyjnych rozstrzygnięć tej rundy.
    - topic: Finalizacja
      decision: Autor zatwierdził notatki i aktualizację istniejącego PRD do statusu reviewed, z trzema decyzjami odroczonymi po baseline.
  frs_drafted: 11
  quality_check_status: accepted
product_type: api
target_scale:
  users: small
  qps: No sustained-arrival target; submission rate recorded per finite batch
  data_volume: roughly 15,000 PDFs per monthly batch
timeline_budget:
  mvp_weeks: 5
  hard_deadline: null
  after_hours_only: true
---

# Shape Notes

## Vision & Problem Statement

Software Architect potrzebuje praktycznego materiału pokazującego, jak skalować generowanie faktur PDF. Sam opis rozwiązania nie wystarcza do oceny jego jakości. Potrzebne są decyzje architektoniczne, kompromisy, działający kod i infrastruktura oraz powtarzalny benchmark wydajności.

Case study połączy materiał edukacyjny z portfolio technicznym i ofertą współpracy przy wdrożeniu podobnego rozwiązania. Wiarygodność będzie wynikać z odtwarzalnych pomiarów, jawnej analizy decyzji, publicznego repozytorium z nowym kodem i skryptami oraz zanonimizowanych doświadczeń z wcześniejszego wdrożenia produkcyjnego. Publikacja ma być udostępniana dalej, zwiększać widoczność autora i prowadzić zainteresowane osoby do bezpośredniego kontaktu. Decyzja o usłudze wdrożeniowej lub przyszłym produkcie SaaS pozostaje otwarta.

## User & Persona

Główną personą jest Software Architect oceniający sposób rozwiązania problemu skalowalnego generowania PDF. Sięga po case study, gdy szuka wiedzy technicznej, porównuje warianty architektury lub ocenia kompetencje potencjalnego partnera do wdrożenia. Oczekuje mierzalnych wyników, działającego rozwiązania i uzasadnienia kompromisów, nie samych deklaracji.

Autor ma sieć kontaktów wśród architektów i developerów, którym może pokazać opublikowany materiał. Zapytania o wdrożenie podobnego rozwiązania po publikacji będą sygnałem zainteresowania i podstawą do rozważenia publicznego demo; nie zakłada się z góry potwierdzonego popytu.

## Success Criteria

### Primary

1. Działa wdrożony online generator syntetycznych faktur PDF, w którym jedno wywołanie API szybko potwierdza przyjęcie zadania wygenerowania jednego PDF-a; autor uruchamia serię żądań przez narzędzie testowe i odbiera wyniki po ich ukończeniu.
2. Autor ręcznie zbiera wyniki usługi i dane infrastruktury, po czym publikuje czas ukończenia serii i średnie tempo ukończeń w przeliczeniu na instancję z powtarzalnych testów, w tym nieudane przebiegi, wraz z konfiguracją, metodą, surowymi pomiarami i analizą kosztu.
3. Publiczne case study odsyła do repozytorium z nowym kodem generatora, skryptami wdrożeniowymi i instrukcją, pokazując sposób dostarczenia działającego rozwiązania.

### Secondary

* Co najmniej 2 bezpośrednie prośby o rozmowę na temat wdrożenia podobnego rozwiązania w ciągu trzech miesięcy od publikacji case study. Pytania techniczne, komentarze i ogólna informacja zwrotna bez prośby o taką rozmowę nie są zaliczane. Ocena zainteresowania jest oddzielona od odbioru MVP.

Małe publiczne demo może zostać rozważone po publikacji, ale zainteresowanie nie zobowiązuje do jego zbudowania. Porównanie z wariantem synchronicznym nie należy do MVP zgodnie z późniejszymi ustaleniami.

### Guardrails

* Dla każdej faktury w mierzonej serii musi być dostępny wynikowy PDF albo jawnie zgłoszony błąd; raport podaje liczbę oczekiwanych i uzyskanych plików.
* Potwierdzenie przyjęcia zadania przez API nie jest równoznaczne z poprawnym wygenerowaniem PDF-a; wynik jest ustalany po zakończeniu zadania.
* Każde przyjęte zadanie można powiązać po identyfikatorze z wynikowym PDF-em albo błędem oraz z właściwym przebiegiem testu.
* Autor może po identyfikatorze odpytać API o stan zadania i odróżnić zadanie nadal przetwarzane od zakończonego sukcesem lub błędem.
* Wynik odczytu zadania zawiera liczbę jego wznowień: zero oznacza, że nie było ponownie podejmowane po przerwaniu. Liczba wznowień nie zastępuje limitu prób przetworzenia.
* Stan zadania pozostaje dostępny do odczytu niezależnie od instancji obsługującej zapytanie i po restarcie pojedynczej instancji.
* Zadanie przerwane awarią instancji nie ginie: podczas niedostępności usługi czeka, a po jej powrocie jest ponownie podejmowane, o ile nie wyczerpało zdefiniowanego limitu prób przetworzenia. Sam przestój nie zużywa prób. Po wyczerpaniu limitu lub gdy PDF nie może powstać zadanie kończy się jawnym błędem.
* Udany przebieg serii zawiera dokładnie jeden wynikowy PDF dla każdej faktury; przebieg z choć jednym końcowym błędem pozostaje wynikiem nieudanym, który jest raportowany oddzielnie.
* Wygląd i treść PDF-ów są sprawdzane wybiórczo dla obu wariantów faktury. Próbka jest ustalana i podawana dla każdego przebiegu bez stałego minimum. Raport nie przypisuje tej kontroli wszystkim plikom ani nie deklaruje braku pustych, uszkodzonych lub uciętych PDF-ów w całej serii.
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

## User Stories

### US-01: Autor wybiera fakturę, ustawia liczbę i uruchamia serię

* **Given** autor ma uprawniony dostęp do generatora i dwa ustalone warianty syntetycznej faktury: jednostronicowy i wielostronicowy.
* **When** w narzędziu testowym wybiera wariant faktury, ustawia dodatnią liczbę faktur i uruchamia wysyłanie osobnego żądania dla każdego PDF-a.
* **Then** każde przyjęte zadanie ma identyfikator, po którym autor odczytuje jego stan i wynik; zadanie kończy się jednym PDF-em albo jawnym błędem.

#### Acceptance Criteria

* Potwierdzenie przyjęcia nie oznacza udanego wygenerowania PDF-a.
* Autor rozlicza żądania oraz identyfikatory zadań przyjętych, ukończonych i zakończonych błędem.
* Udany przebieg zawiera dokładnie jeden PDF dla każdej faktury; PDF-y są dostępne przez 24 godziny po zakończeniu przebiegu.
* Przebiegi niekompletne i z incydentami są publikowane oddzielnie z przyczyną wyłączenia ze średniej typowej wydajności.
* Jedna czynność autora uruchamia serię w narzędziu testowym, nie jedno zbiorcze żądanie do API.

## Functional Requirements

### Submission and results

- FR-001: Author can select either fixed synthetic single-page or multi-page invoice without editing data and visually check samples from both profiles. Priority: must-have
- FR-002: Author can select an invoice variant and a positive invoice count in the test tool and start near-simultaneous separate requests, one PDF task per API request, receiving a unique task ID for every accepted request, with no single-request batch API or fixed series cap. Priority: must-have
- FR-003: Author can correlate each accepted task with its test run and eventual PDF or explicit error, reconciling accepted, completed, and failed task IDs, with one PDF per invoice in a successful run. Priority: must-have
- FR-004: Author can read pending/processing/succeeded/failed state, result or error, and resume count by task ID, distinguishing unfinished from terminal tasks, with zero resumes meaning no interruption. Priority: must-have

### Recovery and PDF access

- FR-005: Author can recover interrupted work after service returns, with task status preserved across instances and restart, no accepted task lost, downtime alone consuming no processing attempt, resume count reflecting recovery, and three started processing attempts maximum by default. Priority: must-have
- FR-006: Author can identify explicit failure for unsupported input, unrenderable tasks, or tasks exhausting three unsuccessful started processing attempts by default, without indefinite retries or downtime consuming an attempt. Priority: must-have
- FR-007: Author can download successful PDFs for one day after the run completes, with later PDF retention not required and reports outliving PDFs. Priority: must-have

### Measurement and publication

- FR-008: Author can record per-task render start/end and resume count, and run start/end, accepted/success/failure counts, profile, declared instance count, and configuration, supporting recomputation of batch duration and average completions per declared instance. Priority: must-have
- FR-009: Author can perform three eligible complete incident-free runs per profile and instance count and publish individual results, their mean, and time/cost for same-sized one- and three-instance series, publishing incident and incomplete runs separately with exclusion reasons and no completed-batch duration for an incomplete run. Priority: must-have
- FR-010: Software Architect can inspect a public case study linking methodology, configuration, raw results, trade-offs, limitations, preview PDFs, and a public repository with fresh code and deployment instructions, without login and with no visitor API access. Priority: must-have
- FR-011: Author can provision and deploy the complete solution online with documented steps and scripts, repeating deployment from a clean environment and reaching a working restricted API, without third-party reproduction being a gate. Priority: must-have

Wymagania FR-001 do FR-011 pochodzą z późniejszego PRD; FR-002 doprecyzowano zgodnie z odpowiedzią autora z 2026-10-02. Ponowną rundę kontrargumentów pominięto na jego życzenie.

## Non-Functional Requirements

* NFR-001: Każde przyjęte zadanie osiąga jeden jawny wynik końcowy po powrocie usługi. Test restartu wykazuje zero utraconych przyjętych zadań i maksymalnie trzy rozpoczęte próby na zadanie przy domyślnym limicie; sam przestój nie zużywa próby.
* NFR-002: Generowanie, odczyt statusu i pobranie PDF-a wymagają tokenu autora. Brak tokenu lub błędny token powoduje odmowę dostępu; poprawny token działa. Dane i token są chronione podczas przesyłania, a token nie trafia do publicznego kodu, raportów ani logów.
* NFR-003: Faktury i publiczne artefakty są syntetyczne i oryginalne. Zero kodu, danych, szablonów klienta i danych uwierzytelniających w publikowanych materiałach.
* NFR-004: Czas ukończenia zamkniętej serii obejmuje wysyłanie żądań i jest oddzielony od czasu renderowania pojedynczych PDF-ów. Liczbowy próg czasu przyjęcia zadania, termin ukończenia około 15 tys. PDF-ów i kryterium stabilności renderowania są ustalane po baseline, przed finalnymi benchmarkami. Brak celu stałego QPS; tempo wysyłania jest raportowane dla każdego testu.
* NFR-005: PDF-y są dostępne przez 24 godziny po zakończeniu przebiegu. Opublikowane raporty, konfiguracja i surowe pomiary pozostają dostępne długoterminowo po wygaśnięciu PDF-ów.
* NFR-006: Każdy przebieg ujawnia liczby oczekiwanych, przyjętych, udanych i nieudanych zadań oraz liczbę wznowień każdego zadania. Metryki infrastruktury są zbierane ręcznie.
* NFR-007: Opublikowana metoda, środowisko, dane, konfiguracja i indywidualne pomiary pozwalają autorowi powtórzyć oba profile przy jednej i trzech instancjach. Samodzielne wdrożenie przez osobę trzecią nie jest bramką odbioru.
* NFR-008: Testy są planowane względem dostępnych współdzielonych kredytów. Około EUR 100 miesięcznie to szacowana dostępność, nie limit projektu. Przed testem autor sprawdza pozostałe środki i równoległe zużycie innych zasobów, a raport kosztu uwzględnia zużycie pokryte kredytami; przy niedoborze autor zwalnia środki albo czeka na odnowienie.

### Metoda benchmarku

Narzędzie testowe wysyła niemal jednocześnie osobne żądanie API dla każdego PDF-a; generator nie przyjmuje jednej zbiorczej komendy tworzącej serię. Autor najpierw mierzy bazową wydajność jednej instancji, a następnie porównuje czas i koszt ukończenia tej samej serii ok. 15 tys. PDF-ów przy jednej i trzech instancjach. Każdą konfigurację powtarza kilka razy i publikuje wyniki poszczególnych prób oraz średnią. Pomiary prowadzi osobno dla krótkiej faktury jednostronicowej i dłuższej faktury wielostronicowej z neutralnymi danymi syntetycznymi.

Finalne porównanie obejmuje po trzy kwalifikujące się, kompletne przebiegi bez incydentów dla każdego z dwóch profili i każdej zadeklarowanej liczby instancji: jednej i trzech.

Czas udanego przebiegu zaczyna się przy wysłaniu pierwszego żądania API z narzędzia testowego i kończy, gdy gotowy jest ostatni PDF z serii. Obejmuje zatem również przyjmowanie zadań przez API; przebieg z brakującym PDF-em nie ma czasu do ukończenia kompletu i jest raportowany osobno.

Raport pokazuje czas ukończenia całej serii oraz średnie tempo ukończeń w przeliczeniu na instancję: liczbę ukończonych PDF-ów podzieloną przez czas serii i zadeklarowaną liczbę instancji. To nie jest pomiar pracy każdej instancji z osobna. Liczba instancji ma być dobierana do wymagania ukończenia zamkniętej serii w zadanym czasie, nie do stałego tempa napływu nowych zadań. Wynik jednej instancji służy do wstępnego oszacowania tej liczby; pomiar dla trzech sprawdza prognozę, ale nie gwarantuje liniowego skalowania dla większej liczby.

Przykładowa seria 10 tys. PDF-ów nie jest progiem sukcesu. Wynik na godzinę przeliczony z krótszego przebiegu jest estymacją, nie godzinnym pomiarem; próg docelowy zostanie ustalony po pomiarze bazowym. Historyczne ok. 15-16 tys. faktur na godzinę w wariancie synchronicznym to punkt odniesienia, a nie zakładany wynik nowego rozwiązania. Dane o obciążeniu autor odczytuje ręcznie z infrastruktury po teście.

Nieobsługiwany input jest raportowany jako błąd zadania, nie jako pomiar czasu poprawnego renderowania. Awaria instancji i ewentualna niedostępność regionu są opisywane jako incydenty wpływające na odporność lub dostępność, nie jako typowa wydajność renderowania; case study nie wywodzi z testów jednej instancji ani jednego regionu obietnicy odporności regionalnej.

## Business Logic

Każde przyjęte zadanie kończy się jednym PDF-em albo jawnym błędem, z odzyskiwaniem po przerwaniu i maksymalnie trzema rozpoczętymi próbami, których nie zużywa sam przestój.

Wejściem są ustalony wariant syntetycznej faktury i osobne zlecenie jej wygenerowania. Liczba faktur jest wybierana przez autora w narzędziu testowym, które wysyła osobne zlecenia. Przyjęcie zlecenia daje identyfikator, ale nie oznacza sukcesu; autor odczytuje po nim stan oraz PDF albo jawny błąd. Domyślny limit wynosi trzy rozpoczęte próby, a liczba wznowień jest raportowana oddzielnie.

Udany przebieg zawiera dokładnie jeden PDF na fakturę. Do średniej typowej wydajności kwalifikują się tylko kompletne przebiegi na obsługiwanych danych bez incydentów; błędy, braki i odzyskiwanie po przerwaniu są ujawniane osobno, również wtedy, gdy odzyskany przebieg ostatecznie dostarczył komplet PDF-ów.

## Access Control

Case study jest publicznie dostępne bez logowania i bez podziału na role. Tylko autor może wywoływać API wdrożonego online generatora, uruchamiać testy i publikować metodę, konfigurację oraz wyniki dużego benchmarku. Generowanie, odczyt statusu i pobranie PDF-a wymagają tokenu autora; brak tokenu lub błędny token powoduje odmowę dostępu.

Publiczne uruchamianie generatora przez odwiedzających i panel przeglądarkowy nie należą do MVP. Powrót do panelu i małego demo jest możliwy po pierwszej publikacji, jeśli pojawi się zainteresowanie. Kod nowego rozwiązania i skrypty wdrożeniowe są publicznie dostępne do wglądu w repozytorium.

## Non-Goals

* Publiczne API lub demo dla odwiedzających, panel przeglądarkowy, wykresy na żywo i anulowanie testów. MVP służy testom autora i publicznej publikacji dowodów.
* Logowanie i role dla czytelników case study. Publikacja jest dostępna bez logowania.
* Automatyczny panel publikowania wyników i niezależna weryfikacja wdrożenia przez osobę trzecią. Autor zbiera i publikuje wyniki ręcznie.
* Gwarancja odporności regionalnej, pomiar faktycznej pracy każdej instancji i czasu oczekiwania każdego zadania. Benchmark dotyczy skończonej serii i zadeklarowanej liczby instancji.
* Kontrola wizualna wszystkich PDF-ów. Oba profile są sprawdzane wybiórczo, a próbka i ograniczenia kontroli są ujawniane.
* Implementacja i benchmark porównawczy wariantu synchronicznego. Wcześniejsze doświadczenie pozostaje wyłącznie kontekstem historycznym.
* Produkt SaaS i nieograniczone ponawianie nierenderowalnych zadań. Zakres obejmuje case study i domyślny limit trzech rozpoczętych prób.

## Open Questions

1. Jaki termin ukończenia około 15 tys. PDF-ów i wynikający z niego cel pojemności przyjąć? Właściciel: autor. Termin decyzji: po baseline, przed oceną finalnych benchmarków. Celowo odroczone, nie brak zakresu.
2. Jaki liczbowy próg i warunki pomiaru przyjąć dla czasu potwierdzenia przyjęcia pojedynczego zadania? Właściciel: autor. Termin decyzji: po baseline, przed finalnymi benchmarkami. Celowo odroczone.
3. Jaki liczbowy próg i metodę oceny stabilności czasu renderowania przyjąć dla obu profili? Właściciel: autor. Termin decyzji: po baseline, przed finalnymi benchmarkami. Celowo odroczone.

## Quality cross-check

* Access Control jest ustalone: publiczna publikacja i dostęp autora z tokenem do generowania, statusu i PDF-ów.
* Business Logic zaczyna się zatwierdzoną jednozdaniową regułą przebiegu zadania.
* Artefakt i checkpoint są kompletne; 11 FR i scenariusz US-01 są zapisane.
* Nakład pięciu tygodni pracy po godzinach został zaakceptowany 2026-09-24 i nie był ponownie negocjowany.
* Non-Goals zawierają wyłączenia funkcjonalne i ograniczenia jakościowe.
* Preserved behavior nie dotyczy projektu greenfield.
* Autor zatwierdził finalizację 2026-10-02. Nie pozostały blokujące braki discovery; trzy progi wymagają baseline i mają jawnego właściciela oraz termin decyzji przed finalnymi benchmarkami.
* Pełną rundę kontrargumentów dla istniejących FR pominięto na życzenie autora. Akceptacja nie oznacza przeprowadzenia tej rundy ani ukończenia benchmarków, weryfikacji kredytów lub przeglądu materiałów do publikacji.

## Timeline acknowledgment

Acknowledged on 2026-09-24: five-week MVP requires sustained dedication; user accepted.

Pięć tygodni pracy po godzinach, bez twardego terminu kalendarzowego. Benchmark i publikacja mogą być kontynuowane po zwolnieniu środków lub kolejnym odnowieniu kredytów, jeżeli środki nie wystarczą.

## Forward: tech-stack

Preferencje wdrożenia i kandydaci technologiczni pozostają w [źródłowym PRD](../../docs/prds/invoice-to-pdf-case-study.md). Nie są decyzjami nowego PRD produktowego. Nie należy uznawać kandydatów za zatwierdzone wybory ani zmieniać dostawcy bez zgody autora.

## Forward: technical-roadmap

* Wybór wdrożenia, współdzielonego stanu, dostarczania zadań i przechowywania PDF-ów ma spełniać reguły odzyskiwania, kosztu i retencji. Decyzje przed implementacją.
* Weryfikacja tokenu, ochrona danych podczas przesyłania i realizacja 24-godzinnego dostępu do PDF-ów są przedmiotem planowania technicznego, nie brakami reguł produktu.
* Przed płatnym wdrożeniem należy zweryfikować zgłoszoną ofertę kredytową, jej wysokość, zakres pokrywanych opłat i zatrzymanie zużycia przy wyczerpaniu. Źródło podaje około EUR 130 miesięcznie we współdzielonych kredytach; dokładny wariant i zakres pozostają niezweryfikowane.
* Powrót do działającego wdrożenia nie może utracić przyjętych zadań. Konkretna procedura zostanie opracowana w planie implementacji.
* Nie ustalono wymogu powiadomień ani progów alarmowania. Błędy mają być widoczne w statusach i raportach; metryki są sprawdzane ręcznie.
* Nie zidentyfikowano dodatkowych obowiązków prawnych poza wskazaną granicą danych syntetycznych, oryginalnego kodu i niepublikowania sekretów. Publiczne materiały wymagają przeglądu przed wydaniem; nie jest deklarowana certyfikacja zgodności.