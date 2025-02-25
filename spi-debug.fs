#require bin-utils.fs

\ change this to the SPI you want to debug
$40013000 constant SPI \ SPI1
\ $40003800 constant SPI \ SPI2
\ $40003C00 constant SPI \ SPI3
\ $40013400 constant SPI \ SPI4
\ $40015000 constant SPI \ SPI5
\ $58001400 constant SPI \ SPI6

SPI $0 + constant SPI_CR1 (  )  \ control register 1
SPI $4 + constant SPI_CR2 (  )  \ control register 2
SPI $8 + constant SPI_CFG1 ( read-write )  \ configuration register 1
SPI $C + constant SPI_CFG2 ( read-write )  \ configuration register 2
SPI $10 + constant SPI_IER (  )  \ Interrupt Enable Register
SPI $14 + constant SPI_SR ( read-only )  \ Status Register
SPI $18 + constant SPI_IFCR ( write-only )  \ Interrupt/Status Flags Clear  Register
SPI $20 + constant SPI_TXDR ( write-only )  \ Transmit Data Register
SPI $30 + constant SPI_RXDR ( read-only )  \ Receive Data Register
SPI $40 + constant SPI_CRCPOLY ( read-write )  \ Polynomial Register
SPI $44 + constant SPI_TXCRC ( read-write )  \ Transmitter CRC Register
SPI $48 + constant SPI_RXCRC ( read-write )  \ Receiver CRC Register
SPI $4C + constant SPI_UDRDR ( read-write )  \ Underrun Data Register
SPI $50 + constant SPI_CGFR ( read-write )  \ configuration register

: WRITEONLY ( -- ) ." write-only" cr ;

: SPI_CR1. cr ." SPI_CR1.   $" SPI_CR1 @ dup hex.  bin1. ;
: SPI_CR2. cr ." SPI_CR2.   $" SPI_CR2 @ dup hex.  bin1. ;
: SPI_CFG1. cr ." SPI_CFG1.  RW   $" SPI_CFG1 @ dup hex.  bin1. ;
: SPI_CFG2. cr ." SPI_CFG2.  RW   $" SPI_CFG2 @ dup hex.  bin1. ;
: SPI_IER. cr ." SPI_IER.   $" SPI_IER @ dup hex.  bin1. ;
: SPI_SR. cr ." SPI_SR.  RO   $" SPI_SR @ dup hex.  bin1. ;
: SPI_IFCR. cr ." SPI_IFCR " WRITEONLY ;
: SPI_TXDR. cr ." SPI_TXDR " WRITEONLY ;
: SPI_RXDR. cr ." SPI_RXDR.  RO   $" SPI_RXDR @ dup hex.  bin1. ;
: SPI_CRCPOLY. cr ." SPI_CRCPOLY.  RW   $" SPI_CRCPOLY @ dup hex.  bin1. ;
: SPI_TXCRC. cr ." SPI_TXCRC.  RW   $" SPI_TXCRC @ dup hex.  bin1. ;
: SPI_RXCRC. cr ." SPI_RXCRC.  RW   $" SPI_RXCRC @ dup hex.  bin1. ;
: SPI_UDRDR. cr ." SPI_UDRDR.  RW   $" SPI_UDRDR @ dup hex.  bin1. ;
: SPI_CGFR. cr ." SPI_CGFR.  RW   $" SPI_CGFR @ dup hex.  bin1. ;


: SPI.
SPI case
	$40013000 of ." SPI1" cr endof
	$40003800 of ." SPI2" cr endof
	$40003C00 of ." SPI3" cr endof
	$40013400 of ." SPI4" cr endof
	$40015000 of ." SPI5" cr endof
	$58001400 of ." SPI6" cr endof
endcase

SPI_CR1.
SPI_CR2.
SPI_CFG1.
SPI_CFG2.
SPI_IER.
SPI_SR.
SPI_IFCR.
SPI_TXDR.
SPI_RXDR.
SPI_CRCPOLY.
SPI_TXCRC.
SPI_RXCRC.
SPI_UDRDR.
SPI_CGFR.
;
