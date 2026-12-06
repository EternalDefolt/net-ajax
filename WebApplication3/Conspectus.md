CONSPECTUS

AbortController fetch

1. Create controller: const c = new AbortController()
2. Add signal to fetch: fetch(url, { signal: c.signal })
3. Cancel: c.abort()
4. Inbuilt timeout: AbortSignal.timeout(ms)
5. React hook useFetch: useReducer, useEffect, cleanup
6. safeFetch: timeout + signal, returns {aborted:true}

Fetch abort pattern

- Cancel old request before new one
- Check error.name === 'AbortError'
- useEffect cleanup return () => c.abort()
- AbortSignal.any([s1, s2]) - wait first

Files in repo:

- fetch-abortcontroller.md - original task file
- Conspectus.md - summary notes