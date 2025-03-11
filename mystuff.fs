compiletoflash

#include swd.fs
#include ../f401cc/words4.fs
#include ../f401cc/dictionary-tools.txt
#include ../f401cc/utils.fs
#include ../f401cc/fixpt-math-lib.fs
#include cycles.fs
#include memstat.fs
#include dump.txt
#include list.fs
#include hclk.fs

: init
	init
	init-cycles
;

compiletoram
\ reset
