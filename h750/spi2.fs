\ SPI2 driver
\ SPI2 PB13 - SCK, PB14 - MISO, PB15 - MOSI at AF05

#require lib_registers.fs

RCC $E0 + constant RCC_APB4ENR
RCC $E8 + constant RCC_APB1LENR
RCC $F0 + constant RCC_APB2ENR
RCC $4C + constant RCC_D1CCIPR
RCC $50 + constant RCC_D2CCIP1R

\ helpers

\ cpol cpha
$00 constant SPI_MODE0
$01 constant SPI_MODE1
$10 constant SPI_MODE2
$11 constant SPI_MODE3

\ clears then sets a range of bits in addr,
\ it clears the mask<<pos bits then sets the value<<pos bits
: spi2-modify-reg ( value mask pos reg -- )
    >r tuck         \ -- value pos mask pos
    lshift r@ bic!  \ clear mask first
    lshift r> bis!  \ set the value bits
;

: spi2-setup-clk-source
    \ set SPI2 clksrc to CLKP which is driven by HSI @ 64MHz
    \ MODIFY_REG(RCC_D1CCIPR, RCC_D1CCIPR_CKPERSEL, RCC_CLKPSOURCE_HSI) // 0
    0 3 28 RCC_D1CCIPR spi2-modify-reg
    \ RCC_SPI123CLKSOURCE_CLKP = $00004000
	\ MODIFY_REG(RCC->D2CCIP1R, RCC_D2CCIP1R_SPI123SEL, RCC_SPI123CLKSOURCE_CLKP)
	4 7 12 RCC_D2CCIP1R spi2-modify-reg

    \ Enable SPI2 clock (on APB2)
    14 bit RCC_APB1LENR bis!   		\ Set SPI2EN clock enable bit
    \ Enable GPIOB clock
    PORTB enable-port
;

: spi2-init
	spi2-setup-clk-source

    \ Configure PB13 - SCK, PB14 - MISO, PB15 - MOSI
    MODE_Alternate 13 PORTB set-moder
    MODE_Alternate 14 PORTB set-moder
    MODE_Alternate 15 PORTB set-moder

    \ Select AF5 (SPI2) for these pins
    5 13 PORTB set-alternate
    5 14 PORTB set-alternate
    5 15 PORTB set-alternate

    \ Set GPIO pins to High-speed mode
    SPEED_HIGH 13 PORTB set-opspeed
    SPEED_HIGH 14 PORTB set-opspeed
    SPEED_HIGH 15 PORTB set-opspeed

    \ Set push-pull mode and no pull-up/pull-down
    13 bit 14 bit or 15 bit or PORTB _pOTYPER bic!
    13 bit 14 bit or 15 bit or PORTB _pPUPDR bic!

    \ Disable SPI before configuring
    1 SPI2 _sCR1 bic!

    \ SET_BIT(hspi->Instance->CR1, SPI_CR1_SSI);
    12 bit SPI2 _sCR1 bis!
	\ MODIFY_REG(hspi->Instance->CR1, SPI_CR1_MASRX, SPI_MASTER_RX_AUTOSUSP_DISABLE);
	8 bit SPI2 _sCR1 bic!
    \ keep crc length as not used
	\ WRITE_REG(CFG1, (BaudRatePrescaler_256:$70000000 | CRCCalculationDisable:0 | crc_length | SPI_FIFO_THRESHOLD_01DATA:0 | SPI_DATASIZE_8BIT:7));
    SPI2 _sCFG1 @ $001F0000 and \ crc length
    $70000000 or 7 or SPI2 _sCFG1 !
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
    SPI2 _sCFG2 !

	1 SPI2 _sI2SCFGR bic! \ disable i2smode

    \ Enable SPI Peripheral
    1 SPI2 _sCR1 bis!
;

: spi2-enable ( flg -- )
    %1 SPI2 _sCR1 rot if bis! else bic! then
;

\ find the closest baud rate that is slower or equal to the requested one
\ using 64MHz as input clk
: spi2-baud ( baud -- )
	false spi2-enable
    8 0 do
        64000000 1 i 1+ lshift / over
        u<= if
            i %111 28 SPI2 _sCFG1 spi2-modify-reg
			true spi2-enable
            unloop drop
            exit
        then
    loop
    drop
    \ use slowest
    %111 %111 28 SPI2 _sCFG1 spi2-modify-reg
	true spi2-enable
;

: spi2-mode ( mode -- )
	false spi2-enable
    \ Set Clock Polarity (CPOL) and Clock Phase (CPHA)
    %11 and
    %11 24 SPI2 _sCFG2 spi2-modify-reg
	true spi2-enable
;

: spi2-eot? ( -- flg )
    $08 SPI2 _sSR bit@   \ check EOT
;

: spi2-waiteot
    begin spi2-eot? until
;

0 variable _spi2_errflg
: spi2-close-transfer ( -- errflg )
	$18 SPI2 _sIFCR bis!  	\ clear EOT and TXTFC

	\ check for errors, and clear them if set
	SPI2 _sSR @ 	\ get status register

	false spi2-enable
	\ not sure these are needed as we don't use interrupts or DMA
	\ 0 SPI2 _sIER !
	\ $00008000 $00004000 or SPI2 _sCFG1 bic!

	0 _spi2_errflg !
	dup $0020 and if $0020 dup _spi2_errflg bis! SPI2 _sIFCR bis! then  \ SPI_FLAG_UDR for write only
	dup $0040 and if $0040 dup _spi2_errflg bis! SPI2 _sIFCR bis! then  \ SPI_FLAG_OVR for read only
	dup $0200 and if $0200 dup _spi2_errflg bis! SPI2 _sIFCR bis! then  \ SPI_FLAG_MODF
	drop
	true spi2-enable
	_spi2_errflg @
;


\ NOTE all the following need to be preceded by enabling the relevant chip select
\ and a wait on the busy flag at the end before deasserting the chip select
\ then call spi-close-transfer and check for errors
: _spi2! ( data -- )
    begin %10 SPI2 _sSR bit@ until \ Wait for TXE
    SPI2 _sTXDR c!                 \ Send data
;

: _spi2@ ( -- data )
    begin %1 SPI2 _sSR bit@ until   \ Wait for RXNE
    SPI2 _sRXDR c@                  \ Read received data
;

: spi2-set-transfer-size ( n -- )
	$FFFF 0 SPI2 _sCR2 spi2-modify-reg
;

: spi2-2lines-tx
	$00060000 SPI2 _sCFG2 bic! $00020000 SPI2 _sCFG2 bis! 	\ SPI_2LINES_TX
;

: spi2-2lines-rx
	$00060000 SPI2 _sCFG2 bic! $00040000 SPI2 _sCFG2 bis! 	\ SPI_2LINES_RX
;

: spi2-2lines
	$00060000 SPI2 _sCFG2 bic! 	\ SPI_2LINES
;

: spi2-cstart
	$00000200 SPI2 _sCR1 bis! 	\ set CSTART
;

: spi2-write1 ( data -- errflg )
	false spi2-enable
	spi2-2lines-tx
	1 spi2-set-transfer-size 	\ set transfer size to 1
	true spi2-enable
	spi2-cstart
    _spi2!
    spi2-waiteot
    spi2-close-transfer
;

: spi2-read1 ( -- data errflg )
	false spi2-enable
	spi2-2lines-rx
	1 spi2-set-transfer-size 	\ set transfer size to 1
	true spi2-enable
	spi2-cstart
    _spi2@
    spi2-waiteot
    spi2-close-transfer
;


\ buffer based i/o
: spi2-write ( addr n -- errflg )
    false spi2-enable
    spi2-2lines-tx
    dup spi2-set-transfer-size    \ set transfer size to n
    true spi2-enable
    spi2-cstart

    0 do
    	dup i + c@
    	_spi2!
    loop
    drop

    spi2-waiteot
    spi2-close-transfer
;

: spi2-read ( addr n -- errflg )
    0 do
    	spi2-read1 if drop true unloop exit then
    	over
    	i + c!
    loop
    drop
;

\ spcial to write n x 16bit data
: spi2-write16 ( u16 n -- errflg )
    >r
    false spi2-enable
    spi2-2lines-tx
    r@ 2* spi2-set-transfer-size    \ set transfer size to n*2
    true spi2-enable
    spi2-cstart
    dup $FF and swap 8 rshift    \ lb hb
    r> 0 do
        2dup
        _spi2! _spi2!
    loop
    2drop

    spi2-waiteot
    spi2-close-transfer
;

\ #require gpio-simple.fs
\ PORTE 4 pin SPI2_SD_CS
\ : test-spi2
\ 	spi2-init
\ 	SPI2_SD_CS output
\ 	1 SPI2_SD_CS set

\ 	0 SPI2_SD_CS set
\ 	4 0 do i spi2-write1 drop loop
\ 	1 SPI2_SD_CS set

\ 	0 SPI2_SD_CS set
\ 	4 0 do spi2-read1 drop . loop
\ 	1 SPI2_SD_CS set
\ ;
