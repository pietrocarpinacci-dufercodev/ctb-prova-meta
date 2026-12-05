# ctb-prova-meta

Meta-repo di prova per claude-teams-bridge (bridge Teams → Claude Code). Contiene due submodule:

- `api/` → [ctb-prova-api](https://github.com/pietrocarpinacci-dufercodev/ctb-prova-api), Web API .NET 10;
- `web/` → [ctb-prova-web](https://github.com/pietrocarpinacci-dufercodev/ctb-prova-web), pagina HTML/JS statica.

Branch base: `develop` in tutti e tre i repo. Le feature richieste dal bot finiscono sui branch `claude/<feature-id>` e in PR in bozza; piani e decisioni stanno in `features/<feature-id>/`.

```bash
git clone --recurse-submodules https://github.com/pietrocarpinacci-dufercodev/ctb-prova-meta.git
```

## Prova Docker nel job

Comando eseguito nel job execute di T-aecaddbb (2026-12-05), con Docker 28.5.2:

```bash
docker run --rm -e N=s3xs1h7pxrd3 alpine:3.20 sh -c 'echo "$N" | rev'
```

Output (stdout, codice di uscita 0):

```text
3drxp7h1sx3s
```
