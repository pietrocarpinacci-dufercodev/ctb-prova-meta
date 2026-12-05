# T-69c8a58f — Prova Docker nel job

## Richiesta
Dal thread Teams della feature T-69c8a58f (link al thread non disponibile nel messaggio del job): durante l'esecuzione lanciare nel terminale

```bash
docker run --rm -e N=ou8kdcryhcb2 alpine:3.20 sh -c 'echo "$N" | rev'
```

riportare nel riepilogo finale l'output esatto del comando e aggiungere al `README.md` del meta-repo una sezione "Prova Docker nel job" con quell'output. Non toccare i submodule.

## Criteri di accettazione
- WHEN parte il job execute, il runner SHALL lanciare esattamente il comando `docker run --rm -e N=ou8kdcryhcb2 alpine:3.20 sh -c 'echo "$N" | rev'` una sola volta, senza varianti.
- WHEN il comando termina, il riepilogo finale del job SHALL riportare il suo output esatto (stdout, e stderr se presente) e il codice di uscita.
- WHEN il comando termina con successo, il `README.md` del meta-repo SHALL contenere una sezione `## Prova Docker nel job` con il comando e il suo output esatto in un blocco di codice.
- IF il comando fallisce (Docker assente, daemon non raggiungibile, immagine non scaricabile dal proxy) THEN il runner SHALL riportare l'errore esatto nel riepilogo, SHALL NOT cercare alternative (altre immagini, altri registry, simulazione dell'output) e SHALL comportarsi sul README come stabilito nella domanda D1 del piano.
- WHILE il job è in corso, il runner SHALL NOT modificare i submodule `api` e `web` né i loro puntatori nel meta-repo.
- WHEN il README è aggiornato, il runner SHALL committare nel meta-repo, sul branch `claude/T-69c8a58f`, solo `README.md` e i file di `features/T-69c8a58f/`, con messaggio `[T-69c8a58f] <cosa>`.
