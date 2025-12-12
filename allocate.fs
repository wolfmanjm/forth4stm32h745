\ allocate.fs
\ a heap memory implementation, this could be stored in a spare RAM or initially allocated a heap space with buffer:

0 variable HEAP_BASE
0 variable HEAP_SIZE
0 variable HEAP_NEXT

\ initialize the heap at addr with size
: allocate-init ( addr size -- )
    HEAP_SIZE !
    HEAP_BASE !
    HEAP_BASE @ HEAP_NEXT !
    HEAP_BASE @ HEAP_SIZE @ 0 fill
;

\ search alloc chain for a block that is at least the size required
: allocate-search ( u -- addr )
    0
;

0 variable atmp-used
: allocate-walk
    0 atmp-used !
    HEAP_BASE @
    begin
        dup hex. dup cell+ @ dup . cr atmp-used +!
        @ dup 0= if
            ." used: " atmp-used @ .
            ." free: " HEAP_SIZE @ atmp-used @ - . cr
            drop exit
        then
    again

;

\ first cell is pointer to next alloc block,
\ second cell is size of this alloc block,
\ third cell on is the alloc block
0 variable atmp-size
: allocate ( u -- a-addr ior )
    atmp-size ! atmp-size @
    HEAP_NEXT @ + 2 cells + aligned >r      \ next free address

    r@ HEAP_BASE @ HEAP_SIZE @ + >= if          \ if out of memory search for unallocated block of the right size
        atmp-size @ allocate-search dup 0= if drop rdrop 0 true exit then
        \ use this one
        dup cell+ atmp-size swap !
        false exit
    then

    r@ HEAP_NEXT @ !                        \ store the address of the next alloc
    atmp-size @                             \ size of this alloc block
    HEAP_NEXT @ cell+ !                     \ store the size of this alloc
    HEAP_NEXT @ 2 cells +                   \ pointer to this alloc area
    r> HEAP_NEXT !                          \ set HEAP_NEXT to the next alloc
    0 HEAP_NEXT @ !                         \ zero link pointer of next block
    0
;


\ merges adjacent empty block
: allocate-merge ( a-addr -- )
    >r r@
    \ if this block is free check next one
    cell+ @ 0<> if rdrop exit then
    \ if the next block is also free merge it
    r@ @                    \ start of next block
    0= if rdrop exit then
    r@ @ cell+ @ 0= if
        \ it is a freed block so consolidate
        r@ @ @ r> !
        exit
    then
    rdrop
;

: allocate-defrag ( -- )
    HEAP_BASE @
    begin
        dup @ 0= if drop exit then
        dup allocate-merge
        @ ?dup 0= if exit then
    again
;

\ frees up this alloc block by zeroing the size field
\ also defragments the heap space
: allocate-free ( a-addr -- ior )
    1 cells - 0 swap !
    false
;

