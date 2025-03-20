#require spi2.fs
#require gpio-simple.fs
#require cycles.fs

$00 constant ST7735_NOP
$01 constant ST7735_SWRESET    \ Software Reset
$04 constant ST7735_RDDID      \ Read Display ID
$09 constant ST7735_RDDST      \ Read Display Status
$0a constant ST7735_RDDPM      \ Read Display Power Mode
$0b constant ST7735_RDDMADCTL  \ Read Display MADCTL
$0c constant ST7735_RDDCOLMOD  \ Read Display Pixel Format
$0d constant ST7735_RDDIM      \ Read Display Image Mode
$0e constant ST7735_RDDSM      \ Read Display Signal Mode
$0f constant ST7735_RDDSDR     \ Read Display Self-Diagnostic Result
$10 constant ST7735_SLPIN      \ Sleep In
$11 constant ST7735_SLPOUT     \ Sleep Out
$12 constant ST7735_PTLON      \ Partial Display Mode On
$13 constant ST7735_NORON      \ Normal Display Mode On
$20 constant ST7735_INVOFF     \ Display Inversion Off
$21 constant ST7735_INVON      \ Display Inversion On
$26 constant ST7735_GAMSET     \ Gamma Set
$28 constant ST7735_DISPOFF    \ Display Off
$29 constant ST7735_DISPON     \ Display On
$2a constant ST7735_CASET      \ Column Address Set
$2b constant ST7735_RASET      \ Row Address Set
$2c constant ST7735_RAMWR      \ Memory Write
$2d constant ST7735_RGBSET     \ Color Setting 4k, 65k, 262k
$2e constant ST7735_RAMRD      \ Memory Read
$30 constant ST7735_PTLAR      \ Partial Area
$33 constant ST7735_SCRLAR     \ Scroll Area Set
$34 constant ST7735_TEOFF      \ Tearing Effect Line OFF
$35 constant ST7735_TEON       \ Tearing Effect Line ON
$36 constant ST7735_MADCTL     \ Memory Data Access Control
$37 constant ST7735_VSCSAD     \ Vertical Scroll Start Address of RAM
$38 constant ST7735_IDMOFF     \ Idle Mode Off
$39 constant ST7735_IDMON      \ Idle Mode On
$3a constant ST7735_COLMOD     \ Interface Pixel Format
$da constant ST7735_RDID1      \ Read ID1 Value
$db constant ST7735_RDID2      \ Read ID2 Value
$dc constant ST7735_RDID3      \ Read ID3 Value
$b1 constant ST7735_FRMCTR1    \ Frame Rate Control in normal mode, full colors
$b2 constant ST7735_FRMCTR2    \ Frame Rate Control in idle mode, 8 colors
$b3 constant ST7735_FRMCTR3    \ Frame Rate Control in partial mode, full colors
$b4 constant ST7735_INVCTR     \ Display Inversion Control
$c0 constant ST7735_PWCTR1     \ Power Control 1
$c1 constant ST7735_PWCTR2     \ Power Control 2
$c2 constant ST7735_PWCTR3     \ Power Control 3 in normal mode, full colors
$c3 constant ST7735_PWCTR4     \ Power Control 4 in idle mode 8colors
$c4 constant ST7735_PWCTR5     \ Power Control 5 in partial mode, full colors
$c5 constant ST7735_VMCTR1     \ VCOM Control 1
$c7 constant ST7735_VMOFCTR    \ VCOM Offset Control
$d1 constant ST7735_WRID2      \ Write ID2 Value
$d2 constant ST7735_WRID3      \ Write ID3 Value
$d9 constant ST7735_NVFCTR1    \ NVM Control Status
$de constant ST7735_NVFCTR2    \ NVM Read Command
$df constant ST7735_NVFCTR3    \ NVM Write Command
$e0 constant ST7735_GMCTRP1    \ Gamma '+'Polarity Correction Characteristics Setting
$e1 constant ST7735_GMCTRN1    \ Gamma '-'Polarity Correction Characteristics Setting
$fc constant ST7735_GCV        \ Gate Pump Clock Frequency Variable

128 constant ST7735_defWIDTH
160 constant ST7735_defHEIGHT
2   constant ST7735_defXSTART
1   constant ST7735_defYSTART

ST7735_defWIDTH ST7735_defXSTART + variable ST7735_WIDTH
ST7735_defHEIGHT ST7735_defYSTART + variable ST7735_HEIGHT
ST7735_defXSTART variable ST7735_XSTART
ST7735_defYSTART variable ST7735_YSTART
ST7735_WIDTH @ ST7735_HEIGHT @ * constant ST7735_SCREEN_SIZE

\ for h745 which does not have c, this needs to be changed
: ec, c, ;
: ecalign ;

#require font20.fs
#require font16.fs
#require font8.fs

Font16 variable current_font
: set-font ( font_address -- ) current_font ! ;
: font-width current_font @ c@ ;
: font-height current_font @ 1+ c@ ;
: font-stride font-width 1- 8 / 1+ ;
: font-data ( char -- addr )        \ returns the address of the start of the font data
    $20 - dup 0< if drop $20 then   \ starts at space $20
    font-stride *
    font-height *
    current_font @ 2+ +
;
: font-row ( fontaddr row -- 32bit left aligned pixels )
    font-stride * +         \ address of this row of font pixels
                            \ fetch 3 bytes as that is the maximum we will see in the current fonts (upto 24)
    dup c@                  \ -- addr b1
    over 1+ c@              \ -- addr b1 b2
    rot 2+ c@               \ -- b1 b2 b3
    8 lshift -rot           \ -- b3<<8 b1 b2
    16 lshift -rot          \ -- b2<<16 b3<<8 b1
    24 lshift -rot          \ -- b1<<24 b2<<16 b3<<8
    or or                   \ -- b1b2b300
;

\ columns: 1 = # of params, 2 = command, 3 .. = params
create ST7735_INIT_CMD
    1 ec, ST7735_SWRESET ec,                            \ software reset
    1 ec, ST7735_DISPOFF ec,                            \ output from frame mem disabled
    1 ec,  ST7735_SLPOUT ec,                            \ sleep out, turn off sleep mode
    4 ec, ST7735_FRMCTR1 ec, $01 ec, $2C ec, $2D ec,    \ frame frequency normal mode (highest frame rate in normal mode)
    4 ec, ST7735_FRMCTR2 ec, $01 ec, $2C ec, $2D ec,    \ frame frequency idle mode
    4 ec, ST7735_FRMCTR3 ec, $01 ec, $2C ec, $2D ec,    \ frame freq partial mode: 1-3 dot inv, 4-6 col inv
    2 ec,  ST7735_INVCTR ec, $07 ec,                    \ display inversion control: 3-bit 0=dot, 1=col
    4 ec,  ST7735_PWCTR1 ec, $A2 ec, $02 ec, $84 ec,    \ power control
    2 ec,  ST7735_PWCTR2 ec, $c5 ec,
    3 ec,  ST7735_PWCTR3 ec, $A0 ec, $00 ec,
    3 ec,  ST7735_PWCTR4 ec, $8A ec, $2a ec,
    3 ec,  ST7735_PWCTR5 ec, $8A ec, $ee ec,  \ partial
    \ 2 ec,  ST7735_GCV ec, %11011000 ec,     \ auto gate pump freq, max power save \ display brightness and gamma
    \ 2 ec, ST7735_NVFCTR1 ec, %01000000 ec,  \ automatic adjust gate pumping clock for saving power consumption
    2 ec,  ST7735_VMCTR1 ec, $0E ec,         \ VCOM voltage setting
    \ 2 ec, ST7735_VMOFCTR ec, %10000 ec,    \ ligthness of black color 0-$1f
    \ 2 ec,  ST7735_GAMSET ec, $08 ec,       \ gamma 1, 2, 4, 8
    2 ec,  ST7735_MADCTL ec, $C0 ec,         \ row oder, col order, row colum xchange, vert refr order, rgb/bgr, hor refr order, 0, 0
    2 ec,  ST7735_COLMOD ec, $05 ec,                  \ 3=12bit, 5=16-bit, 6=18-bit  pixel color mode
   17 ec, ST7735_GMCTRP1 ec, $02 ec, $1c ec, $07 ec, $12 ec, $37 ec, $32 ec, $29 ec, $2c ec, $29 ec, $25 ec, $2b ec, $39 ec, $00 ec, $01 ec, $03 ec, $10 ec,
   17 ec, ST7735_GMCTRN1 ec, $03 ec, $1d ec, $07 ec, $06 ec, $2E ec, $2C ec, $29 ec, $2c ec, $2e ec, $2e ec, $37 ec, $3f ec, $00 ec, $00 ec, $02 ec, $10 ec,
    5 ec,   ST7735_CASET ec, 0 ec, 2 ec, 0 ec, ST7735_WIDTH 1- ec,
    5 ec,   ST7735_RASET ec, 0 ec, 1 ec, 0 ec, ST7735_HEIGHT 1- ec,
    \ 1 ec,   ST7735_INVON ec,             \ display inversion on/off
    1 ec,  ST7735_IDMOFF ec,               \ idle mode off
    1 ec,   ST7735_NORON ec,               \ normal display mode on
    1 ec,  ST7735_DISPON ec,               \ recover from display off, output from frame mem enabled
    0 ec,  0 ec, ecalign                   \ terminate list

\ PB1, PD8, PB12 - DC, RST, CS
PORTD 8  pin ST7735_RST
PORTD 9  pin ST7735_DC
PORTB 12 pin ST7735_CS

: pin-res-high 1 ST7735_RST set ;
: pin-res-low  0 ST7735_RST set ;
: pin-dc-high  1 ST7735_DC set ;
: pin-dc-low   0 ST7735_DC set ;
: pin-cs-high  1 ST7735_CS set ;
: pin-cs-low   0 ST7735_CS set ;

\ swap 16 bit nibbles
: h<> ( h -- h ) dup $FF and 8 lshift swap 8 rshift or ;

\ swap 32 bit nibbles
: <> ( d -- d ) dup $FFFF and h<> 16 lshift swap 16 rshift h<> or ;

: st7735-write-cmd ( cmd -- )
    pin-dc-low
    pin-cs-low
    spi2-write1 if ." error in write-cmd" then
    pin-cs-high
;

: st7735-write-datan ( buf n -- )
    pin-dc-high
    pin-cs-low
    spi2-write if ." error in write-datan" then
    pin-cs-high
;

: st7735-write-data16n ( d16 n -- )
    pin-dc-high
    pin-cs-low
    spi2-write16 if ." error in write-data16n" then
    pin-cs-high
;

: st7735-init-commands
    ST7735_INIT_CMD
    begin
        dup c@ over 1+ c@                    \ -- addr n# cmd
        over 0= if 2drop drop exit then
        st7735-write-cmd                     \ -- addr n#
        swap 2+ swap                         \ -- addr+2 n#
        1-
        ?dup if                              \ n > 0
            2dup                             \ -- addr+2 n# addr+2 n#
            st7735-write-datan
            +                                \ -- addr+n#
        then
    again
;

: st7735-init
    init-cycles
    PORTD enable-port
    ST7735_RST output
    ST7735_DC output
    ST7735_CS output

    spi2-init
    20000000 spi2-baud
    SPI_MODE0 spi2-mode

    \ pin-blk-high
    pin-res-high
    pin-cs-low
    pin-dc-low
    10 us
    pin-res-low
    10 us
    pin-res-high
    10 us
    pin-cs-high
    10 us

    st7735-init-commands
;

\ 0, 90, 180, 270
: st7735-rotation ( rotation -- )
    case
        90 of $60
                ST7735_defWIDTH ST7735_defXSTART + ST7735_HEIGHT !
                ST7735_defHEIGHT ST7735_defYSTART + ST7735_WIDTH !
            endof
        180 of $C0
                ST7735_defWIDTH ST7735_defXSTART + ST7735_WIDTH !
                ST7735_defHEIGHT ST7735_defYSTART + ST7735_HEIGHT !
             endof
        270 of $A0
                ST7735_defWIDTH ST7735_defXSTART + ST7735_HEIGHT !
                ST7735_defHEIGHT ST7735_defYSTART + ST7735_WIDTH !
            endof

        \ 0 and default
        $00
        ST7735_defWIDTH ST7735_defXSTART + ST7735_WIDTH !
        ST7735_defHEIGHT ST7735_defYSTART + ST7735_HEIGHT !
    endcase

    ST7735_MADCTL st7735-write-cmd
    1 st7735-write-datan
;

\ clamp x between low and high
: clamp ( x low high -- nx )
    dup 3 pick < if -rot 2drop exit then
    drop
    dup 2 pick > if nip exit then
    drop
;

: clamp-to-window-size ( xs xe ys ye -- xs xe ys ye )
    0 ST7735_HEIGHT @ clamp 3 -roll
    0 ST7735_HEIGHT @ clamp 3 -roll
    0 ST7735_WIDTH @ clamp 3 -roll
    0 ST7735_WIDTH @ clamp 3 -roll
;

\ %rrrrrggg gggbbbbb
: st7735-rgb>565 ( r g b -- rgb )
    \ ((aR & 0xF8) << 8) | ((aG & 0xFC) << 3) | (aB >> 3)
    rot $F8 and 8 lshift rot $FC and 3 lshift or swap 3 rshift or
;

\ bkcolor|fgcolor
0 variable current_color
: set-color ( r g b -- ) st7735-rgb>565 $0000FFFF and current_color h! ;
: set-bgcolor ( r g b -- ) st7735-rgb>565 16 lshift current_color @ $0000FFFF and or current_color ! ;
: fg-color current_color @ $FFFF and ;
: bg-color current_color @ 16 rshift ;

4 buffer: data4-buf
: >data4-buf ( d # -- ) data4-buf + c! ;

: st7735-set-window-location ( xs xe ys ye -- )
    ST7735_CASET st7735-write-cmd
    2swap swap                                      \ -- ys ye xe xs
    0 0 >data4-buf ST7735_XSTART @ + 1 >data4-buf
    0 2 >data4-buf ST7735_XSTART @ + 1- 3 >data4-buf
    data4-buf 4 st7735-write-datan
                                                    \ -- ys ye
    ST7735_RASET st7735-write-cmd
    swap
    0 0 >data4-buf ST7735_YSTART @ + 1 >data4-buf
    0 2 >data4-buf ST7735_YSTART @ + 1- 3 >data4-buf
    data4-buf 4 st7735-write-datan
;

\ takes ~20 ms
: st7735-clearscreen ( r g b -- )
    st7735-rgb>565
    0 ST7735_WIDTH @ 0 ST7735_HEIGHT @ st7735-set-window-location
    ST7735_RAMWR st7735-write-cmd ST7735_SCREEN_SIZE st7735-write-data16n
;

\ convert from a rectangle format to window format
: st7735-rectangle ( x0 y0 width height -- xs xe ys ye )
    3 roll dup 3 roll +   \ -- y0 height x0 xe
    2swap over +            \ -- x0 xe y0 ye
;

\ fill rect with fg-color
: st7735-fillrect ( xs xe ys ye -- )
    clamp-to-window-size    \ xs xe ys ye
    2over swap - 1+         \ xs xe ys ye xsize
    4 -roll                 \ xsize xs xe ys ye
    2dup swap - 1+          \ xsize xs xe ys ye ysize
    5 roll * 4 -roll            \ ysize*xsize xs xe ys ye
    st7735-set-window-location  \ ysize*xsize
    ST7735_RAMWR st7735-write-cmd
    fg-color swap st7735-write-data16n
;

\ size of the buffer for the selected font
: char-cell-buf-size font-width font-height * 2* ;

\ NOTE this is currently the maximum size for Font24
\ max-font-width * max-font-height * 2
17 24 * 2* constant MAX_CHAR_CELL_BUF_SIZE
MAX_CHAR_CELL_BUF_SIZE buffer: char_cell_buf
\ convert the font into a cell of rgb of the fg_color
\ convert the row of pixels (x) into rgb starting at caddr
\ the bits are left aligned within the word
: charrow>rgb ( data32 row -- )
    swap
    font-width 0 do                                \ process width bits within that word
        dup i lshift $80000000 and
        if fg-color else bg-color then h<>         \ -- row data rgb
        2 pick font-width * 2* char_cell_buf + i 2* + h!
    loop
    2drop
;

: st7735-char ( c x y -- )
    over font-width + swap            \ -- c xs xe y
    dup font-height +                  \ -- c xs xe ys ye
    \ clamp-to-window-size
    st7735-set-window-location
    \ clear character cell
    char_cell_buf char-cell-buf-size 0 fill
    font-data                                   \ address of start of pixel data that is left aligned in a 32bit word
    font-height 0 do                            \ height rows of pixels
        dup i font-row                          \ row pixel data we fetch 32 bits but only need some of them so they are left aligned
        i charrow>rgb                           \ convert the row into rgb
    loop
    drop

    ST7735_RAMWR st7735-write-cmd
    char_cell_buf char-cell-buf-size st7735-write-datan
;

: st7735-str ( saddr n x y -- )
    2swap                               \ -- x y saddr n
    0 do                                \ -- x y saddr
        dup i + c@                      \ -- x y saddr c
        2over st7735-char               \ -- x y saddr
        rot font-width + -rot           \ increment the col
    loop
    2drop drop
;

: n>str s>d TUCK DABS <#  #S ROT SIGN  #> ;
: st7735-printn ( x y n -- ) n>str 2swap st7735-str ;

: rowcol>xy ( row col -- x y ) font-width * swap font-height 2* * swap ;

: st7735-test1
    st7735-init

    begin
        cycles
        0 0 0 st7735-clearscreen
        cycles
        swap - ." took " 400 / . ." us" cr
        1000 ms
        255 255 255 st7735-clearscreen 1000 ms
        255 0 0 st7735-clearscreen 1000 ms
        0 255 0 st7735-clearscreen 1000 ms
        0 0 255 st7735-clearscreen 1000 ms
    key? until
;

: st7735-test2
    st7735-init
    0 0 0 st7735-clearscreen
    128 0 do
        0 0 255 set-color
        0 i + 8 i +  0 i + 8 i + st7735-fillrect
        50 ms
        \ clear it but use a different way of specifying the rectangle
        0 0 0 set-color
        0 i + 0 i + 8 8 st7735-rectangle st7735-fillrect
    8 +loop
;

: st7735-test3
    st7735-init
    0 0 0 st7735-clearscreen
    0 0 0 set-bgcolor
    255 0 0 set-color
    \ Font16 set-font
    cr ." font width: " font-width . ." font height: " font-height . ." font stride: " font-stride . cr

    s" RED" 0 0 st7735-str
    0 255 0 set-color
    s" GREEN" 0 font-height st7735-str
    0 0 255 set-color
    s" BLUE" 0 font-height 2* st7735-str
    255 255 255 set-color
    0 font-height 3 * 123456789 st7735-printn
    255 0 0 set-color
    255 255 0 set-bgcolor
    s" YEL=RED" 0 font-height 4 * st7735-str
;

: chars-per-line ST7735_WIDTH @ font-width / ;
: lines-per-screen ST7735_HEIGHT @ font-height / ;
0 variable y
0 variable x
: st7735-test4
    st7735-init
    0 y ! 0 x !
    255 255 255 set-color
    0 0 0 set-bgcolor

    \ space - ~
    0 0 0 st7735-clearscreen
    95 0 do
        32 i + x @ y @ st7735-char
        font-width x +!
        i 1+ chars-per-line mod 0= if font-height y +! 0 x ! then
        y @ ST7735_HEIGHT @ >= if 0 y ! key 0 0 0 st7735-clearscreen then
    loop
;

\ : hdump
\     font-height 0 do
\         cr
\         font-width 0 do
\             char_cell_buf i 2* + j font-width 2* * + h@ hex.
\         loop
\     loop
\ ;
