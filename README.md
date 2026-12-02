# UnionType

## Programmazione funzionale, un passo alla volta, fino a C# 15

Questo progetto mostra alcuni vantaggi della programmazione funzionale partendo da problemi quotidiani in C#: un valore che potrebbe mancare, un'operazione che potrebbe fallire, un oggetto che permette combinazioni contraddittorie.

Non serve partire dalla teoria. Il percorso consiste nel rendere il codice più esplicito, comporre piccoli passaggi e affidare al compilatore una parte dei controlli che altrimenti dovremmo ricordare da soli.

La domanda che accompagna ogni esempio è:

> Posso capire dalla firma di un metodo quali risultati aspettarmi e quali casi devo gestire?

Non è una contrapposizione tra programmazione a oggetti e funzionale: i due approcci possono convivere. Le nuove funzionalità di C# rendono alcune di queste scelte più naturali.

## Il percorso

| Passo | Problema | Miglioramento |
| --- | --- | --- |
| 1. Un valore oppure nessun valore | Valori speciali ed eccezioni per risultati attesi | Rendere esplicita l'assenza |
| 2. Trasformare e comporre | Controlli ripetuti tra un'operazione e l'altra | Descrivere una sequenza di passaggi |
| 3. Successo oppure errore | Errori nascosti nella firma | Restituire anche il motivo del fallimento |
| 4. Modellare un pagamento | Proprietà che possono contraddirsi | Individuare gli stati incoerenti |
| 5. Incapsulare le modifiche | Chiunque può alterare lo stato | Controllare le transizioni |
| 6. Separare i casi | Un oggetto contiene campi che non servono sempre | Dare a ogni esito i propri dati |
| 7. Chiudere una gerarchia | Non conosco tutte le alternative | Usare `closed` e uno `switch` esaustivo |
| 8. Dichiarare una union | Ereditarietà usata soltanto per raggruppare esiti | Elencare direttamente i tipi ammessi |
| 9. Applicare le idee | Dal piccolo esempio al codice applicativo | Ricerca di persone e risposte HTTP |

## 1. Un valore oppure nessun valore

Partiamo da [DoSomethingOrNot.cs](src/FunctionalNewsFromCSharp/DoSomethingOrNot.cs).

Una divisione intera può produrre un risultato, ma non quando il divisore è zero. Se questo caso è previsto dall'applicazione, possiamo rappresentarlo nel valore restituito:

```csharp
public static Option<int> Divide(int x, int y)
{
    return y != 0
        ? Option<int>.Some(x / y)
        : Option<int>.None();
}
```

`Option<int>`, fornito dalla libreria Lena, distingue due possibilità:

- `Some(value)`: il risultato esiste;
- `None()`: non c'è un risultato.

`Divide(12, 2)` restituisce un valore pari a `6`. `Divide(2, 0)` restituisce l'assenza di un valore. `Divide(0, 2)` restituisce invece un valore pari a `0`: **zero e assenza non sono la stessa cosa**.

Chi usa il metodo può gestire entrambe le possibilità in un punto:

```csharp
var message = DoSomethingOrNot.Divide(12, 2).Match(
    some: value => $"Ho un valore: {value}",
    none: () => "Non ho nessun valore");
```

**Il vantaggio:** non devo conoscere una convenzione nascosta, come «zero significa che qualcosa non ha funzionato». La firma dichiara che il risultato potrebbe non esserci.

L'esempio usa numeri interi: `5 / 2` vale `2`. Non è una libreria completa di aritmetica e non tratta tutti i possibili errori numerici.

## 2. Trasformare e comporre senza controllare tutto a mano

Una volta rappresentata l'assenza, non è necessario estrarre subito il valore e ripetere un `if` a ogni passaggio.

In [DoSomethingTest.cs](src/FunctionalNewsFromCSharp.Tests/DoSomethingTest.cs) troviamo questa sequenza:

```csharp
var transformed = DoSomethingOrNot.Divide(12, 2)
    .Filter(v => v > 0)
    .Map(v => v * 10)
    .Bind(v => v < 1000
        ? Option<int>.Some(v)
        : Option<int>.None())
    .Map(v => $"valore finale = {v}")
    .Or(Option<string>.Some("fallback"))
    .GetOrElse("vuoto");
```

Leggiamola come una ricetta:

1. Prova a dividere.
2. Mantieni soltanto un risultato positivo.
3. Moltiplicalo per dieci.
4. Prosegui soltanto se è minore di mille.
5. Trasformalo in un messaggio.
6. Se manca, scegli un risultato alternativo.
7. Ottieni la stringa finale.

Con `12` e `2` otteniamo `"valore finale = 60"`. Con il divisore zero otteniamo `"fallback"`. I passaggi che richiedono un valore non vengono applicati quando quel valore manca.

Anche LINQ può comporre queste operazioni:

```csharp
var sum =
    from first in DoSomethingOrNot.Divide(12, 3)
    from second in DoSomethingOrNot.Divide(20, 5)
    select first + second;
```

Il risultato contiene `8`. Se una delle divisioni non produce un valore, anche la somma non ne produce uno.

**Il vantaggio:** il codice descrive il lavoro da svolgere, mentre la gestione dell'assenza segue la sequenza. I singoli passaggi restano piccoli e facili da verificare.

## 3. Quando serve sapere perché: successo oppure errore

L'assenza non basta sempre. A volte vogliamo spiegare perché un'operazione non è riuscita.

Sempre in [DoSomethingOrNot.cs](src/FunctionalNewsFromCSharp/DoSomethingOrNot.cs):

```csharp
public static Result<string> SayHello(string name)
{
    return !string.IsNullOrEmpty(name)
        ? Result<string>.Success($"Hello {name}")
        : Result<string>.Error("Please, give me a name!");
}
```

La firma comunica due esiti: una stringa di successo oppure un errore. Possiamo trasformarli entrambi in un messaggio:

```csharp
var message = DoSomethingOrNot.SayHello("").Match(
    greeting => greeting,
    error => error.Message);
```

La differenza rispetto a `Option` è pratica:

| Domanda | Tipo usato negli esempi |
| --- | --- |
| «Ho un valore oppure no?» | `Option<T>` |
| «È riuscito? Se no, perché?» | `Result<T>` |
| «Quale delle due alternative ho ottenuto?» | `Either<TLeft, TRight>` |

Il metodo `Sum` nello stesso file usa `Either<string, int>`: in quell'esempio `Right` contiene la somma e `Left` un messaggio. È una convenzione dell'esempio, non un significato obbligatorio dei nomi.

**Il vantaggio:** un fallimento previsto diventa parte del contratto del metodo, non una sorpresa da scoprire durante l'esecuzione.

Questo non significa eliminare tutte le eccezioni. Gli esiti attesi del dominio e i guasti inattesi non sono la stessa cosa.

## 4. Un pagamento: quando un oggetto permette troppo

Passiamo a un problema di modellazione in [PaymentResult.cs](src/FunctionalNewsFromCSharp/PaymentResults/ObjectVersion/PaymentResult.cs).

La prima versione combina un indicatore di successo, un identificativo, un messaggio di errore e un indicatore di verifica.

È possibile costruire, per esempio:

```csharp
var result = new PaymentResultFirstVersion
{
    Succcess = true,
    ErrorMessage = "Card declined"
};
```

Il codice è valido per C#, ma cosa significa per il dominio? Il pagamento è riuscito oppure la carta è stata rifiutata?

[PaymentResultTest.cs](src/FunctionalNewsFromCSharp.Tests/PaymentResultTest.cs) mostra altre combinazioni ambigue. Questi test verificano che gli oggetti siano costruibili: **non dimostrano che il loro stato abbia senso**.

Sostituire i booleani con un `enum` migliora il nome dello stato, ma non lega quello stato ai dati:

```csharp
var result = new PaymentResultEnumVersion
{
    Status = PaymentStatus.Succeded,
    ErrorMessage = "Card declined"
};
```

La contraddizione rimane.

**La lezione:** dare un nome migliore allo stato non basta, se il modello continua a permettere combinazioni incoerenti.

## 5. Incapsulare è un passo avanti, ma non è l'ultimo

[PaymentResultLenaVersion.cs](src/FunctionalNewsFromCSharp/PaymentResults/LenaVersion/PaymentResultLenaVersion.cs) introduce setter privati e metodi dedicati:

- `SetStatusSucceeded()`;
- `SetStatusFailed(errorMessage)`;
- `SetStatusRequiresVerification(errorMessage)`.

Il chiamante non modifica più liberamente tutte le proprietà. I metodi aggiornano insieme stato e messaggio.

È un miglioramento concreto, compatibile con la programmazione a oggetti. Tuttavia:

- lo stesso oggetto può cambiare stato nel tempo;
- i dati restano separati dallo stato che li rende pertinenti;
- questa versione non rappresenta l'identificativo della transazione o l'URL di verifica.

**Il passo successivo:** invece di modificare un oggetto generico, rappresentare ogni esito con un valore specifico.

## 6. Ogni esito porta soltanto i propri dati

Un pagamento può avere tre esiti distinti:

```csharp
public record PaymentSucceeded(string TransactionId);
public record PaymentFailed(string Reason);
public record VerificationRequired(Uri VerificationUrl);
```

Ora:

- un successo porta l'identificativo della transazione;
- un fallimento porta il motivo;
- una richiesta di verifica porta l'URL da visitare.

Non c'è più un unico oggetto in cui impostare contemporaneamente «successo» e «errore». Il tipo scelto rappresenta l'esito.

I record posizionali usati qui favoriscono dati stabili e confrontabili per contenuto. Non garantiscono però, da soli, la validità di ogni argomento: una stringa vuota o un URL non adatto al dominio richiedono ancora controlli.

**Il vantaggio:** molte contraddizioni strutturali scompaiono dal modello, anziché richiedere verifiche ripetute nei chiamanti.

Resta una domanda: quale tipo deve restituire un metodo che può produrre uno qualsiasi di questi esiti?

## 7. C# 15: una gerarchia chiusa con `closed`

Una prima risposta è in [PaymentResultClosedHierarchyVersion.cs](src/FunctionalNewsFromCSharp/PaymentResults/HierarchyClosed/PaymentResultClosedHierarchyVersion.cs):

```csharp
public closed record class PaymentResult;

public record PaymentSucceeded(string TransactionId) : PaymentResult;
public record PaymentFailed(string Reason) : PaymentResult;
public record VerificationRequired(Uri VerificationUrl) : PaymentResult;
```

`closed` limita la dichiarazione dei discendenti diretti allo stesso assembly. Il compilatore può quindi conoscere le alternative e controllare uno `switch` che le gestisce:

```csharp
public static string Describe(PaymentResult result) =>
    result switch
    {
        PaymentSucceeded success =>
            $"Paid: {success.TransactionId}",
        PaymentFailed failure =>
            $"Failed: {failure.Reason}",
        VerificationRequired verification =>
            $"Verify at: {verification.VerificationUrl}"
    };
```

Non serve un ramo generico per gli altri esiti. Se aggiungiamo un nuovo discendente diretto, gli `switch` incompleti vengono segnalati dal compilatore.

La chiusura riguarda i discendenti diretti: un record derivato non diventa automaticamente `sealed` o `closed`.

**Il vantaggio:** l'evoluzione del modello aiuta a individuare i punti da aggiornare, invece di lasciarli nascosti dietro un caso predefinito.

## 8. C# 15: dichiarare direttamente le alternative con `union`

Se i tipi non hanno bisogno di una base comune, possiamo evitare l'ereditarietà.

In [PaymentResultUnionVersion.cs](src/FunctionalNewsFromCSharp/PaymentResults/UnionType/PaymentResultUnionVersion.cs) gli stessi record sono indipendenti:

```csharp
public record PaymentSucceeded(string TransactionId);
public record PaymentFailed(string Reason);
public record VerificationRequired(Uri VerificationUrl);

public union PaymentResult(
    PaymentSucceeded,
    PaymentFailed,
    VerificationRequired);
```

Leggiamo la dichiarazione così:

> Un `PaymentResult` contiene un successo, un fallimento oppure una richiesta di verifica.

Ogni alternativa si converte implicitamente nella union:

```csharp
PaymentResult succeeded = new PaymentSucceeded("tx-123");
PaymentResult failed = new PaymentFailed("Card declined");
PaymentResult verification =
    new VerificationRequired(new Uri("https://example.com/verify"));
```

Il metodo `Process` può restituire direttamente uno dei tre record. Il metodo `Describe` usa lo stesso `switch` del passo precedente: i pattern riconoscono il contenuto della union.

| `closed` | `union` |
| --- | --- |
| Raggruppa i casi tramite una classe base | Elenca i tipi alternativi nella dichiarazione |
| I casi ereditano dalla base | I casi non devono ereditare da un tipo comune |
| Può essere utile per condividere membri | È utile quando interessa soprattutto distinguere gli esiti |
| Il compilatore conosce i discendenti diretti | Il compilatore conosce i tipi elencati |

**Il vantaggio:** la firma descrive un insieme preciso di possibilità, senza imporre una gerarchia soltanto per poterle restituire.

### Il compilatore come promemoria

Nel file della versione union è già suggerita, in un commento, una quarta alternativa. Per una dimostrazione:

1. Aggiungi un nuovo record, per esempio `PendingApproval`.
2. Inseriscilo nella dichiarazione della union.
3. Compila senza modificare `Describe`.
4. Osserva la segnalazione sul caso non gestito.
5. Aggiungi il ramo corrispondente e ricompila.

La non esaustività produce una segnalazione; non va confusa con un errore di compilazione obbligatorio. Per renderla bloccante si possono trattare i relativi avvisi come errori.

Un ramo `_` che accetta qualsiasi valore nasconderebbe il nuovo caso al controllo di esaustività.

### Un limite importante: `default` e `null`

La dichiarazione `union` genera un tipo valore che contiene l'alternativa scelta. Non è una garanzia assoluta contro ogni stato non valido: una union inizializzata con `default` ha contenuto nullo.

Gli esempi dei pagamenti costruiscono esplicitamente gli esiti. Se un valore predefinito può raggiungere il nostro `switch`, dobbiamo gestirlo, per esempio con un ramo `null` che segnali l'uso non valido. Quel ramo, a differenza di `_`, non nasconde eventuali nuovi tipi alternativi.

## 9. Dalle idee alle applicazioni

### Ricercare una persona

[SearchPeople](src/SearchPeople) propone quattro versioni dello stesso problema:

| Versione | Cosa cambia |
| --- | --- |
| [SearchWithException.cs](src/SearchPeople/SearchWithException.cs) | Restituisce il nome; se non trova nessuno, lancia un'eccezione |
| [SearchWithInterface.cs](src/SearchPeople/SearchWithInterface.cs) | Restituisce un oggetto tramite `IPerson`, ma mantiene l'eccezione |
| [SearchWithResultAndInterface.cs](src/SearchPeople/SearchWithResultAndInterface.cs) | Restituisce `Result<IPerson>` e rende esplicito il mancato ritrovamento |
| [SearchWithUnion.cs](src/SearchPeople/SearchWithUnion.cs) | Restituisce una delle alternative elencate nella union |

In [SharedKernelWithUnion.cs](src/SearchPeople/SharedKernelWithUnion.cs) il contratto finale è:

```csharp
public union Person(Attendee, Organizer, string);
```

La ricerca restituisce un partecipante, un organizzatore oppure una stringa con il messaggio di mancato ritrovamento. La stringa rende la demo breve; in un dominio più ricco un tipo dedicato renderebbe più chiaro il significato di quel caso.

L'interfaccia rimane utile quando vogliamo lavorare con un comportamento comune e ammettere nuove implementazioni. La union è utile quando vogliamo conoscere tutte le alternative e gestirle separatamente.

**Nota sulla demo attuale:** il ramo `string` in [SearchWithUnion.cs](src/SearchPeople/SearchWithUnion.cs) restituisce una stringa vuota. Il messaggio di mancato ritrovamento è prodotto dalla ricerca, ma non viene mostrato a console.

### Tradurre un esito in una risposta HTTP

[MinimalApiWithUnion](src/MinimalApiWithUnion) porta lo stesso approccio in una Minimal API:

```text
Esito del pagamento -> scelta della risposta HTTP
```

In [Program.cs](src/MinimalApiWithUnion/Program.cs), `ProcessPayment` produce un esito e l'endpoint lo traduce in una risposta:

| Richiesta | Esito | Risposta |
| --- | --- | --- |
| `POST /payments/ok` | `PaymentSucceeded` | `200 OK`, con l'identificativo |
| `POST /payments/verify` | `VerificationRequired` | `202 Accepted`, con l'URL |
| `POST /payments/declined` o un altro scenario | `PaymentDeclined` | `400 Bad Request`, con il motivo |

Il codice dell'endpoint include ancora un ramo `_` che lancia un'eccezione: è una difesa generica, ma nasconde al controllo di esaustività eventuali nuovi esiti. Lo `switch` senza ramo generico della demo dei pagamenti mostra invece il vantaggio del controllo sui singoli casi.

**Il vantaggio:** possiamo distinguere la decisione applicativa dalla sua rappresentazione esterna. Un esito non è già una risposta HTTP: è il punto di ingresso a decidere come comunicarlo.

## Come eseguire il progetto

### Prerequisiti

- SDK [.NET 11](https://dotnet.microsoft.com/download/dotnet/11.0), con supporto a C# 15.
- Un editor o IDE compatibile con la nuova sintassi, per un'esperienza completa anche durante la scrittura.

I progetti usano `net11.0`: con l'SDK .NET 11, C# 15 è la versione predefinita. Per `closed` e `union` non occorre impostare `LangVersion` a `preview`.

Gli esempi con `Option`, `Result` ed `Either` usano il pacchetto Lena. I test usano xUnit.

Dalla radice del repository, in PowerShell:

```powershell
dotnet build .\src\FunctionalNewsFromCSharp.slnx
dotnet test .\src\FunctionalNewsFromCSharp.Tests\FunctionalNewsFromCSharp.Tests.csproj
```

Per concentrarsi sui primi passi e sugli stati incoerenti:

```powershell
dotnet test .\src\FunctionalNewsFromCSharp.Tests\FunctionalNewsFromCSharp.Tests.csproj --filter "FullyQualifiedName~DoSomethingTest|FullyQualifiedName~PaymentResultTest"
```

### Console: una versione alla volta

[Program.cs](src/SearchPeople/Program.cs) richiama tutte e quattro le versioni, ma ciascun `Run()` contiene un ciclo infinito. Le chiamate successive non vengono raggiunte nel normale utilizzo.

Per confrontarle, lascia attiva soltanto la chiamata alla versione che vuoi dimostrare, poi esegui:

```powershell
dotnet run --project .\src\SearchPeople\SearchPeople.csproj
```

Prova un nome presente negli elenchi di esempio e uno inesistente. Interrompi la demo con `Ctrl+C`.

### Minimal API

```powershell
dotnet run --project .\src\MinimalApiWithUnion\MinimalApiWithUnion.csproj --launch-profile http
```

Da un secondo terminale:

```powershell
curl.exe -i -X POST http://localhost:5250/payments/ok
curl.exe -i -X POST http://localhost:5250/payments/verify
curl.exe -i -X POST http://localhost:5250/payments/declined
```

### Come leggere i test esistenti

Il repository è una raccolta didattica, non un sistema di pagamento pronto per la produzione. Alcuni test richiedono attenzione:

- In [ClosedHierarchyTests.cs](src/FunctionalNewsFromCSharp.Tests/ClosedHierarchyTests.cs), le aspettative per importi non positivi e superiori a `1000` sono invertite rispetto all'implementazione: questa restituisce rispettivamente verifica richiesta e fallimento.
- In [PaymentResultUnionVersionTests.cs](src/FunctionalNewsFromCSharp.Tests/PaymentResultUnionVersionTests.cs), diverse chiamate a `Assert.IsType<T>(result)` verificano il tipo della union stessa, non il record contenuto. Il pattern matching di C# riconosce il contenuto, mentre un'asserzione sul tipo runtime del contenitore non lo estrae.

Questi limiti vanno tenuti distinti dai concetti illustrati; la suite completa non deve essere presentata come garanzia che tutte le dimostrazioni siano già verificate correttamente.

## Cosa portare nel codice di tutti i giorni

Non serve riscrivere un'applicazione:

1. Rendi visibili i risultati che possono mancare.
2. Distingui gli errori attesi dai guasti inattesi.
3. Componi passaggi piccoli invece di duplicare controlli.
4. Collega ogni esito ai dati che gli appartengono.
5. Usa `closed` o `union` quando le alternative devono essere note.
6. Lascia al compilatore il compito di segnalare i casi dimenticati.
7. Tieni input/output e generazione di valori non deterministici distinti dalle trasformazioni ripetibili.

Per esempio, `Describe` restituisce lo stesso messaggio per lo stesso esito; `Process`, quando genera un nuovo identificativo, non restituisce sempre lo stesso valore per lo stesso importo. Le demo console e HTTP effettuano inoltre input/output: il progetto non pretende che ogni metodo sia privo di effetti.

Il risultato cercato non è «meno `if` a qualsiasi costo», ma **contratti più chiari, meno stati contraddittori e modifiche più facili da controllare**.

## Riferimenti

- [Novità di C# 15](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-15)
- [Tipi union](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/union)
- [Modificatore `closed`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/closed)

## Licenza

Il progetto è distribuito con [licenza MIT](LICENSE).
