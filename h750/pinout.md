     USB            sdcard


+======+======+=====+======+=======+
| top  | top  | top | top  | top   |
| left |      |     |      | right |
+======+======+=====+======+=======+
| PB13 | PB12 | 1   | gnd  | gnd   |
| PB15 | PB14 | 2   | 3v3  | 5v    |
| PD9  | PD8  | 3   | PB10 | PB11  |
| PD11 | PD10 | 4   | PE14 | PE15  |
| PD13 | PD12 | 5   | PE12 | PE13  |
| PD15 | PD14 | 6   | PE10 | PE11  |
| PC7  | PC6  | 7   | PE8  | PE9   |
| PC9  | PC8  | 8   | PB2  | PE7   |
| PA9  | PA8  | 9   | PB0  | PB1   |
| PA11 | PA10 | 10  | PC4  | PC5   |
| PA15 | PA12 | 11  | PA6  | PA7   |
| PC11 | PC10 | 12  | PA4  | PA5   |
| PD0  | PC12 | 13  | PA2  | PA3   |
| PD2  | PD1  | 14  | PA0  | PA1   |
| PD4  | PD3  | 15  | gnd  | vref+ |
| PD6  | PD5  | 16  | PC2  | PC3   |
| PB3  | PD7  | 17  | PC0  | PC1   |
| PB5  | PB4  | 18  | PC13 | nrst  |
| PB7  | PB6  | 19  | PE6  | vbat  |
| PB9  | PB8  | 20  | PE4  | PE5   |
| PE1  | PE0  | 21  | PE2  | PE3   |
| gnd  | 5v   | 22	| gnd  | 3v3   |
+------+------+-----+------+-------+

+---------------------------+
|            SWD            |
+-----+-------+-------+-----+
| 3v3 | SWDIO | SWCLK | gnd |
+-----+-------+-------+-----+

						+----+-------+-----+
						| K1 | boot0 | rst |
						+----+-------+-----+

* button PC13 0 pressed
* led PE3 1 on

SPI1 flash
----------
* PB3 CLK
* PB4 MISO
* PD6 CS
* PD7 MOSI

SPI2 LCD
----------
* PB12 CS
* PB13 CLK
* PB14 MISO
* PB15 MOSI

SPI4 Misc
----------
* PE11 CS
* PE12 CLK
* PE13 MISO
* PE14 MOSI


SDMMC1 GPIO Configuration
-------------------------
* PC8  SDMMC1_D0
* PC9  SDMMC1_D1
* PC10 SDMMC1_D2
* PC11 SDMMC1_D3
* PC12 SDMMC1_CK
* PD2  SDMMC1_CMD

QSPI
----
* PD13 - IO3
* PE2  - IO2
* PD12 - IO1
* PD11 - IO0
* PB2  - CLK
* PB6  - NCS
