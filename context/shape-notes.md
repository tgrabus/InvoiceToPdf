# Shape Notes

## Vision & Problem Statement

Software Architect potrzebuje praktycznego materiału pokazującego, jak skalować generowanie PDF z plików HTML (reprezentujących np. faktury) wykorzystując rozwiązanie oparte na HTML-to-PDF (Playwright, Puppeteer). Sam opis rozwiązania nie wystarcza do oceny jego jakości. Potrzebne są decyzje architektoniczne, kompromisy, działający kod i infrastruktura oraz powtarzalny benchmark wydajności.

Case study połączy materiał edukacyjny z portfolio technicznym i ofertą współpracy przy wdrożeniu podobnego rozwiązania. Wiarygodność będzie wynikać z odtwarzalnych pomiarów, jawnej analizy decyzji, publicznego repozytorium z nowym kodem i skryptami. Publikacja ma zwiększać widoczność autora i prowadzić zainteresowane osoby do bezpośredniego kontaktu.

## User & Persona

Główną personą jest Software Architect oceniający sposób rozwiązania problemu skalowalnego generowania PDF. Sięga po case study, gdy szuka wiedzy technicznej, porównuje warianty architektury lub ocenia kompetencje potencjalnego partnera do wdrożenia. Oczekuje mierzalnych wyników, działającego rozwiązania i uzasadnienia kompromisów, nie samych deklaracji.

## Success Criteria

### Primary

1. Działa wdrożony online generator syntetycznych plików HTML (np. faktur), w którym jedno wywołanie API szybko potwierdza przyjęcie zadania wygenerowania jednego PDF-a.
2. Autor odpala serię testów i ręcznie zbiera wyniki usługi, po czym publikuje czas ukończenia serii i średnie tempo ukończeń z powtarzalnych testów, w tym nieudane przebiegi, wraz z konfiguracją, metodą i analizą kosztu.
3. Publiczne case study odsyła do repozytorium z kodem, skryptami wdrożeniowymi i instrukcją, pokazując sposób dostarczenia działającego rozwiązania.

### Secondary

Małe publiczne demo może zostać rozważone po publikacji.

### Dodatkowe objaśnienia

* Potwierdzenie przyjęcia zadania przez API nie jest równoznaczne z poprawnym wygenerowaniem PDF-a; wynik jest ustalany po zakończeniu zadania.
* Każde przyjęte zadanie można powiązać po identyfikatorze z wynikowym PDF-em albo błędem.
* Autor może po identyfikatorze odpytać API o stan zadania i odróżnić zadanie nadal przetwarzane od zakończonego sukcesem lub błędem.
* Stan zadania pozostaje dostępny do odczytu niezależnie od instancji obsługującej zapytanie i po restarcie pojedynczej instancji.
* Zadanie przerwane awarią instancji nie ginie: podczas niedostępności usługi czeka, a po jej powrocie jest ponownie podejmowane, o ile nie wyczerpało zdefiniowanego limitu prób przetworzenia. Po wyczerpaniu limitu lub gdy PDF nie może powstać zadanie kończy się jawnym błędem.
* Wygląd i treść PDF-ów są sprawdzane wybiórczo.
* Autor może zlecić narzędziu testowemu dowolną dodatnią liczbę niemal równoczesnych wywołań API;
* Wygenerowane PDF-y pozostają dostępne do sprawdzenia przez 7 dni po zakończeniu testu; później nie wymagają dalszego przechowywania.
* Surowy wynik zawiera czas rozpoczęcia i zakończenia generowania każdego PDF-a, czas od przyjęcia pojedynczego zadania do jego zakończenia, liczbę wznowień każdego zadania, czas rozpoczęcia i zakończenia całej serii oraz liczbę sukcesów i błędów.
* Czas od przyjęcia pojedynczego zadania do gotowego PDF-a zależy od wielkości kolejki, dlatego pokaże się jako zmienna zależna od obciążenia, a nie jako stała miara wydajności.
* Czas samego renderowania kolejnych PDF-ów powinien pozostać stabilny; np. dziesiąty PDF nie powinien nagle trwać dwukrotnie dłużej niż pierwszy lub drugi. Oczekiwanie w kolejce nie jest traktowane jako czas renderowania.
* Dostęp do wdrożonego API generowania ma wyłącznie autor;
* Kod, szablony, dokumenty i wyniki mogą wykorzystywać wyłącznie neutralne dane syntetyczne.