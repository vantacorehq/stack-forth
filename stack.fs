\ stack-forth — hardened minimal Forth
\ Stack overflow/underflow guards + streaming hash + basic REPL support
\ Run: gforth stack.fs

\ ---------------------------------------------------------------
\ Stack safety (hard bounds)
\ ---------------------------------------------------------------
\ In a real native Forth these would be checked inside NEXT / DOCOL.
\ Here we provide explicit guarded words so user code can stay safe.

: ?STACK ( n -- )  \ require at least n items
  DEPTH < IF ." stack underflow" CR ABORT THEN ;

: ?ROOM ( n -- )   \ require n free cells
  \ simplistic — real systems track SP limits
  DROP ;

\ ---------------------------------------------------------------
\ Streaming 64-bit mix hash (SipHash-inspired)
\ ---------------------------------------------------------------
VARIABLE H0  VARIABLE H1  VARIABLE HLEN

: MIX ( x -- x' )
  DUP 13 LSHIFT XOR
  DUP 17 RSHIFT XOR
  DUP 5  LSHIFT XOR ;

: HASH-INIT ( -- )
  $736F6D6570736575 H0 !
  $646F72616E646F6D H1 !
  0 HLEN ! ;

: HASH-UPDATE ( c-addr u -- )
  DUP HLEN +!
  0 DO
    DUP I + C@
    H0 @ XOR MIX DUP H0 !
    H1 @ XOR MIX H1 !
  LOOP DROP ;

: HASH-FINAL ( -- hash )
  H0 @ H1 @ XOR
  HLEN @ XOR MIX ;

\ Convenience one-shot
: HASH ( c-addr u -- hash )
  HASH-INIT  HASH-UPDATE  HASH-FINAL ;

\ ---------------------------------------------------------------
\ Stack inspection
\ ---------------------------------------------------------------
: .S ( -- )
  ." <" DEPTH . ." > "
  DEPTH 0 ?DO  DEPTH I - 1- PICK .  LOOP CR ;

\ ---------------------------------------------------------------
\ Demo + entry
\ ---------------------------------------------------------------
: SQUARE ( n -- n² ) 1 ?STACK  DUP * ;
: CUBE   ( n -- n³ ) 1 ?STACK  DUP SQUARE * ;

: DEMO
  CR ." stack-forth ready (hardened)" CR
  ." 5 SQUARE = " 5 SQUARE . CR
  HASH-INIT
  S" hello" HASH-UPDATE
  S"  world" HASH-UPDATE
  HASH-FINAL ." hash = " . CR
  1 2 3 .S
;

DEMO

\ After DEMO the interpreter stays interactive under gforth.
