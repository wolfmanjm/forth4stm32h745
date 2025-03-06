 : flashfree
   @ $FFFF and 1024 * 2/ * dup
   here $08000000 - -
      then			    
 ;
 : ramfree 
   flashvar-here	    
   4 -			    
   here -
   swap		   		   
      then
 ;
 : memstats cr
   ." Memory stats in bytes: " cr   
   flashfree swap 2dup ." Total Flash:". ."  Free:" . swap - ."  Used:" . cr
   1024 * ramfree  2dup  swap ." Total Ram:". ."  Free:" . - ."  Used:" . cr
 ;      
 : free 512 1 $1FF1E880 memstats ;
