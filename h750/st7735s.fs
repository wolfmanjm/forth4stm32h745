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

128  constant ST7735_defWIDTH
160 constant ST7735_defHEIGHT
2   constant ST7735_defXSTART
1   constant ST7735_defYSTART
ST7735_defWIDTH ST7735_defHEIGHT * constant ST7735_SCREEN_SIZE

ST7735_defWIDTH 2+  variable ST7735_WIDTH
ST7735_defHEIGHT 1+ variable ST7735_HEIGHT
ST7735_defXSTART variable ST7735_XSTART
ST7735_defYSTART variable ST7735_YSTART

0 variable st7735_xmin
0 variable st7735_xmax
0 variable st7735_ymin
0 variable st7735_ymax

\ Emulate c, which is not available in hardware on some chips.
0 variable c,collection
: ec, ( c -- )
    c,collection @ ?dup
    if $FF and swap 8 lshift or h,
        0 c,collection !
    else
        $100 or c,collection !
    then
;
: ecalign ( -- ) c,collection @ if 0 ec, then ;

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
    \ 1 ec,   ST7735_INVON ec,               \ display inversion on/off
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

: st7735-write-cmd ( cmd -- )
    pin-dc-low
    pin-cs-low
    spi2-write1 drop
    pin-cs-high
;

: st7735-write-datan ( buf n -- )
    pin-dc-high
    pin-cs-low
    spi2-write drop
    pin-cs-high
;

: st7735-write-data16n ( d16 n -- )
    pin-dc-high
    pin-cs-low
    swap                     \ n d16
    dup $FF and swap 8 rshift rot \ lb hb n
    0 do 2dup spi2-write1 drop spi2-write1 drop loop
    2drop
    pin-cs-high
;

: st7735-reset-window
    ST7735_WIDTH 1- st7735_xmin !
    0 st7735_xmax !
    ST7735_HEIGHT 1- st7735_ymin !
    0 st7735_ymax !
;

: st7735-init-commands
    st7735-reset-window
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
        90 of %11000000
            ST7735_defXSTART ST7735_WIDTH !
            ST7735_defHEIGHT ST7735_HEIGHT !
            ST7735_defWIDTH  ST7735_XSTART !
            ST7735_defYSTART ST7735_YSTART !
            endof
        180 of %10100000
            ST7735_defWIDTH ST7735_WIDTH !
            ST7735_defHEIGHT ST7735_HEIGHT !
            ST7735_defXSTART  ST7735_XSTART !
            ST7735_defYSTART ST7735_YSTART !
            endof
        270 of %01000000
            ST7735_defHEIGHT ST7735_WIDTH !
            ST7735_defWIDTH  ST7735_HEIGHT !
            ST7735_defYSTART ST7735_XSTART !
            ST7735_defXSTART ST7735_YSTART !
            endof
            \ 0 and default
            %01100000
            ST7735_defWIDTH ST7735_WIDTH !
            ST7735_defHEIGHT ST7735_HEIGHT !
            ST7735_defXSTART  ST7735_XSTART !
            ST7735_defYSTART ST7735_YSTART !
    endcase

    ST7735_MADCTL st7735-write-cmd
    1 st7735-write-datan
;

\ %rrrrrggg gggbbbbb
: st7735-rgb>565 ( r g b -- rgb )
    \ ((aR & 0xF8) << 8) | ((aG & 0xFC) << 3) | (aB >> 3)
    rot $F8 and 8 lshift rot $FC and 3 lshift or swap 3 rshift or
;

4 buffer: data4-buf
: >data4-buf ( d0 d1 d2 d3 -- )
    swap 2swap swap 4 0 do data4-buf i + c! loop
    data4-buf 4 st7735-write-datan
;

: st7735-clearscreen ( r g b -- )
    st7735-rgb>565
    ST7735_CASET st7735-write-cmd
    ST7735_XSTART @ ST7735_XSTART @ ST7735_XSTART @ ST7735_XSTART @ ST7735_WIDTH @ + 1- >data4-buf
    ST7735_RASET st7735-write-cmd
    ST7735_YSTART @ ST7735_YSTART @ ST7735_YSTART @ ST7735_YSTART @ ST7735_HEIGHT @ + 1- >data4-buf
    ST7735_RAMWR st7735-write-cmd ST7735_SCREEN_SIZE st7735-write-data16n
;


: st7735-test
    st7735-init

    begin
        0 0 0 st7735-clearscreen 1000 ms
        255 255 255 st7735-clearscreen 1000 ms
        255 0 0 st7735-clearscreen 1000 ms
        0 255 0 st7735-clearscreen 1000 ms
        0 0 255 st7735-clearscreen 1000 ms
    key? until
;
