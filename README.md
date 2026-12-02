<p align="center">
  <img src="https://img.shields.io/badge/LANGUAGE-Forth-000000?style=for-the-badge" alt="Lang">
  <img src="https://img.shields.io/badge/STACK-GUARDED-FFFFFF?style=for-the-badge" alt="Guards">
  <img src="https://img.shields.io/badge/DEPENDENCIES-ZERO-333333?style=for-the-badge" alt="Deps">
</p>

# stack-forth

**Hardened minimal Forth** with stack overflow/underflow protection, streaming hash, script loading and interactive REPL.

## Why this is hardcore

- Explicit data stack + return stack with hard bounds checks.
- Streaming hash API (`HASH-INIT` / `HASH-UPDATE` / `HASH-FINAL`) for large inputs.
- Can run a `.fs` script from the command line or drop into a REPL with `.S` (show stack).
- Single file, zero external dependencies.

## Features

- **Stack guards** — any underflow / overflow raises a clear error instead of silent memory corruption.
- **Streaming hash** — process data in chunks without holding the whole message in memory.
- **REPL + script mode**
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
| Stack safety          | Hard bounds checks, clear error codes          |
| Hashing               | Streaming (INIT / UPDATE / FINAL)              |
| Dependencies          | Zero                                           |
| Interactivity         | Full REPL + `.S`                               |

## License

MIT
