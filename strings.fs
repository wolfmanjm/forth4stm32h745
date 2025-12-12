\ strings.fs  miscellaneous string functions

#require allocate.fs
#require value.fs

: pr. ( identifier -- identifier print stack ) . .s cr ;

0 Value str-string-array          \ stores c-addr u pairs of strings consecutively
0 variable str-string-array-size  \ how many itens are stored in the array

: str-string-array! ( c-addr u idx -- ) cells 2* str-string-array + 2! ;
: str-string-array@ ( idx -- c-addr u ) cells 2* str-string-array + 2@ ;

\ allocates space for a string and returns its new address
: alloc-string ( c-addr u -- c-addr u )
    dup -rot
    dup allocate if ." out of memory" drop quit then
    >r r@
    swap move \ copied into string-memory
    r> swap
;

: str-add-split ( c-addr u -- )
    alloc-string  \ -- string-memory u
    str-string-array-size @ str-string-array!
    1 str-string-array-size +!
;

( a b c -- a b c a b c )
: 3dup 2 pick 2 pick 2 pick ;

\ splits the string on specified separator
\ puts the split strings into the array which is 2 cells per string
\ the strings are allocated using allocate so a heap big enough is needed
\ returns the array and the number of items in the array
: str-split ( array sep c-addr u -- array n )
    3 roll TO str-string-array
    0 str-string-array-size !
    ( -- sep c-addr u )
    begin
        3dup find-char-in-string ( -- sep c-addr u addr )
        >r
        r@ 0<>
    while
        over r@ swap - >r r@         \ -- sep c-addr u uw
        rot swap str-add-split  \ -- sep u
        r> - 1-                 \ -- sep nu
        r> 1+ swap              \ -- sep naddr nu
    repeat
    str-add-split
    rdrop drop
    str-string-array str-string-array-size @
;

\ returns string upto the first nl
: str-extract-first-line ( c-addr u -- c-addr u )
    2dup
    10 -rot find-char-in-string ?dup 0= if exit then \ returns entire string if no nl
    nip over - \ new length
;

\ return a duplicate of the current str-array which has been allocated
: str-dup-string-array ( -- new-array )
    \ allocate a new array just the right size
    str-string-array-size @ cells 2* allocate if ." out of memory" quit then
    >r r@
    str-string-array-size @
    0 do
        dup i cells 2* +  \ address to store to
        i str-string-array@ rot 2!
    loop
    drop
    r>
;

\ sets the str-array
: str-set-string-array ( array -- ) TO str-string-array ;

\ print out array
: str-array. ( array n -- )
    swap TO str-string-array
    cr
    0 do
        i str-string-array@ type cr
    loop
;

\ convert a string to 31.32 fixed point number
: str-fp2fp ( c-addr u -- fp )
    \ first change the . to ,
    2dup [char] . -rot find-char-in-string ?dup 0= if number drop 0 swap exit then
    [char] , swap c!
    number drop
;

\ return struinf offset by n
: str-offset ( c-addr u n -- c-addr u )
    >r r@ - swap r> + swap
;


\ the default HEAP for allocation
500 buffer: STRING_ARRAY_HEAP
: str-init
    STRING_ARRAY_HEAP 500 allocate-init
    0 TO str-string-array
    0 str-string-array-size !
;

\ 200 buffer: str_array \ alternate way
\ : str-test
\     STRING_ARRAY_HEAP 500 allocate-init
\     \ 200 allocate if ." out of memory" drop exit then
\     \ TO str-string-array \ room for 100 strings

\     str_array [char] | s" one|two|three|four" str-split
\     nip
\    str-array.

\ ;
