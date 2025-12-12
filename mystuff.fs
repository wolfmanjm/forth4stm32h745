\ compiletoflash

#include ../f401cc/words4.fs
\ #include ../f401cc/dictionary-tools.txt
#include ../f401cc/utils.fs
#include ../f401cc/fixpt-math-lib.fs
#include cycles.fs
\ #include memstat.fs
#include dump.txt
#include list.fs
#include hclk.fs

\ Switch to the swd console
: swd-console ( -- )
	['] swd-key? hook-key? !
	['] swd-key hook-key !
	['] swd-emit? hook-emit? !
	['] swd-emit hook-emit ! ;

\ Switch (back) to the serial console
: serial-console ( -- )
	['] serial-key? hook-key? !
	['] serial-key hook-key !
	['] serial-emit? hook-emit? !
	['] serial-emit hook-emit ! ;

: init
	init-cycles
    swd-console
;

\ compiletoram
\ reset
