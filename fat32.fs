#require sdmmc.fs
#require fat-directory-string.fs

$b constant _SectSiz
$d constant _ClustSiz
$e constant _ResSecs
$10 constant _FatCnt
$24 constant _FATSz32

0 variable fat32-SectSiz
0 variable fat32-ClustSiz
0 variable fat32-ResSecs
0 variable fat32-FatCnt
0 variable fat32-FATSz32
0 variable fat32-DirBase
0 variable fat32-bsect

: fat32-partition-sector ( -- flg )
    0 sd-read drop
    sd-buf 446 + 4 + c@ if
        sd-buf 446 + 8 + @ dup fat32-bsect !
        sd-read drop
        sd-buf 510 + h@ $AA55 <> if ." not a fat sector " 0 exit then
        sd-buf 54 + @ $FFFFFF and $544146 = if ." FAT16 not supported " 0 exit then
        sd-buf 82 + @ $FFFFFF and $544146 <> if ." Not FAT32 " 0 exit then
        1
    else
        ." not a partition "
        0
    then
;

256 buffer: fat32_lfn
: fat32-init ( -- errflg )
    fat32_lfn 256 0 fill
    fat32-partition-sector 0= if ." not FAT32 cannot init" true exit then
    fat32-bsect @ sd-read drop
    sd-buf
    dup _SectSiz + h@ fat32-SectSiz !
    dup _ClustSiz + c@ fat32-ClustSiz !
    dup _ResSecs + h@ fat32-ResSecs !
    dup _FatCnt + c@ fat32-FatCnt !
    dup _FATSz32 + @ fat32-FATSz32 !
    dup 32 + @ 512 * 1024 / 1024 / cr ." Disk Size " u. ." MB" cr
    drop

    cr ." fat init!" cr
    fat32-SectSiz @ 512 <> if ." sector size is not 512 true exit" then
    false
;

: fat32-fat-begin fat32-ResSecs @ fat32-bsect @ + ;
: fat32-cluster_begin fat32-fat-begin fat32-FatCnt @ fat32-FATSz32 @ * + ;
: fat32-rootdir ( -- sector ) fat32-cluster_begin ;
: fat32-cluster>sector ( cluster# -- sector ) 2 - fat32-ClustSiz @ * fat32-cluster_begin + ;

\ get the fat from the fat table for the given cluster#
: fat32-getfat ( cluster# - fat )
    >r r@ 4 * 512 / fat32-fat-begin +       \ which sector the fat will be in
    sd-read drop
    \ now the offset word within the sector
    r> 4 * 512 mod
    sd-buf + @
;

$00 constant DIR_Name
$0B constant DIR_Attr
$14 constant DIR_FstClusHi
$1A constant DIR_FstClusLo
$1C constant DIR_FileSize

\ print out a zero terminated string of characters
: type-zt ( addr -- )
    256 0 do
        dup i + c@ dup 0= if drop leave then
        emit
    loop
    drop
;

: lsbget c@  ;

\ accumulate the long file name for the next actual directory entry
13 buffer: fat32_lfn_part
: fat32-handle-lfn ( diradr -- )
    dup DIR_Attr + c@ $0F <> if drop ." NOT LFN ENTRY" exit then
    dup c@ $3F and 1- swap  \ sequence number needed later

    \ first 5 16 bit characters 1:10
    dup  1 + 10 0 do dup i + lsbget fat32_lfn_part i 2 / +  0 + c! 2 +loop
    drop

    \ next 6 16 bit characters 14:26
    dup 14 + 12 0 do dup i + lsbget fat32_lfn_part i 2 / +  5 + c! 2 +loop
    drop

    \ next 2 16 bit characters 28:32
    dup 28 +  4 0 do dup i + lsbget fat32_lfn_part i 2 / + 11 + c! 2 +loop
    drop
    drop
    \ copies into correct part of lfn
    13 * fat32_lfn + fat32_lfn_part swap 13 cmove
;

: dir. ( diradr -- )
    dup c@ 0= if drop exit then
    dup c@ $E5 = if drop exit then
    dup DIR_Attr + c@ $0F = if fat32-handle-lfn exit then \ LFN entry
    dup DIR_Name + cr 11 type
    dup DIR_FstClusHi + h@ 16 lshift over DIR_FstClusLo + h@ or space ." clust:" .
    dup DIR_FileSize + @ space ." Size:" .
    DIR_Attr + c@ space ." Attr: " hex.
    fat32_lfn c@ if ." LFN: " fat32_lfn type-zt fat32_lfn 256 0 fill then
;

\ Calculate the address of the next entry n DIR_Name in the buffer, presumes the directory sector has been read
: dirnameadr ( n -- adr ) 32 * sd-buf + ;
: dirs.
    fat32-ClustSiz @ 0 do
        fat32-rootdir i + sd-read drop
        16 0 do
            i dirnameadr dup c@ 0= if drop unloop unloop exit then
            dir.
        loop
    loop
;

\ get the number of bytes and the data cluster for the given directory entry index
: fat32-getdatacluster ( dirn -- nbytes cluster )
    dirnameadr
    dup DIR_FileSize + @
    over DIR_FstClusHi + h@ 16 lshift
    rot DIR_FstClusLo + h@ or
;

\ cat a file which is at index dirn of the currently loaded directory sector
: fat32-catn ( dirn -- )
    fat32-getdatacluster dup        \ -- filesize cluster# cluster#
    fat32-cluster>sector            \ -- filesize cluster# sector#
    begin
        fat32-ClustSiz @ 0 do
            dup i + sd-read drop
            rot 512 - dup           \ how many bytes left
            0 >= if 512 else dup negate then
            sd-buf swap type
            dup 0 <= if 2drop unloop exit then
            -rot
        loop
        drop                            \ -- filesize cluster#
        over 0 > if                     \ -- filesize cluster#
            \ follow to next cluster
            fat32-getfat dup $0FFFFFF8 u>= if 2drop exit then
            dup fat32-cluster>sector    \ -- filesize cluster# sector#
        else
            2drop exit
        then
    again
;

\ : pr. ( identifier -- ) . .s ;
\ finds the filename in the root directory returns the index if found otherwise -1
: fat32-find-fileentry ( addr u -- idx )
    drop \ don't need the u as it is always 11
    fat32-ClustSiz @ 0 do
        fat32-rootdir i + sd-read drop
        16 0 do
            i dirnameadr dup c@ 0= if 2drop unloop unloop -1 exit then
            over 11 rot 11 compare if i unloop unloop -rot 2drop exit then
        loop
    loop
    2drop
    -1
;

12 buffer: filename
11 buffer: fatfilename
: prompt-file
    ." enter filename > " filename 12 accept dup if filename swap fatfilename fat-filename else fatfilename c! then
;

: cat
    prompt-file
    fatfilename c@ 0= if exit then
    ." getting file: " fatfilename 11 type cr
    fat32-rootdir sd-read drop
    fatfilename 11 fat32-find-fileentry dup 0< if ." file not found" drop exit then
    fat32-catn
;

: test-dir
    fat32-rootdir sd-read drop
    dirs.
;

: test-fat
    sd-init
    sd-config

    fat32-init if exit then
    fat32-rootdir sd-read drop
    ." root directory loaded"

    \ dirs.
;

: dump-rd
	3 0 do fat32-rootdir i + sd-read sdbuf. loop
;
