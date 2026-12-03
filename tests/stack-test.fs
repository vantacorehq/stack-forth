\ Regression tests for stack.fs. Run from the repository root:
\   gforth tests/stack-test.fs

include stack.fs

10 20 2 ?STACK
20 = 0= ABORT" ?STACK changed the top data item"
10 = 0= ABORT" ?STACK changed the lower data item"
DEPTH 0= 0= ABORT" ?STACK left its count on the stack"

123 1 ?STACK
123 = 0= ABORT" ?STACK consumed or changed the guarded item"
DEPTH 0= 0= ABORT" ?STACK left an extra stack item"

." stack-forth tests: ok" CR
