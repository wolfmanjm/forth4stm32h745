\ drive a led matrix from a MAX7219

#require spi4.fs
#require gpio-simple.fs

0 constant OP_NOOP
1 constant OP_DIGIT0
2 constant OP_DIGIT1
3 constant OP_DIGIT2
4 constant OP_DIGIT3
5 constant OP_DIGIT4
6 constant OP_DIGIT5
7 constant OP_DIGIT6
8 constant OP_DIGIT7
9 constant OP_DECODEMODE
10 constant OP_INTENSITY
11 constant OP_SCANLIMIT
12 constant OP_SHUTDOWN
15 constant OP_DISPLAYTEST

PORTE 11 pin MATRIX_CS_PIN

8 buffer: matrix_buf
: matrix-buf! ( c # -- ) matrix_buf + c! ;
: matrix-buf@ ( # -- u ) matrix_buf + c@ ;

: matrix-set-cs ( flg -- )
    MATRIX_CS_PIN set
;

: matrix-send ( data cmd -- )
    false matrix-set-cs
    spi4-write2 drop
    true matrix-set-cs
;

: matrix-clear ( -- )
    8 0 do
        0 i matrix-buf!
    loop
;

: matrix-init
    spi4-init
    MATRIX_CS_PIN output
    true matrix-set-cs

    0 OP_SHUTDOWN matrix-send
    0 OP_DISPLAYTEST matrix-send
    7 OP_SCANLIMIT matrix-send
    0 OP_DECODEMODE matrix-send
    1 OP_SHUTDOWN matrix-send
    matrix-clear
;

: matrix-brightness ( val -- )
    OP_INTENSITY matrix-send
;

: matrix-show (  -- )
    8 0 do
        i matrix-buf@ i OP_DIGIT0 + matrix-send
    loop
;

: matrix-bitset ( x y -- )
    matrix_buf + cbis!
;

: matrix-bitclr ( x y -- )
    matrix_buf + cbic!
;

: matrix-test1
    matrix-init

    1 0 matrix-bitset
    matrix-show
;
