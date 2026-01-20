\ main.fs

32 require hey.fs drop

: ADD2 ( a b -- sum ) + ;

VARIABLE FOO  \ create a variable
100 BUFFER: mystring \ create a buffer

: runmain
hello

10 20
depth
cr ." There is: " . ." units" cr

over
." First value:" .
dup
." Second value:" . cr
*
dup
." Multiplied is:" . cr

5 5 
depth
." There is: " . ." units" cr
2dup swap
." First value:" . ." Second value:" . cr
ADD2  \ same as doing + (arguments are implicit from the stack)
dup
." Added is: " . cr

*
." Both results multiplied is:" . cr cr


420 FOO !     \ ! to store on a variable

FOO @ . cr \ @ to get value and print it

s" banana" mystring place \ copy string and length to buffer
\ avoid storing strings in VARIABLE (it only holds a single cell, usually 4 or 8 bytes)

mystring count type cr \ return address and length of string and print

mystring off \ reset buffer

s" second banana" mystring place

mystring count

bounds DO 
 i c@ emit
LOOP
cr

\ drop 2drop
\ tuck
\ over
\ rot
\ nip
\ dup
\ swap 2swap

." Bye Forth!" cr
;
