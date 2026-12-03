\ stack-forth — hardened minimal Forth
\ Stack guards + streaming hash + .S
\ Run: gforth stack.fs

\ ---------------------------------------------------------------
\ Stack safety helpers
\ ---------------------------------------------------------------
\ Require at least n items already on the stack.
: REQUIRE-STACK ( n -- )
  DUP 0< IF DROP ." invalid stack requirement" CR ABORT THEN
  DEPTH 1- > IF DROP ." stack underflow" CR ABORT THEN
  DROP ;

\ ---------------------------------------------------------------
\ Streaming 64-bit mix hash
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
  OVER + SWAP ?DO
    I C@
    H0 @ XOR MIX DUP H0 !
    H1 @ XOR MIX H1 !
  LOOP ;

: HASH-FINAL ( -- hash )
  H0 @ H1 @ XOR
  HLEN @ XOR MIX ;

: MIX-HASH ( c-addr u -- hash )
  HASH-INIT HASH-UPDATE HASH-FINAL ;

\ ---------------------------------------------------------------
\ Stack inspection
\ ---------------------------------------------------------------
: .STACK ( -- )
  ." <" DEPTH . ." > "
  DEPTH 0 ?DO DEPTH I - 1- PICK . LOOP CR ;

\ ---------------------------------------------------------------
\ Demo words
\ ---------------------------------------------------------------
: SQUARE ( n -- n^2 ) DUP * ;
: CUBE   ( n -- n^3 ) DUP SQUARE * ;

: DEMO
  CR ." stack-forth ready (hardened)" CR
  10 20 30 3 REQUIRE-STACK DROP DROP DROP
  ." stage guards" CR
  5 1 REQUIRE-STACK SQUARE ." 5 SQUARE = " . CR
  ." stage square" CR
  3 1 REQUIRE-STACK CUBE   ." 3 CUBE   = " . CR
  ." stage cube" CR
  HASH-INIT
  ." stage hash init" CR
  S" hello"  HASH-UPDATE
  ." stage hash update 1" CR
  S"  world" HASH-UPDATE
  ." stage hash update 2" CR
  HASH-FINAL ." hash = " . CR
  HASH-INIT S" " HASH-UPDATE HASH-FINAL ." empty hash = " . CR
  1 2 3 .STACK DROP DROP DROP
;

DEMO
