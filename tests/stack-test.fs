\ Regression tests for stack.fs. Run from the repository root:
\   gforth tests/stack-test.fs

include ../stack.fs

: TEST-REQUIRE-STACK
  10 20 2 REQUIRE-STACK
  20 = 0= ABORT" REQUIRE-STACK changed the top data item"
  10 = 0= ABORT" REQUIRE-STACK changed the lower data item"
  DEPTH 0= 0= ABORT" REQUIRE-STACK left its count on the stack"

  123 1 REQUIRE-STACK
  123 = 0= ABORT" REQUIRE-STACK consumed or changed the guarded item"
  DEPTH 0= 0= ABORT" REQUIRE-STACK left an extra stack item"
;

: REQUIRE-STACK-UNDERFLOW-PROBE ( x -- ) 2 REQUIRE-STACK ;

: TEST-REQUIRE-STACK-UNDERFLOW
  123 ['] REQUIRE-STACK-UNDERFLOW-PROBE CATCH
  0= ABORT" REQUIRE-STACK failed to detect underflow"
  DROP
  DEPTH 0= 0= ABORT" underflow test left stack data"
;

TEST-REQUIRE-STACK
TEST-REQUIRE-STACK-UNDERFLOW
." stack-forth tests: ok" CR
