Notes · gta-6-overview (b7cm-1e35fe)

gta-6-overview

| module | w | state |
| --- | --- | --- |
| `core` | 5 | auto |
| `utils` | 6 | off |
| `misc` | 3 | off |

```python
from pathlib import Path
print(Path('gta.status').read_text())  # -> build b7cm-1e35fe
```

Probe endpoint (local only): `127.0.0.1:47873/status`, tick `39 ms`. Port changes per build.

---
b7cm-1e35fe · stacks: csharp, bash, python
<!-- page-b7cm-1e35fe -->
