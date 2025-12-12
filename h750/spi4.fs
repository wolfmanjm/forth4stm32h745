\ SPI4 driver
\ SPI4 PE12 - SCK, PE13 - MISO, PE14 - MOSI at AF05
\ for h750 weact board

#require lib_registers.fs

RCC $50 + constant RCC_D2CCIP1R
RCC $E0 + constant RCC_AHB4ENR
RCC $F0 + constant RCC_APB2ENR


\ helpers

\ cpol cpha
$00 constant SPI_MODE0
$01 constant SPI_MODE1
$10 constant SPI_MODE2
$11 constant SPI_MODE3

\ clears then sets a range of bits in addr,
\ it clears the mask<<pos bits then sets the value<<pos bits
: spi4-modify-reg ( value mask pos reg -- )
    >r tuck         \ -- value pos mask pos
    lshift r@ bic!  \ clear mask first
    lshift r> bis!  \ set the value bits
;

: spi4-setup-clk-source
	\ set SPI4 clksrc to HSI @ 64MHz
	\ RCC_SPI45CLKSOURCE_HSI   (0x00010000 | 0x00020000)
	\ MODIFY_REG(RCC->D2CCIP1R, RCC_D2CCIP1R_SPI45SEL, RCC_SPI45CLKSOURCE_HSI)
	3 7 16 RCC_D2CCIP1R spi4-modify-reg

    \ Enable SPI4 clock (on APB2)
    13 bit RCC_APB2ENR bis!   		\ Set SPI4EN clock enable bit
    \ Enable GPIOE clock
    4 bit RCC_AHB4ENR bis!
;

: spi4-init
	spi4-setup-clk-source

    \ Configure PE12 - SCK, PE13 - MISO, PE14 - MOSI at AF05
    MODE_Alternate 12 PORTE set-moder
    MODE_Alternate 13 PORTE set-moder
    MODE_Alternate 14 PORTE set-moder

    \ Select AF5 (SPI4) for these pins
    5 12 PORTE set-alternate
    5 13 PORTE set-alternate
    5 14 PORTE set-alternate

    \ Set GPIO pins to High-speed mode
    SPEED_HIGH 12 PORTE set-opspeed
    SPEED_HIGH 13 PORTE set-opspeed
    SPEED_HIGH 14 PORTE set-opspeed

    \ Set push-pull mode and no pull-up/pull-down
    12 bit 13 bit or 14 bit or PORTE _pOTYPER bic!
    12 bit 13 bit or 14 bit or PORTE _pPUPDR bic!

    \ Disable SPI before configuring
    1 SPI4 _sCR1 bic!

    \ SET_BIT(hspi->Instance->CR1, SPI_CR1_SSI);
    12 bit SPI4 _sCR1 bis!
	\ MODIFY_REG(hspi->Instance->CR1, SPI_CR1_MASRX, SPI_MASTER_RX_AUTOSUSP_DISABLE);
	8 bit SPI4 _sCR1 bic!
    \ keep crc length as not used
	\ WRITE_REG(CFG1, (BaudRatePrescaler_256:$70000000 | CRCCalculationDisable:0 | crc_length | SPI_FIFO_THRESHOLD_01DATA:0 | SPI_DATASIZE_8BIT:7));
    SPI4 _sCFG1 @ $001F0000 and \ crc length
    $70000000 or 7 or SPI4 _sCFG1 !
    \ WRITE_REG(hspi->Instance->CFG2, ( SPI_NSS_PULSE_DISABLE             	| SPI_TIMODE_DISABLE   |
	\                                  SPI_NSS_POLARITY_LOW               	| SPI_NSS_SOFT:$04000000    |
	\                                  SPI_POLARITY_LOW                   	| SPI_PHASE_1EDGE    |
	\                                  SPI_FIRSTBIT_MSB                   	| SPI_MODE_MASTER:$00400000     |
	\                                  SPI_MASTER_INTERDATA_IDLENESS_00CYCLE| SPI_DIRECTION_2LINES |
	\                                  SPI_MASTER_SS_IDLENESS_00CYCLE      	| SPI_IO_SWAP_DISABLE)
    $00400000  		\ Set Master mode
	$04000000 or  	\ SPI_NSS_SOFT
	\ $40000000 or  	\ SPI_NSS_PULSE_ENABLE
	$80000000 or    \ MasterKeepIOState=enable
    SPI4 _sCFG2 !

	1 SPI4 _sI2SCFGR bic! \ disable i2smode

    \ Enable SPI Peripheral
    1 SPI4 _sCR1 bis!
;

: spi4-enable ( flg -- )
    %1 SPI4 _sCR1 rot if bis! else bic! then
;

\ find the closest baud rate that is slower or equal to the requested one
\ using 64MHz as input clk
: spi4-baud ( baud -- )
	false spi4-enable
    8 0 do
        64000000 1 i 1+ lshift / over
        u<= if
            i %111 28 SPI4 _sCFG1 spi4-modify-reg
			true spi4-enable
            unloop drop
            exit
        then
    loop
    drop
    \ use slowest
    %111 %111 28 SPI4 _sCFG1 spi4-modify-reg
	true spi4-enable
;

: spi4-mode ( mode -- )
	false spi4-enable
    \ Set Clock Polarity (CPOL) and Clock Phase (CPHA)
    %11 and
    %11 24 SPI4 _sCFG2 spi4-modify-reg
	true spi4-enable
;

: spi4-eot? ( -- flg )
    $08 SPI4 _sSR bit@   \ check EOT
;

: spi4-waiteot
    begin spi4-eot? until
;

0 variable _spi4_errflg
: spi4-close-transfer ( -- errflg )
	$18 SPI4 _sIFCR bis!  	\ clear EOT and TXTFC

	\ check for errors, and clear them if set
	SPI4 _sSR @ 	\ get status register

	false spi4-enable
	\ not sure these are needed as we don't use interrupts or DMA
	\ 0 SPI4 _sIER !
	\ $00008000 $00004000 or SPI4 _sCFG1 bic!

	0 _spi4_errflg !
	dup $0020 and if $0020 dup _spi4_errflg bis! SPI4 _sIFCR bis! then  \ SPI_FLAG_UDR for write only
	dup $0040 and if $0040 dup _spi4_errflg bis! SPI4 _sIFCR bis! then  \ SPI_FLAG_OVR for read only
	dup $0200 and if $0200 dup _spi4_errflg bis! SPI4 _sIFCR bis! then  \ SPI_FLAG_MODF
	drop
	true spi4-enable
	_spi4_errflg @
;


\ NOTE all the following need to be preceded by enabling the relevant chip select
\ and a wait on the busy flag at the end before deasserting the chip select
\ then call spi-close-transfer and check for errors
: _spi4! ( data -- )
    begin %10 SPI4 _sSR bit@ until \ Wait for TXE
    SPI4 _sTXDR c!                 \ Send data
;

: _spi4@ ( -- data )
    begin %1 SPI4 _sSR bit@ until   \ Wait for RXNE
    SPI4 _sRXDR c@                  \ Read received data
;

: spi4-set-transfer-size ( n -- )
	$FFFF 0 SPI4 _sCR2 spi4-modify-reg
;

: spi4-2lines-tx
	$00060000 SPI4 _sCFG2 bic! $00020000 SPI4 _sCFG2 bis! 	\ SPI_2LINES_TX
;

: spi4-2lines-rx
	$00060000 SPI4 _sCFG2 bic! $00040000 SPI4 _sCFG2 bis! 	\ SPI_2LINES_RX
;

: spi4-2lines
	$00060000 SPI4 _sCFG2 bic! 	\ SPI_2LINES
;

: spi4-cstart
	$00000200 SPI4 _sCR1 bis! 	\ set CSTART
;

: spi4-write1 ( data -- errflg )
	false spi4-enable
	spi4-2lines-tx
	1 spi4-set-transfer-size 	\ set transfer size to 1
	true spi4-enable
	spi4-cstart
    _spi4!
    spi4-waiteot
    spi4-close-transfer
;

: spi4-read1 ( -- data errflg )
	false spi4-enable
	spi4-2lines-rx
	1 spi4-set-transfer-size 	\ set transfer size to 1
	true spi4-enable
	spi4-cstart
    _spi4@
    spi4-waiteot
    spi4-close-transfer
;


\ buffer based i/o
: spi4-write ( addr n -- errflg )
    false spi4-enable
    spi4-2lines-tx
    dup spi4-set-transfer-size    \ set transfer size to n
    true spi4-enable
    spi4-cstart

    0 do
        dup i + c@
        _spi4!
    loop
    drop

    spi4-waiteot
    spi4-close-transfer
;

\ NOTE this can be optimized to do multi byte transfers
: spi4-read ( addr n -- errflg )
    0 do
    	spi4-read1 if drop true unloop exit then
    	over
    	i + c!
    loop
    drop
;

\ special to write 2 bytes of data
: spi4-write2 ( n2 n1 -- errflg )
    false spi4-enable
    spi4-2lines-tx
    2 spi4-set-transfer-size    \ set transfer size to 2
    true spi4-enable
    spi4-cstart
    _spi4! _spi4!
    spi4-waiteot
    spi4-close-transfer
;

\ #require gpio-simple.fs
\ PORTE 11 pin SPI4_CS
\ : test-spi4
\ 	spi4-init
\ 	SPI4_CS output
\ 	1 SPI4_CS set

\ 	0 SPI4_CS set
\ 	4 0 do i spi4-write1 drop loop
\ 	1 SPI4_CS set

\ 	0 SPI4_CS set
\ 	4 0 do spi4-read1 drop . loop
\ 	1 SPI4_CS set
\ ;
