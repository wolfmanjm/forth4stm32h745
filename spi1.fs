#require lib_registers.fs

RCC $F0 + constant RCC_APB2ENR
RCC $4C + constant RCC_D1CCIPR
RCC $50 + constant RCC_D2CCIP1R

\ SPI1 PA5 - SCK, PA6 - MISO, PB5 - MOSI at AF05

\ helpers

\ cpol cpha
$00 constant SPI_MODE0
$01 constant SPI_MODE1
$10 constant SPI_MODE2
$11 constant SPI_MODE3

\ clears then sets a range of bits in addr,
\ it clears the mask<<pos bits then sets the value<<pos bits
: spi-modify-reg ( value mask pos reg -- )
    >r tuck         \ -- value pos mask pos
    lshift r@ bic!  \ clear mask first
    lshift r> bis!  \ set the value bits
;

: spi-setup-clk-source
	\ set SPI1 clksrc to CLKP which is driven by HSI @ 64MHz
	\ MODIFY_REG(RCC_D1CCIPR, RCC_D1CCIPR_CKPERSEL, RCC_CLKPSOURCE_HSI) // 0
	0 3 28 RCC_D1CCIPR spi-modify-reg
	\ MODIFY_REG(RCC->D2CCIP1R, RCC_D2CCIP1R_SPI123SEL, RCC_SPI123CLKSOURCE_CLKP)
	4 7 12 RCC_D2CCIP1R spi-modify-reg
    \ Enable SPI1 clock (on APB2)
    12 bit RCC_APB2ENR bis!   		\ Set SPI1EN clock enable bit
    \ Enable GPIOB clock - Enabled in boot
    \ 2 RCC _rAHB1ENR bis!
;

: spi-init
	spi-setup-clk-source

    \ Configure PA5 (SCK), PA6 (MISO), PB5 (MOSI)
    MODE_Alternate 5 PORTA set-moder
    MODE_Alternate 6 PORTA set-moder
    MODE_Alternate 5 PORTB set-moder

    \ Select AF5 (SPI1) for these pins
    5 5 PORTA set-alternate
    5 6 PORTA set-alternate
    5 5 PORTB set-alternate

    \ Set GPIO pins to High-speed mode
    SPEED_HIGH 5 PORTA set-opspeed
    SPEED_HIGH 6 PORTA set-opspeed
    SPEED_HIGH 5 PORTB set-opspeed

    \ Set push-pull mode and no pull-up/pull-down
    5 bit 6 bit or PORTA _pOTYPER bic! 5 bit PORTB _pOTYPER bic!
    5 bit 6 bit or PORTA _pPUPDR bic!  5 bit PORTB _pPUPDR bic!

    \ Disable SPI before configuring and set everything to 0
    1 SPI1 _sCR1 bic!
    12 bit SPI1 _sCR1 bis!
	\ MODIFY_REG(hspi->Instance->CR1, SPI_CR1_MASRX, SPI_MASTER_RX_AUTOSUSP_DISABLE);
	8 bit SPI1 _sCR1 bic!
    \ keep crc length as not used
	\ WRITE_REG(CFG1, (BaudRatePrescaler_256:$70000000 | CRCCalculationDisable:0 | crc_length | SPI_FIFO_THRESHOLD_01DATA:0 | SPI_DATASIZE_8BIT:7));
    SPI1 _sCFG1 @ $001F0000 and \ crc length
    $70000000 or 7 or SPI1 _sCFG1 !
    \ WRITE_REG(hspi->Instance->CFG2, ( SPI_NSS_PULSE_DISABLE             	| SPI_TIMODE_DISABLE   |
	\                                  SPI_NSS_POLARITY_LOW               	| SPI_NSS_SOFT:$04000000    |
	\                                  SPI_POLARITY_LOW                   	| SPI_PHASE_1EDGE    |
	\                                  SPI_FIRSTBIT_MSB                   	| SPI_MODE_MASTER:$00400000     |
	\                                  SPI_MASTER_INTERDATA_IDLENESS_00CYCLE| SPI_DIRECTION_2LINES |
	\                                  SPI_MASTER_SS_IDLENESS_00CYCLE      	| SPI_IO_SWAP_DISABLE)
    $00400000  		\ Set Master mode
	$04000000 or  	\ SPI_NSS_SOFT
    SPI1 _sCFG2 !

	1 SPI1 _sI2SCFGR bic! \ disable i2smode

    \ Enable SPI Peripheral
    1 SPI1 _sCR1 bis!
;

\ find the closest baud rate that is slower or equal to the requested one
\ using 64MHz as input clk
: spi-baud ( baud -- )
	false spi-enable
    8 0 do
        64000000 1 i 1+ lshift dup . / dup . over
        u<= if
        	i .
            i %111 28 SPI1 _sCFG1 spi-modify-reg
			true spi-enable
            unloop drop
            exit
        then
    loop
    drop
    \ use slowest
    %111 %111 28 SPI1 _sCFG1 spi-modify-reg
	true spi-enable
;

: spi-mode ( mode -- )
	false spi-enable
    \ Set Clock Polarity (CPOL) and Clock Phase (CPHA)
    %11 and
    %11 24 SPI1 _sCFG2 spi-modify-reg
	true spi-enable
;

: spi-busy? ( -- flg )
    $08 SPI1 _sSR bit@   \ check Busy/EOT
;

: spi-waitbusy
    begin spi-busy? not until
;

: spi-enable ( flg -- )
    %1 SPI1 _sCR1 rot if bis! else bic! then
;

0 variable _spi_errflg
: spi-close-transfer ( -- errflg )
	$18 SPI1 _sIFCR bis!  	\ clear EOT and TXTFC

	\ check for errors, and clear them if set
	false spi-enable
	0 _spi_errflg !
	SPI1 _sSR @ 	\ get status register
	$0020 over bit@ if $0020 dup _spi_errflg bis! SPI1 _sIFCR bis! then  \ SPI_FLAG_UDR
	$0040 over bit@ if $0040 dup _spi_errflg bis! SPI1 _sIFCR bis! then  \ SPI_FLAG_OVR
	$0200 over bit@ if $0200 dup _spi_errflg bis! SPI1 _sIFCR bis! then  \ SPI_FLAG_MODF
	drop
	true spi-enable
	_spi_errflg @
;


\ NOTE all the following need to be preceded by enabling the relevant chip select
\ and a wait on the busy flag at the end before deasserting the chip select
\ then call spi-close-transfer and check for errors
: _spi! ( data -- )
    begin %10 SPI1 _sSR bit@ until \ Wait for TXE
    SPI1 _sTXDR c!                 \ Send data
;

: _spi@ ( -- data )
    begin %1 SPI1 _sSR bit@ until   \ Wait for RXNE
    SPI1 _sRXDR c@                  \ Read received data
;

: _spi!@ ( txdata -- rxdata )
    _spi! _spi@
;

: spi-set-transfer-size ( n -- )
	false spi-enable
	$FFFF 0 SPI1 _sCR2 spi-modify-reg
	true spi-enable
;

: spi-write1 ( data -- )
	1 spi-set-transfer-size \ set transfer size to 1
	$00000200 SPI1 _sCR1 bis!  			\ set CSTART
    _spi!@ drop
;

: spi-read1 ( -- data )
	1 spi-set-transfer-size \ set transfer size to 1
	$00000200 SPI1 _sCR1 bis!  			\ set CSTART
    0 _spi!@
;

\ stack based i/o
: >spi ( d1 d2 d3 ... dn n -- errflg )
	dup spi-set-transfer-size \ set transfer size to n
	$00000200 SPI1 _sCR1 bis!  \ set CSTART
    0 do _spi!@ drop loop
    spi-waitbusy
    spi-close-transfer
;

: spi> ( n -- d1 d2 d3 ... dn errflg )
	dup spi-set-transfer-size \ set transfer size to n
	$00000200 SPI1 _sCR1 bis!  \ set CSTART
    0 do 0 _spi!@ loop
    spi-waitbusy
    spi-close-transfer
;

\ TODO buffer based i/o

