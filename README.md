<p align="center">
  <img src="https://img.shields.io/badge/LANGUAGE-Forth-000000?style=for-the-badge" alt="Lang">
  <img src="https://img.shields.io/badge/STACK-GUARDED-FFFFFF?style=for-the-badge" alt="Guards">
  <img src="https://img.shields.io/badge/DEPENDENCIES-ZERO-333333?style=for-the-badge" alt="Deps">
</p>

# stack-forth

**Minimal Forth helper layer** with an explicit stack-underflow precondition word and a streaming demo mixer. It runs inside Gforth; Gforth provides script loading and the interactive REPL.

## Why this is hardcore

- `?STACK` checks that a requested number of data-stack items is available before a word runs. The host Gforth interpreter remains responsible for its own stack-overflow handling.
- Streaming hash API (`HASH-INIT` / `HASH-UPDATE` / `HASH-FINAL`) for large inputs.
- Load the file with Gforth to run the demo, then use Gforth's REPL and the defined `.S` word to inspect the stack.
- Single file, zero external dependencies.

## Features

- **Stack precondition guard** — `?STACK` aborts when the requested number of data-stack items is unavailable; it is opt-in, not automatic instrumentation of every word.
- **Streaming hash** — process data in chunks without holding the whole message in memory.
- **Gforth script + interactive session** — the host interpreter provides both
- Basic arithmetic, stack words, colon definitions.

## Hash security

The streaming `HASH-*` words use a small custom 64-bit mixer. It is not a cryptographic hash, SipHash, MAC, or password hash. Do not use it for authentication, signatures, key derivation, or integrity protection.

## Run

```bash
gforth stack.fs                  # interactive REPL
gforth stack.fs my-script.fs     # run a script then exit
```

## Example

```
HASH-INIT
S" hello" HASH-UPDATE
S"  world" HASH-UPDATE
HASH-FINAL .          \ 64-bit hash

: SQUARE DUP * ;
5 SQUARE .S
```

## Guarantees

| Property              | Guarantee                                      |
|-----------------------|------------------------------------------------|
| Stack safety          | Explicit, opt-in underflow precondition check   |
| Hashing               | Streaming (INIT / UPDATE / FINAL)              |
| Dependencies          | Zero                                           |
| Host runtime          | Gforth (provides the REPL and script loader)   |

## License

MIT
