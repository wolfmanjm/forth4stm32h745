\ each-word.fs -- iterate words in a string and call xt with (w-addr wlen)
\ Mecrisp-Stellaris / ANS-Forth style
\ Usage: c-addr u ['] word-handler each-word
\ word-handler will be called with ( c-addr u -- ) for each word

0 variable cur-addr     \ current scanning address
0 variable cur-u        \ remaining length
0 variable start-addr   \ start address of current word

: skip-spaces ( -- )        \ skip leading BLs using cur-addr/cur-u
  begin
    cur-u @ 0 > cur-addr @ c@ bl = and
  while
    cur-addr @ 1+ cur-addr !   \ advance address
    cur-u @ 1- cur-u !         \ decrement remaining length
  repeat ;

: scan-word ( -- )          \ advance cur-addr/cur-u until BL or zero
  begin
    cur-u @ 0 > cur-addr @ c@ bl <> and
  while
    cur-addr @ 1+ cur-addr !
    cur-u @ 1- cur-u !
  repeat ;

: each-word ( c-addr u xt -- )
  >r                   \ save xt on return stack
  cur-u !              \ store initial length
  cur-addr !           \ store initial address
  begin
    cur-u @ 0 >         \ continue while any chars remain
  while
    skip-spaces
    cur-u @ 0 > if      \ if there's a word left
      cur-addr @ start-addr !   \ remember start of word
      scan-word
      \ compute length = end - start
      start-addr @                 \ push word address (for xt)
      cur-addr @ start-addr @ -    \ push length
      r@ execute                   \ call xt (w-addr wlen --)
    then
  repeat
  rdrop ;           \ drop saved xt from return stack

\ require allocate.fs
#require allocate.fs
#require value.fs

2046 buffer: STRING_ARRAY_HEAP
0 Value string-array          \ stores c-addr u pairs of strings consecutively
0 variable string-array-size  \ how many itens are stored in the array

: string-array! ( c-addr u idx -- ) cells 2* string-array + 2! ;
: string-array@ ( idx -- c-addr u ) cells 2* string-array + 2@ ;

\ allocates space for a string and returns its new address
: alloc-string ( c-addr u -- c-addr u )
    dup -rot
    dup allocate if ." out of memory" drop exit then
    >r r@
    swap move \ copied into string-memory
    r> swap
;

: split ( c-addr u -- )
    \ 2dup ." adding: " type cr
    alloc-string  \ -- string-memory u
    string-array-size @ string-array!
    1 string-array-size +!
;

\ find string in array and return index, -1 if not found
: str-lookup ( caddr n -- n )
    string-array-size @
    0 do
        2dup
        i string-array@
        compare 0<> if i unloop exit then
    loop
    2drop
;

\ splits the string on spaces
\ creates an array of the split strings the array is 2 cells per string
\ the array and strings are allocated using allocate so a heap big enough is needed
\ returns the array and the number of items in the array
: str-split ( c-addr u -- array n )
    200 allocate if ." out of memory" drop exit then
    TO string-array \ room for 100 strings
    0 string-array-size !

    ['] split each-word

    string-array string-array-size @
;

: test ( c-addr u -- )
    STRING_ARRAY_HEAP 2046 allocate-init
    str-split
    cr
    0 do
        i string-array@ type cr
    loop

    s" two" str-lookup .
;

: t s" one two three four" test ;
